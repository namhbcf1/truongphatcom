using System;
using WinTweaker.Models;

namespace WinTweaker.Engine
{
    /// <summary>
    /// Enforces Safe Gaming Mode protections for Anti-Cheat (Vanguard, Faceit AC, LoL),
    /// Windows Defender/SmartScreen, Windows Update, Bluetooth, Store/Xbox, Printers, and System Restore.
    /// </summary>
    public static class SafeGuardPolicy
    {
        private static readonly string[] AllowedSecurityIds = new string[]
        {
            "security-tdr-delay-increase",
            "security-tdr-ddi-delay-increase"
        };

        public static bool IsProtected(TweakItem tweak)
        {
            string reason;
            return IsProtected(tweak, out reason);
        }

        public static bool IsProtected(TweakItem tweak, out string reason)
        {
            reason = null;
            if (tweak == null || string.IsNullOrEmpty(tweak.id))
            {
                return false;
            }

            string id = tweak.id.ToLowerInvariant();
            string cat = tweak.category != null ? tweak.category.ToLowerInvariant() : "";

            // 1. System Restore / Recovery / VSS
            if (ContainsAny(id, "system-restore", "recovery-backup", "disable-sr", "vss"))
            {
                reason = "Bảo vệ: System Restore & Khôi phục hệ thống";
                return true;
            }

            // 2. Windows Defender & SmartScreen
            if (ContainsAny(id, "defender", "smartscreen", "wtds", "antispyware", "pua-protection",
                "block-at-first", "controlled-folder", "network-protection", "windows-security"))
            {
                reason = "Bảo vệ: Windows Defender & SmartScreen";
                return true;
            }

            // 3. Windows Update
            if (ContainsAny(id, "wu-", "-wu-", "windows-update", "no-auto-update", "driver-search",
                "p2p-updates", "update-service", "wuauserv", "usosvc", "allow-optional-content",
                "allow-mu-service", "root-auto-update"))
            {
                reason = "Bảo vệ: Windows Update";
                return true;
            }

            // 4. Bluetooth
            if (ContainsAny(id, "bluetooth", "bth", "app-access-radios"))
            {
                reason = "Bảo vệ: Bluetooth & Radio";
                return true;
            }

            // 5. Microsoft Store / Xbox / GameInput / GameDVR
            if (ContainsAny(id, "store", "xbox", "xbl", "gameinput", "gamedvr", "broadcast-cdp", "wsappx", "appx"))
            {
                reason = "Bảo vệ: Microsoft Store & Xbox";
                return true;
            }

            // 6. Printers / Print Spooler & LAN/NCSI connectivity
            if (ContainsAny(id, "printer", "printing", "spooler", "print-"))
            {
                reason = "Bảo vệ: Máy in (Print Spooler)";
                return true;
            }

            if (ContainsAny(id, "active-probing", "passive-polling", "directaccess-passive-mode", "nca-passive-mode", "ncsi"))
            {
                reason = "Bảo vệ: Trạng thái mạng Windows NCSI (tránh lỗi ảo No Internet)";
                return true;
            }

            if (ContainsAny(id, "disable-ipv6", "disable-mdns"))
            {
                reason = "Bảo vệ: Mạng LAN, Máy in Wi-Fi & Microsoft Store";
                return true;
            }

            // 7. Anti-Cheat / Kernel Security (Vanguard/Valorant, Faceit AC/CS2, LoL)
            if (ContainsAny(id, "vbs", "hvci", "deviceguard", "systemguard", "credentialguard",
                "lsa-cfg", "shadow-stacks", "vulnerable-driver", "mitigation", "spectre",
                "meltdown", "uac", "firewall", "tpm", "secure-boot", "secureboot", "hyperv",
                "hyper-v", "bcd-", "watchdog", "force-tsc", "wpbt", "dpc-watchdog",
                "credui-disable-password-reveal", "password-reveal"))
            {
                reason = "Bảo vệ: Anti-Cheat / Kernel Security";
                return true;
            }

            if (cat == "security")
            {
                for (int i = 0; i < AllowedSecurityIds.Length; i++)
                {
                    if (string.Equals(id, AllowedSecurityIds[i], StringComparison.OrdinalIgnoreCase))
                    {
                        return false;
                    }
                }
                reason = "Bảo vệ: Anti-Cheat & Bảo mật Windows";
                return true;
            }

            return false;
        }

        private static bool ContainsAny(string text, params string[] tokens)
        {
            if (string.IsNullOrEmpty(text) || tokens == null) return false;
            for (int i = 0; i < tokens.Length; i++)
            {
                if (text.IndexOf(tokens[i], StringComparison.Ordinal) >= 0)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
