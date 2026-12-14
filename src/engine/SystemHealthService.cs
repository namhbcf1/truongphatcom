using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace WinTweaker.Engine
{
    public class HealthCheckItem
    {
        public string Key { get; set; }
        public string Name { get; set; }
        public string StatusText { get; set; }
        public string Detail { get; set; }
        public bool IsHealthy { get; set; }
        public bool CanToggle { get; set; }

        public string BadgeColor
        {
            get { return this.IsHealthy ? "#22C55E" : "#F59E0B"; }
        }

        public string ToggleActionText
        {
            get { return this.IsHealthy ? "Tắt" : "Bật lại"; }
        }
    }

    public class HardwareProfile
    {
        public int OsBuild { get; set; }
        public bool IsLaptop { get; set; }
        public bool HasNvidiaGpu { get; set; }
        public bool HasAmdGpu { get; set; }
        public string SummaryText { get; set; }
    }

    public static class SystemHealthService
    {
        private const string VideoClassPath = @"SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}";
        private const string WuPolicyPath = @"SOFTWARE\Policies\Microsoft\Windows\WindowsUpdate";
        private const string WuAuPolicyPath = @"SOFTWARE\Policies\Microsoft\Windows\WindowsUpdate\AU";
        private const string DefenderPolicyPath = @"SOFTWARE\Policies\Microsoft\Windows Defender";
        private const string DefenderRtpPolicyPath = @"SOFTWARE\Policies\Microsoft\Windows Defender\Real-Time Protection";
        private const string SrPolicyPath = @"SOFTWARE\Policies\Microsoft\Windows NT\SystemRestore";
        private const string SrCurrentPath = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\SystemRestore";
        private const string NcsiPolicyPath = @"SOFTWARE\Policies\Microsoft\Windows\NetworkConnectivityStatusIndicator";
        private const string NcaPolicyPath = @"SOFTWARE\Policies\Microsoft\Windows\NetworkConnectivityAssistant";
        private const string NlaInternetPath = @"SYSTEM\CurrentControlSet\Services\NlaSvc\Parameters\Internet";

        [StructLayout(LayoutKind.Sequential)]
        private struct SYSTEM_POWER_STATUS
        {
            public byte ACLineStatus;
            public byte BatteryFlag;
            public byte BatteryLifePercent;
            public byte SystemStatusFlag;
            public int BatteryLifeTime;
            public int BatteryFullLifeTime;
        }

        [DllImport("kernel32.dll")]
        private static extern bool GetSystemPowerStatus(out SYSTEM_POWER_STATUS lpSystemPowerStatus);

        public static List<HealthCheckItem> GetHealthChecks(RestorePointManager restorePointManager)
        {
            List<HealthCheckItem> items = new List<HealthCheckItem>();

            // 1. Anti-Cheat / Secure Boot
            int? secureBoot = ReadHklmDword(@"SYSTEM\CurrentControlSet\Control\SecureBoot\State", "UEFISecureBootEnabled");
            bool sbEnabled = secureBoot.HasValue && secureBoot.Value == 1;
            items.Add(new HealthCheckItem
            {
                Key = "secureboot",
                Name = "Anti-Cheat / Secure Boot",
                StatusText = sbEnabled ? "Đang bật" : "Đang tắt / Legacy",
                Detail = sbEnabled
                    ? "Sẵn sàng cho Valorant (Vanguard), CS2 (Faceit AC), LoL"
                    : "Vanguard/Faceit trên Windows 11 có thể yêu cầu bật Secure Boot trong BIOS",
                IsHealthy = sbEnabled,
                CanToggle = false
            });

            // 2. Windows Defender
            bool? defenderEnabled = IsServiceEnabled("WinDefend");
            int? defPolDisable = ReadHklmDword(DefenderPolicyPath, "DisableAntiSpyware");
            int? defRtpDisable = ReadHklmDword(DefenderRtpPolicyPath, "DisableRealtimeMonitoring");
            bool defOk = defenderEnabled != false && defPolDisable != 1 && defRtpDisable != 1;
            items.Add(new HealthCheckItem
            {
                Key = "defender",
                Name = "Windows Defender",
                StatusText = defOk ? "Hoạt động" : (defenderEnabled == false ? "Đang tắt (Start=4)" : "Bị chặn bởi Policy"),
                Detail = defOk
                    ? "Bảo vệ thời gian thực đang hoạt động bình thường"
                    : "WinDefend hoặc Policy đang tắt — bấm 'Bật lại' để khôi phục",
                IsHealthy = defOk,
                CanToggle = true
            });

            // 3. Windows Update
            bool? wuEnabled = IsServiceEnabled("wuauserv");
            int? wuPolAccess = ReadHklmDword(WuPolicyPath, "DisableWindowsUpdateAccess");
            int? wuPolNoInet = ReadHklmDword(WuPolicyPath, "DoNotConnectToWindowsUpdateInternetLocations");
            int? wuPolNoAuto = ReadHklmDword(WuAuPolicyPath, "NoAutoUpdate");
            int? wuPolUseWsus = ReadHklmDword(WuAuPolicyPath, "UseWUServer");
            bool wuPolicyBlocked = wuPolAccess == 1 || wuPolNoInet == 1 || wuPolNoAuto == 1 || wuPolUseWsus == 1;
            bool wuOk = wuEnabled != false && !wuPolicyBlocked;
            string wuStatus = wuOk
                ? "Hoạt động"
                : (wuEnabled == false ? "Đang tắt (Start=4)" : "Bị chặn Policy / WSUS");
            items.Add(new HealthCheckItem
            {
                Key = "windowsupdate",
                Name = "Windows Update",
                StatusText = wuStatus,
                Detail = wuOk
                    ? "Nhận bản vá bảo mật, driver & Microsoft Store bình thường"
                    : "Windows Update đang bị tắt hoặc chặn bởi Policy/WSUS — bấm 'Bật lại' để gỡ chặn và bật ngay",
                IsHealthy = wuOk,
                CanToggle = true
            });

            // 4. Bluetooth
            bool? bthEnabled = IsServiceEnabled("bthserv");
            bool bthOk = bthEnabled != false;
            items.Add(new HealthCheckItem
            {
                Key = "bluetooth",
                Name = "Bluetooth",
                StatusText = bthEnabled == false ? "Đang tắt (Start=4)" : "Sẵn sàng",
                Detail = bthOk
                    ? "Hỗ trợ tai nghe, tay cầm và thiết bị ngoại vi không dây"
                    : "Dịch vụ bthserv đang bị tắt — bấm 'Bật lại' để khôi phục",
                IsHealthy = bthOk,
                CanToggle = true
            });

            // 5. Máy in (Print Spooler)
            bool? spoolerEnabled = IsServiceEnabled("Spooler");
            bool spoolerOk = spoolerEnabled != false;
            items.Add(new HealthCheckItem
            {
                Key = "printer",
                Name = "Máy in (Print Spooler)",
                StatusText = spoolerEnabled == false ? "Đang tắt (Start=4)" : "Sẵn sàng",
                Detail = spoolerOk
                    ? "In ấn & máy in ảo (PDF) hoạt động bình thường"
                    : "Dịch vụ Spooler đang bị tắt — bấm 'Bật lại' để khôi phục",
                IsHealthy = spoolerOk,
                CanToggle = true
            });

            // 6. Điểm khôi phục (System Restore)
            bool srAvailable = false;
            try
            {
                if (restorePointManager != null)
                {
                    srAvailable = restorePointManager.IsSystemRestoreAvailable();
                }
                else
                {
                    srAvailable = new RestorePointManager(isRealMode: true).IsSystemRestoreAvailable();
                }
            }
            catch
            {
                srAvailable = false;
            }
            items.Add(new HealthCheckItem
            {
                Key = "systemrestore",
                Name = "Điểm khôi phục (System Restore)",
                StatusText = srAvailable ? "Đang bật" : "Đang tắt",
                Detail = srAvailable
                    ? "Có thể tạo điểm khôi phục Windows tự động trước khi tinh chỉnh"
                    : "System Restore đang tắt trong Windows — bấm 'Bật lại' để kích hoạt",
                IsHealthy = srAvailable,
                CanToggle = true
            });

            // 7. Trạng thái mạng Windows (NCSI — tránh lỗi ảo "No Internet, secured")
            int? ncsiNoProbe = ReadHklmDword(NcsiPolicyPath, "NoActiveProbe");
            int? ncsiNoPoll = ReadHklmDword(NcsiPolicyPath, "DisablePassivePolling");
            int? ncsiPassive = ReadHklmDword(NcsiPolicyPath, "PassiveMode");
            int? ncaPassive = ReadHklmDword(NcaPolicyPath, "PassiveMode");
            int? nlaActiveProbe = ReadHklmDword(NlaInternetPath, "EnableActiveProbing");
            bool ncsiHealthy = ncsiNoProbe != 1 && ncsiNoPoll != 1 && ncsiPassive != 1 && ncaPassive != 1 && nlaActiveProbe != 0;
            items.Add(new HealthCheckItem
            {
                Key = "ncsi",
                Name = "Trạng thái mạng (NCSI)",
                StatusText = ncsiHealthy ? "Hoạt động" : "Đang bị tắt thăm dò",
                Detail = ncsiHealthy
                    ? "Windows kiểm tra kết nối Internet chính xác (không báo lỗi ảo No Internet)"
                    : "NCSI đang bị tắt (NoActiveProbe/DisablePassivePolling=1) làm Wi-Fi/LAN báo 'No Internet' giả — bấm 'Bật lại' để sửa",
                IsHealthy = ncsiHealthy,
                CanToggle = true
            });

            return items;
        }

        public static bool ToggleHealthItem(string key, bool enable, out string message)
        {
            message = "";
            if (string.IsNullOrEmpty(key))
            {
                message = "Không xác định được mục cần thay đổi.";
                return false;
            }

            string k = key.Trim().ToLowerInvariant();
            try
            {
                if (k == "windowsupdate")
                {
                    if (enable)
                    {
                        bool okWu = SetHklmDword(@"SYSTEM\CurrentControlSet\Services\wuauserv", "Start", 3);
                        SetHklmDword(@"SYSTEM\CurrentControlSet\Services\BITS", "Start", 3);
                        SetHklmDword(@"SYSTEM\CurrentControlSet\Services\UsoSvc", "Start", 3);
                        SetHklmDword(@"SYSTEM\CurrentControlSet\Services\WaaSMedicSvc", "Start", 3);
                        SetHklmDword(@"SYSTEM\CurrentControlSet\Services\DoSvc", "Start", 3);
                        SetHklmDword(@"SYSTEM\CurrentControlSet\Services\InstallService", "Start", 3);

                        DeleteHklmValue(WuPolicyPath, "DisableWindowsUpdateAccess");
                        DeleteHklmValue(WuPolicyPath, "DoNotConnectToWindowsUpdateInternetLocations");
                        DeleteHklmValue(WuPolicyPath, "WUServer");
                        DeleteHklmValue(WuPolicyPath, "WUStatusServer");
                        DeleteHklmValue(WuPolicyPath, "SetDisableUXWUAccess");
                        DeleteHklmValue(WuAuPolicyPath, "NoAutoUpdate");
                        DeleteHklmValue(WuAuPolicyPath, "UseWUServer");

                        string err;
                        int rcCfg = RunCommandSilent("sc.exe", "config wuauserv start= demand", out err);
                        RunCommandSilent("sc.exe", "start wuauserv", out err);
                        RunCommandSilent("sc.exe", "config BITS start= demand", out err);
                        RunCommandSilent("sc.exe", "start BITS", out err);
                        RunCommandSilent("sc.exe", "config UsoSvc start= demand", out err);
                        RunCommandSilent("sc.exe", "start UsoSvc", out err);
                        RunCommandSilent("sc.exe", "config DoSvc start= demand", out err);
                        RunCommandSilent("sc.exe", "start DoSvc", out err);

                        if (!okWu && rcCfg != 0)
                        {
                            message = "Không thể ghi đè wuauserv — khóa Registry có thể đã bị app khác (như WUB) khóa quyền hoặc chưa chạy bằng quyền Administrator.";
                            return false;
                        }
                        message = "Đã bật lại Windows Update (gỡ chặn Policy/WSUS + bật wuauserv, BITS, UsoSvc, WaaSMedicSvc, DoSvc, InstallService).";
                        return true;
                    }
                    else
                    {
                        string err;
                        RunCommandSilent("sc.exe", "stop wuauserv", out err);
                        RunCommandSilent("sc.exe", "config wuauserv start= disabled", out err);
                        bool okWu = SetHklmDword(@"SYSTEM\CurrentControlSet\Services\wuauserv", "Start", 4);
                        if (!okWu)
                        {
                            message = "Không thể tắt Windows Update (yêu cầu quyền Administrator).";
                            return false;
                        }
                        message = "Đã tắt dịch vụ Windows Update (wuauserv Start=4).";
                        return true;
                    }
                }
                else if (k == "bluetooth")
                {
                    if (enable)
                    {
                        bool okBth = SetHklmDword(@"SYSTEM\CurrentControlSet\Services\bthserv", "Start", 3);
                        string err;
                        RunCommandSilent("sc.exe", "config bthserv start= demand", out err);
                        RunCommandSilent("sc.exe", "start bthserv", out err);
                        if (!okBth)
                        {
                            message = "Không thể bật lại Bluetooth (yêu cầu quyền Administrator).";
                            return false;
                        }
                        message = "Đã bật lại dịch vụ Bluetooth (bthserv).";
                        return true;
                    }
                    else
                    {
                        string err;
                        RunCommandSilent("sc.exe", "stop bthserv", out err);
                        RunCommandSilent("sc.exe", "config bthserv start= disabled", out err);
                        bool okBth = SetHklmDword(@"SYSTEM\CurrentControlSet\Services\bthserv", "Start", 4);
                        if (!okBth)
                        {
                            message = "Không thể tắt dịch vụ Bluetooth (yêu cầu quyền Administrator).";
                            return false;
                        }
                        message = "Đã tắt dịch vụ Bluetooth (bthserv Start=4).";
                        return true;
                    }
                }
                else if (k == "printer")
                {
                    if (enable)
                    {
                        bool okSp = SetHklmDword(@"SYSTEM\CurrentControlSet\Services\Spooler", "Start", 2);
                        string err;
                        RunCommandSilent("sc.exe", "config Spooler start= auto", out err);
                        RunCommandSilent("sc.exe", "start Spooler", out err);
                        if (!okSp)
                        {
                            message = "Không thể bật lại Print Spooler (yêu cầu quyền Administrator).";
                            return false;
                        }
                        message = "Đã bật lại dịch vụ Máy in (Print Spooler).";
                        return true;
                    }
                    else
                    {
                        string err;
                        RunCommandSilent("sc.exe", "stop Spooler", out err);
                        RunCommandSilent("sc.exe", "config Spooler start= disabled", out err);
                        bool okSp = SetHklmDword(@"SYSTEM\CurrentControlSet\Services\Spooler", "Start", 4);
                        if (!okSp)
                        {
                            message = "Không thể tắt dịch vụ Máy in (yêu cầu quyền Administrator).";
                            return false;
                        }
                        message = "Đã tắt dịch vụ Máy in (Print Spooler Start=4).";
                        return true;
                    }
                }
                else if (k == "defender")
                {
                    if (enable)
                    {
                        DeleteHklmValue(DefenderPolicyPath, "DisableAntiSpyware");
                        DeleteHklmValue(DefenderRtpPolicyPath, "DisableRealtimeMonitoring");
                        bool okDef = SetHklmDword(@"SYSTEM\CurrentControlSet\Services\WinDefend", "Start", 2);
                        string err;
                        int rcCfg = RunCommandSilent("sc.exe", "config WinDefend start= auto", out err);
                        RunCommandSilent("sc.exe", "start WinDefend", out err);
                        if (!okDef && rcCfg != 0)
                        {
                            message = "Windows Defender đang được Tamper Protection quản lý hoặc cần quyền Administrator để thay đổi.";
                            return false;
                        }
                        message = "Đã bật lại Windows Defender (gỡ chặn Policy + WinDefend Automatic).";
                        return true;
                    }
                    else
                    {
                        bool okDef = SetHklmDword(@"SYSTEM\CurrentControlSet\Services\WinDefend", "Start", 4);
                        string err;
                        int rcCfg = RunCommandSilent("sc.exe", "config WinDefend start= disabled", out err);
                        if (!okDef && rcCfg != 0)
                        {
                            message = "Không thể tắt WinDefend vì Tamper Protection của Windows Security đang bảo vệ chống chỉnh sửa.";
                            return false;
                        }
                        message = "Đã đặt dịch vụ Windows Defender về Disabled (Start=4).";
                        return true;
                    }
                }
                else if (k == "systemrestore")
                {
                    if (enable)
                    {
                        DeleteHklmValue(SrPolicyPath, "DisableSR");
                        DeleteHklmValue(SrCurrentPath, "DisableSR");
                        string err;
                        int rc = RunCommandSilent("powershell.exe",
                            "-NoProfile -NonInteractive -ExecutionPolicy Bypass -Command \"Enable-ComputerRestore -Drive 'C:\\'\"",
                            out err);
                        if (rc != 0 && !string.IsNullOrEmpty(err))
                        {
                            message = "Đã gỡ chặn Registry System Restore, nhưng Enable-ComputerRestore báo: " + err;
                            return false;
                        }
                        message = "Đã bật lại Điểm khôi phục hệ thống (System Restore trên ổ C:).";
                        return true;
                    }
                    else
                    {
                        bool okSr = SetHklmDword(SrCurrentPath, "DisableSR", 1);
                        if (!okSr)
                        {
                            message = "Không thể tắt System Restore (yêu cầu quyền Administrator).";
                            return false;
                        }
                        message = "Đã tắt Điểm khôi phục (DisableSR=1).";
                        return true;
                    }
                }
                else if (k == "secureboot")
                {
                    message = "Secure Boot chỉ có thể bật/tắt trực tiếp trong BIOS/UEFI của máy tính.";
                    return false;
                }
                else if (k == "ncsi")
                {
                    if (enable)
                    {
                        DeleteHklmValue(NcsiPolicyPath, "NoActiveProbe");
                        DeleteHklmValue(NcsiPolicyPath, "DisablePassivePolling");
                        DeleteHklmValue(NcsiPolicyPath, "PassiveMode");
                        DeleteHklmValue(NcaPolicyPath, "PassiveMode");
                        SetHklmDword(NlaInternetPath, "EnableActiveProbing", 1);

                        string err;
                        RunCommandSilent("ipconfig.exe", "/flushdns", out err);
                        RunCommandSilent("gpupdate.exe", "/target:computer /force", out err);
                        message = "Đã bật lại kiểm tra trạng thái mạng Windows (NCSI). Nếu biểu tượng Wi-Fi/mạng vẫn hiện dấu chấm than, hãy ngắt kết nối rồi kết nối lại mạng hoặc khởi động lại máy.";
                        return true;
                    }
                    else
                    {
                        bool ok1 = SetHklmDword(NcsiPolicyPath, "NoActiveProbe", 1);
                        bool ok2 = SetHklmDword(NcsiPolicyPath, "DisablePassivePolling", 1);
                        if (!ok1 && !ok2)
                        {
                            message = "Không thể tắt NCSI (yêu cầu quyền Administrator).";
                            return false;
                        }
                        message = "Đã tắt thăm dò NCSI (cảnh báo: Windows có thể báo 'No Internet' ảo).";
                        return true;
                    }
                }
                else
                {
                    message = "Mục không hỗ trợ bật/tắt nhanh: " + key;
                    return false;
                }
            }
            catch (Exception ex)
            {
                message = "Lỗi khi thay đổi trạng thái " + key + ": " + ex.Message;
                return false;
            }
        }

        public static HardwareProfile DetectHardwareProfile()
        {
            HardwareProfile profile = new HardwareProfile();
            profile.OsBuild = DetectOsBuild();
            profile.IsLaptop = DetectIsLaptop();

            bool hasNvidia = false;
            bool hasAmd = false;
            DetectGpuVendors(out hasNvidia, out hasAmd);
            profile.HasNvidiaGpu = hasNvidia;
            profile.HasAmdGpu = hasAmd;

            string deviceType = profile.IsLaptop ? "Laptop (có pin)" : "PC bàn";
            string gpuLabel;
            if (hasNvidia && hasAmd)
            {
                gpuLabel = "NVIDIA + AMD";
            }
            else if (hasNvidia)
            {
                gpuLabel = "NVIDIA";
            }
            else if (hasAmd)
            {
                gpuLabel = "AMD Radeon";
            }
            else
            {
                gpuLabel = "Tích hợp / Khác";
            }

            profile.SummaryText = string.Format("Windows Build {0} • {1} • GPU {2}",
                profile.OsBuild, deviceType, gpuLabel);

            return profile;
        }

        private static int DetectOsBuild()
        {
            try
            {
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion"))
                {
                    if (key != null)
                    {
                        object buildObj = key.GetValue("CurrentBuildNumber") ?? key.GetValue("CurrentBuild");
                        int parsed;
                        if (buildObj != null && int.TryParse(buildObj.ToString(), out parsed) && parsed > 0)
                        {
                            return parsed;
                        }
                    }
                }
            }
            catch { }

            try
            {
                int envBuild = Environment.OSVersion.Version.Build;
                if (envBuild > 0) return envBuild;
            }
            catch { }

            return 19045;
        }

        private static bool DetectIsLaptop()
        {
            try
            {
                SYSTEM_POWER_STATUS status;
                if (GetSystemPowerStatus(out status))
                {
                    return status.BatteryFlag != 128 && status.BatteryFlag != 255;
                }
            }
            catch { }
            return false;
        }

        private static void DetectGpuVendors(out bool hasNvidia, out bool hasAmd)
        {
            hasNvidia = false;
            hasAmd = false;
            string[] slots = new string[] { "0000", "0001", "0002", "0003" };

            for (int i = 0; i < slots.Length; i++)
            {
                try
                {
                    using (RegistryKey key = Registry.LocalMachine.OpenSubKey(VideoClassPath + "\\" + slots[i]))
                    {
                        if (key == null) continue;
                        string desc = key.GetValue("DriverDesc") as string ?? "";
                        string provider = key.GetValue("ProviderName") as string ?? "";
                        string combined = desc + " " + provider;

                        if (combined.IndexOf("NVIDIA", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            hasNvidia = true;
                        }
                        if (combined.IndexOf("AMD", StringComparison.OrdinalIgnoreCase) >= 0 ||
                            combined.IndexOf("Radeon", StringComparison.OrdinalIgnoreCase) >= 0 ||
                            combined.IndexOf("Advanced Micro Devices", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            hasAmd = true;
                        }
                    }
                }
                catch { }
            }
        }

        private static int? ReadHklmDword(string subKeyPath, string valueName)
        {
            try
            {
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(subKeyPath))
                {
                    if (key == null) return null;
                    object val = key.GetValue(valueName);
                    if (val == null) return null;
                    return Convert.ToInt32(val);
                }
            }
            catch
            {
                return null;
            }
        }

        private static bool SetHklmDword(string subKeyPath, string valueName, int value)
        {
            try
            {
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(subKeyPath, true))
                {
                    if (key == null) return false;
                    key.SetValue(valueName, value, RegistryValueKind.DWord);
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        private static void DeleteHklmValue(string subKeyPath, string valueName)
        {
            try
            {
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(subKeyPath, true))
                {
                    if (key != null && key.GetValue(valueName) != null)
                    {
                        key.DeleteValue(valueName, false);
                    }
                }
            }
            catch { }
        }

        private static int RunCommandSilent(string fileName, string arguments, out string stderr)
        {
            stderr = "";
            try
            {
                System.Text.StringBuilder errSb = new System.Text.StringBuilder();
                ProcessStartInfo psi = new ProcessStartInfo(fileName, arguments)
                {
                    CreateNoWindow = true,
                    UseShellExecute = false,
                    RedirectStandardOutput = false,
                    RedirectStandardError = true
                };
                using (Process proc = new Process())
                {
                    proc.StartInfo = psi;
                    proc.ErrorDataReceived += delegate(object sender, DataReceivedEventArgs e)
                    {
                        if (e != null && e.Data != null)
                        {
                            lock (errSb)
                            {
                                errSb.AppendLine(e.Data);
                            }
                        }
                    };
                    proc.Start();
                    proc.BeginErrorReadLine();
                    if (!proc.WaitForExit(15000))
                    {
                        try { proc.Kill(); } catch { }
                        stderr = "Quá thời gian chờ thực thi lệnh.";
                        return -1;
                    }
                    proc.WaitForExit();
                    lock (errSb)
                    {
                        stderr = errSb.ToString().Trim();
                    }
                    return proc.ExitCode;
                }
            }
            catch (Exception ex)
            {
                stderr = ex.Message;
                return -1;
            }
        }

        private static bool? IsServiceEnabled(string serviceName)
        {
            int? startType = ReadHklmDword(@"SYSTEM\CurrentControlSet\Services\" + serviceName, "Start");
            if (!startType.HasValue) return null;
            return startType.Value != 4;
        }
    }
}
