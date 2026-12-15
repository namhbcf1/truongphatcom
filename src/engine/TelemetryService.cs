using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Script.Serialization;

namespace WinTweaker.Engine
{
    public static class TelemetryService
    {
        public const string EndpointUrl = "https://truongphatcom-reports.bangachieu2.workers.dev/v1/events";
        // The shared collector reserves "startup" for a failed launch.
        public const string HealthyLaunch = "heartbeat";
        public const string AppVersion = "3.4.3";
        public const string GithubRepo = "namhbcf1/truongphatcom";
        public const string GithubRepoUrl = "https://github.com/namhbcf1/truongphatcom";

        private static readonly DateTime UnixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        private static int _startupSent;
        private static SystemSpecs _lastSpecs;

        public static string SanitizeModel(string raw)
        {
            string s = CleanAsciiToken(raw, false, 48);
            if (string.IsNullOrEmpty(s))
            {
                return "truongphatcom-PC";
            }
            return s;
        }

        public static string SanitizeSpec(string raw, int maxLen, string fallback)
        {
            string fb = string.IsNullOrEmpty(fallback) ? "Unknown" : fallback;
            string s = CleanAsciiToken(raw, true, maxLen);
            if (string.IsNullOrEmpty(s))
            {
                return fb;
            }
            return s;
        }

        private static string CleanAsciiToken(string raw, bool allowSlashAndPlus, int maxLen)
        {
            if (string.IsNullOrEmpty(raw)) return "";

            StringBuilder sb = new StringBuilder(raw.Length);
            for (int i = 0; i < raw.Length; i++)
            {
                char c = raw[i];
                bool ok = (c >= 'a' && c <= 'z') ||
                          (c >= 'A' && c <= 'Z') ||
                          (c >= '0' && c <= '9') ||
                          c == ' ' || c == '.' || c == '_' || c == '(' || c == ')' || c == '-';
                if (!ok && allowSlashAndPlus)
                {
                    ok = (c == '/' || c == '+');
                }
                if (ok)
                {
                    sb.Append(c);
                }
            }

            string collapsed = Regex.Replace(sb.ToString(), @"\d{8,}", "");
            collapsed = Regex.Replace(collapsed, @"\s+", " ").Trim();
            if (collapsed.Length > maxLen)
            {
                collapsed = collapsed.Substring(0, maxLen).Trim();
            }
            return collapsed;
        }

        public static string SanitizeDetail(string raw, int maxLen)
        {
            if (string.IsNullOrEmpty(raw)) return "";

            StringBuilder sb = new StringBuilder(raw.Length);
            for (int i = 0; i < raw.Length; i++)
            {
                char c = raw[i];
                if (c == '\r' || c == '\n' || c == '\t')
                {
                    sb.Append(' ');
                }
                else if (c >= ' ')
                {
                    sb.Append(c);
                }
            }

            string clean = Regex.Replace(sb.ToString(), @"\s+", " ").Trim();
            if (clean.Length > maxLen)
            {
                clean = clean.Substring(0, maxLen).Trim();
            }
            return clean;
        }

        public static string BuildEventJson(
            string code,
            int line,
            int osBuild,
            string model,
            string cpu,
            string gpu,
            string ram,
            string board)
        {
            return BuildEventJson(code, line, osBuild, model, cpu, gpu, ram, board, null);
        }

        public static string BuildEventJson(
            string code,
            int line,
            int osBuild,
            string model,
            string cpu,
            string gpu,
            string ram,
            string board,
            string detail)
        {
            string safeCode = string.IsNullOrWhiteSpace(code) ? HealthyLaunch : code.Trim().ToLowerInvariant();
            int safeLine = (safeCode == "panic") ? Math.Max(0, Math.Min(line, 10000000)) : 0;
            int safeBuild = (osBuild > 0 && osBuild < 1000000) ? osBuild : 19045;
            long unixSeconds = (long)(DateTime.UtcNow - UnixEpoch).TotalSeconds;
            string idHex = Guid.NewGuid().ToString("N").ToLowerInvariant();

            Dictionary<string, object> payload = new Dictionary<string, object>();
            payload["at"] = unixSeconds;
            payload["board"] = SanitizeSpec(board, 64, "Unknown");
            payload["build"] = safeBuild;
            payload["code"] = safeCode;
            payload["cpu"] = SanitizeSpec(cpu, 64, "Unknown");
            string cleanDetail = SanitizeDetail(detail, 240);
            if (!string.IsNullOrEmpty(cleanDetail))
            {
                payload["detail"] = cleanDetail;
            }
            payload["gpu"] = SanitizeSpec(gpu, 64, "Unknown");
            payload["id"] = idHex;
            payload["line"] = safeLine;
            payload["model"] = SanitizeModel(model);
            payload["ram"] = SanitizeSpec(ram, 24, "Unknown");
            payload["version"] = AppVersion;

            return new JavaScriptSerializer().Serialize(payload);
        }

        public static void SendEventAsync(string code, int line, SystemSpecs specs)
        {
            SendEventAsync(code, line, specs, null);
        }

        public static void SendEventAsync(string code, int line, SystemSpecs specs, string detail)
        {
            if (specs != null)
            {
                _lastSpecs = specs;
            }

            if (string.Equals(code, HealthyLaunch, StringComparison.OrdinalIgnoreCase))
            {
                if (Interlocked.Exchange(ref _startupSent, 1) != 0)
                {
                    return;
                }
            }

            ThreadPool.QueueUserWorkItem(delegate
            {
                try
                {
                    HardwareProfile hw = null;
                    try { hw = SystemHealthService.DetectHardwareProfile(); } catch { }
                    int osBuild = hw != null && hw.OsBuild > 0 ? hw.OsBuild : Environment.OSVersion.Version.Build;

                    SystemSpecs effectiveSpecs = specs ?? _lastSpecs;
                    string model = (hw != null && hw.IsLaptop) ? "truongphatcom Laptop" : "truongphatcom Desktop";
                    string cpu = effectiveSpecs != null ? effectiveSpecs.Cpu : "Unknown";
                    string gpu = effectiveSpecs != null ? effectiveSpecs.Gpu : "Unknown";
                    string ram = effectiveSpecs != null ? effectiveSpecs.TotalRam : "Unknown";
                    string board = effectiveSpecs != null ? effectiveSpecs.Motherboard : "Unknown";

                    string json = BuildEventJson(code, line, osBuild, model, cpu, gpu, ram, board, detail);
                    PostJson(json);
                }
                catch { }
            });
        }

        private static void EnableTls12()
        {
            try
            {
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072 | SecurityProtocolType.Tls;
            }
            catch { }
        }

        private static int PostJson(string json)
        {
            EnableTls12();
            byte[] bytes = Encoding.UTF8.GetBytes(json);
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(EndpointUrl);
            req.Method = "POST";
            req.ContentType = "application/json; charset=utf-8";
            req.UserAgent = "truongphatcom/" + AppVersion;
            req.Timeout = 6000;
            req.ReadWriteTimeout = 6000;
            req.ContentLength = bytes.Length;

            using (Stream reqStream = req.GetRequestStream())
            {
                reqStream.Write(bytes, 0, bytes.Length);
            }

            using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
            {
                return (int)resp.StatusCode;
            }
        }

        public static bool CheckLatestRelease(out string latestTag, out string releaseUrl, out string error)
        {
            latestTag = "";
            releaseUrl = GithubRepoUrl + "/releases";
            error = "";

            try
            {
                EnableTls12();
                string apiUrl = "https://api.github.com/repos/" + GithubRepo + "/releases/latest";
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(apiUrl);
                req.Method = "GET";
                req.UserAgent = "truongphatcom/" + AppVersion;
                req.Accept = "application/vnd.github+json";
                req.Timeout = 8000;
                req.ReadWriteTimeout = 8000;

                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                using (StreamReader reader = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                {
                    string body = reader.ReadToEnd();
                    JavaScriptSerializer js = new JavaScriptSerializer();
                    Dictionary<string, object> obj = js.Deserialize<Dictionary<string, object>>(body);
                    if (obj != null)
                    {
                        if (obj.ContainsKey("tag_name") && obj["tag_name"] != null)
                        {
                            latestTag = obj["tag_name"].ToString().Trim();
                        }
                        if (obj.ContainsKey("html_url") && obj["html_url"] != null)
                        {
                            releaseUrl = obj["html_url"].ToString().Trim();
                        }
                    }
                    return !string.IsNullOrEmpty(latestTag);
                }
            }
            catch (WebException wex)
            {
                HttpWebResponse httpResp = wex.Response as HttpWebResponse;
                if (httpResp != null && httpResp.StatusCode == HttpStatusCode.NotFound)
                {
                    error = "Chưa có bản phát hành nào trên GitHub.";
                }
                else
                {
                    error = "Không thể kết nối GitHub: " + wex.Message;
                }
                return false;
            }
            catch (Exception ex)
            {
                error = "Lỗi kiểm tra cập nhật: " + ex.Message;
                return false;
            }
        }
    }
}
