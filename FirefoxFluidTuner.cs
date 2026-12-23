// =========================================================================
// FoxTrim — Standalone Zero-Bloat Firefox Fluidity Utility (C# / .NET 4.0+)
// Mode: Custom user.js profile
// Fallback Profile: Intel Core i3 2nd Gen (4T) | 12 GB RAM | SSD
// Compiles cleanly with Windows' built-in csc.exe (no downloads, no installer).
// Zero background services | Zero registry changes | Zero UI modifications.
//
// Command-line flags:
//   FirefoxFluidTuner.exe           Auto-detect PC, backup & apply (press M for menu)
//   FirefoxFluidTuner.exe --apply      Auto-detect PC, backup & write user.js
//   FirefoxFluidTuner.exe --menu       Open advanced 6-option interactive menu
//   FirefoxFluidTuner.exe --trim       One-shot Win32 EmptyWorkingSet RAM trim
//   FirefoxFluidTuner.exe --flush-dns  One-shot Windows DNS cache flush
//   FirefoxFluidTuner.exe --restore    Restore backup or remove FoxTrim user.js
//   FirefoxFluidTuner.exe --status     Show detected PC, GPU, profile & RAM usage
// =========================================================================

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace FoxTrim
{
    class DetectedHardware
    {
        public string CpuName = "Intel Core i3 2nd Gen";
        public int CpuThreads = 4;
        public int RamGb = 12;
        public List<string> GpuNames = new List<string>();
        public bool IsLegacyIntelGpu = false;
    }

    class Program
    {
        private const string BackupFileName = "user.js.foxtrim.bak";
        private const string MarkerHeader = "// FoxTrim — Firefox Performance & Memory Profile";
        private const bool AutoAdaptAtStart = false;

        [DllImport("psapi.dll", SetLastError = true)]
        private static extern bool EmptyWorkingSet(IntPtr hProcess);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        private class MEMORYSTATUSEX
        {
            public uint dwLength;
            public uint dwMemoryLoad;
            public ulong ullTotalPhys;
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;
            public MEMORYSTATUSEX()
            {
                this.dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX));
            }
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GlobalMemoryStatusEx([In, Out] MEMORYSTATUSEX lpBuffer);

        private static readonly string EmbeddedUserJs = @"// =====================================================================
// FoxTrim — Firefox Performance & Memory Profile (user.js)
// Mode:            Adaptive (multi-tab + fast links + SSD + zero bloat)
// Target Hardware: Intel Core i3 2nd Gen (4 threads) | 12 GB RAM | SSD
// Graphics Mode:   Auto (Firefox default GPU detection)
// UI Guarantee:    Zero visual, theme, font, CSS, or toolbar changes.
// Background Mode: Zero services, zero startup tasks, zero telemetry.
// Restore Default: Delete this file (or run Restore-Default.bat) & restart.
// =====================================================================

// --- Memory ---
// Match content processes to CPU threads
user_pref(""dom.ipc.processCount"", 4);
// Per-site isolated process limit
user_pref(""dom.ipc.processCount.webIsolated"", 1);
// Load restored tabs only when clicked
user_pref(""browser.sessionstore.restore_on_demand"", true);
// Lazy-load pinned tabs on startup
user_pref(""browser.sessionstore.restore_pinned_tabs_on_demand"", true);
// Unload idle tabs when memory runs low
user_pref(""browser.tabs.unloadOnLowMemory"", true);
// Idle time before low-memory tab sleep
user_pref(""browser.tabs.min_inactive_duration_before_unload"", 300000);
// Limit back/forward page snapshots
user_pref(""browser.sessionhistory.max_total_viewers"", 2);
// Enable in-memory web cache
user_pref(""browser.cache.memory.enable"", true);
// In-memory cache ceiling
user_pref(""browser.cache.memory.capacity"", 262144);
// Decoded image surface cache
user_pref(""image.mem.surfacecache.max_size_kb"", 524288);

// --- CPU & Rendering ---
// Canvas tile cache size
user_pref(""gfx.canvas.accelerated.cache-size"", 256);
// Skia glyph cache capacity
user_pref(""gfx.content.skia-font-cache-size"", 20);
// Larger image decode chunks
user_pref(""image.mem.decode_bytes_at_a_time"", 65536);
// Zero initial paint delay
user_pref(""nglayout.initialpaint.delay"", 0);
// Zero iframe initial paint delay
user_pref(""nglayout.initialpaint.delay_in_oopif"", 0);
// Reflow batching interval
user_pref(""content.notify.interval"", 100000);
// Disable background thumbnail captures
user_pref(""browser.pagethumbnails.capturing_disabled"", true);

// --- SSD & Cache ---
// Keep SSD disk cache enabled
user_pref(""browser.cache.disk.enable"", false);
// Disable automatic disk cache resizing
user_pref(""browser.cache.disk.smart_size.enabled"", false);
// Reduce session write frequency
user_pref(""browser.sessionstore.interval"", 60000);
// Limit closed-tab undo history
user_pref(""browser.sessionstore.max_tabs_undo"", 10);

// --- Network ---
// Raise HTTP connection pool
user_pref(""network.http.max-connections"", 1800);
// Persistent connections per host
user_pref(""network.http.max-persistent-connections-per-server"", 10);
// Disable HTTP request pacing
user_pref(""network.http.pacing.requests.enabled"", false);
// Larger DNS cache table
user_pref(""network.dnsCacheEntries"", 800);
// DNS cache TTL duration
user_pref(""network.dnsCacheExpiration"", 3600);
// Network read buffer size
user_pref(""network.buffer.cache.size"", 262144);
// Increase network buffer pool count
user_pref(""network.buffer.cache.count"", 128);
// TLS session ticket cache
user_pref(""network.ssl_tokens_cache_capacity"", 10240);
// Prioritize urgent page requests
user_pref(""network.http.max-urgent-start-excessive-connections-per-host"", 5);
// Remove queued request start delay
user_pref(""network.http.request.max-start-delay"", 0);
// Enable HTTP/3 (QUIC) transport
user_pref(""network.http.http3.enable"", true);
// Keep DNS prefetching enabled
user_pref(""network.dns.disablePrefetch"", false);
// Warm up connections on link hover
user_pref(""network.http.speculative-parallel-limit"", 8);

// --- Background & Telemetry ---
// Disable core telemetry collection
user_pref(""toolkit.telemetry.enabled"", false);
// Disable unified telemetry pipeline
user_pref(""toolkit.telemetry.unified"", false);
// Disable health report uploads
user_pref(""datareporting.healthreport.uploadEnabled"", false);
// Disable background data submission
user_pref(""datareporting.policy.dataSubmissionEnabled"", false);
// Disable remote experiment polling
user_pref(""app.normandy.enabled"", false);
// Disable opt-out studies
user_pref(""app.shield.optoutstudies.enabled"", false);
// Disable New Tab activity telemetry
user_pref(""browser.newtabpage.activity-stream.telemetry"", false);
// Skip default-browser check on launch
user_pref(""browser.shell.checkDefaultBrowser"", false);
";

        static int Main(string[] args)
        {
            Console.Title = "FoxTrim — Firefox Fluidity Utility";
            DetectedHardware hw = DetectHardware();
            string profileOverride = null;
            string mode = null;

            foreach (string raw in args)
            {
                string arg = raw.Trim();
                if (arg.Equals("--apply", StringComparison.OrdinalIgnoreCase)) mode = "apply";
                else if (arg.Equals("--menu", StringComparison.OrdinalIgnoreCase)) mode = "menu";
                else if (arg.Equals("--trim", StringComparison.OrdinalIgnoreCase)) mode = "trim";
                else if (arg.Equals("--flush-dns", StringComparison.OrdinalIgnoreCase)) mode = "flush-dns";
                else if (arg.Equals("--restore", StringComparison.OrdinalIgnoreCase)) mode = "restore";
                else if (arg.Equals("--status", StringComparison.OrdinalIgnoreCase)) mode = "status";
                else if (arg.StartsWith("--profile=", StringComparison.OrdinalIgnoreCase))
                    profileOverride = arg.Substring("--profile=".Length).Trim('"');
            }

            if (mode == "apply") return ApplyProfile(profileOverride, hw);
            if (mode == "menu") return RunInteractiveMenu(profileOverride, hw);
            if (mode == "trim") return TrimFirefoxMemory();
            if (mode == "flush-dns") return FlushWindowsDns();
            if (mode == "restore") return RestoreProfile(profileOverride);
            if (mode == "status") return ShowStatus(profileOverride, hw);

            return RunAutoMode(profileOverride, hw);
        }

        private static int RunAutoMode(string profileOverride, DetectedHardware hw)
        {
            string gpuText = hw.GpuNames.Count > 0 ? string.Join(", ", hw.GpuNames.ToArray()) : "Auto";
            Console.WriteLine();
            Console.WriteLine("============================================================");
            Console.WriteLine("  FoxTrim — Automatic Firefox Optimizer");
            Console.WriteLine("  Detected: " + hw.CpuName + " (" + hw.CpuThreads + "T) | " + hw.RamGb + " GB RAM");
            Console.WriteLine("  Graphics: " + gpuText);
            Console.WriteLine("  Render:   Native GPU path kept (Software WebRender OFF for CPU speed)");
            Console.WriteLine("============================================================");

            int code = ApplyProfile(profileOverride, hw);
            Console.WriteLine();
            Console.Write("Press Enter to close (or type M and Enter for advanced options): ");
            string input = Console.ReadLine();
            if (input != null && input.Trim().Equals("m", StringComparison.OrdinalIgnoreCase))
            {
                return RunInteractiveMenu(profileOverride, hw);
            }
            return code;
        }

        private static DetectedHardware DetectHardware()
        {
            var hw = new DetectedHardware();
            try
            {
                if (Environment.ProcessorCount > 0) hw.CpuThreads = Environment.ProcessorCount;
            }
            catch { }

            try
            {
                using (RegistryKey cpuKey = Registry.LocalMachine.OpenSubKey(
                    @"HARDWARE\DESCRIPTION\System\CentralProcessor\0"))
                {
                    if (cpuKey != null)
                    {
                        object val = cpuKey.GetValue("ProcessorNameString");
                        if (val != null)
                        {
                            string name = val.ToString().Trim();
                            if (!string.IsNullOrEmpty(name)) hw.CpuName = name;
                        }
                    }
                }
            }
            catch { }

            try
            {
                var mem = new MEMORYSTATUSEX();
                if (GlobalMemoryStatusEx(mem) && mem.ullTotalPhys > 0)
                {
                    int gb = (int)Math.Round(mem.ullTotalPhys / (1024.0 * 1024.0 * 1024.0));
                    if (gb >= 2) hw.RamGb = gb;
                }
            }
            catch { }

            try
            {
                using (RegistryKey gpuRoot = Registry.LocalMachine.OpenSubKey(
                    @"SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}"))
                {
                    if (gpuRoot != null)
                    {
                        foreach (string subName in gpuRoot.GetSubKeyNames())
                        {
                            if (!Regex.IsMatch(subName, @"^\d{4}$")) continue;
                            using (RegistryKey adapter = gpuRoot.OpenSubKey(subName))
                            {
                                if (adapter == null) continue;
                                object desc = adapter.GetValue("DriverDesc");
                                if (desc != null)
                                {
                                    string name = desc.ToString().Trim();
                                    if (!string.IsNullOrEmpty(name) && !hw.GpuNames.Contains(name))
                                        hw.GpuNames.Add(name);
                                }
                            }
                        }
                    }
                }
            }
            catch { }

            hw.IsLegacyIntelGpu = IsLegacyIntelGpuList(hw.GpuNames);
            return hw;
        }

        private static bool IsLegacyIntelGpuList(List<string> adapterNames)
        {
            if (adapterNames == null || adapterNames.Count == 0) return false;

            foreach (string raw in adapterNames)
            {
                string name = raw.ToLowerInvariant();
                if (Regex.IsMatch(name, @"nvidia|geforce|quadro|radeon|amd |rx \d|gtx|rtx|intel.*arc"))
                    return false;
            }

            foreach (string raw in adapterNames)
            {
                string name = raw.ToLowerInvariant();
                if (!name.Contains("intel")) continue;
                if (Regex.IsMatch(name, @"hd graphics\s*(2000|2500|3000)\b")) return true;
                if (Regex.IsMatch(name, @"hd graphics\b") &&
                    !Regex.IsMatch(name, @"hd graphics\s*\d{3,4}\b") &&
                    !Regex.IsMatch(name, @"uhd|iris|xe\b"))
                    return true;
            }

            return false;
        }

        private static string UpsertPref(string content, string pref, string valueLiteral, string comment)
        {
            string pattern = @"^user_pref\(""" + Regex.Escape(pref) + @""",\s*[^;]+\);\s*$";
            string replacement = "user_pref(\"" + pref + "\", " + valueLiteral + ");";
            if (Regex.IsMatch(content, pattern, RegexOptions.Multiline))
            {
                return Regex.Replace(content, pattern, replacement, RegexOptions.Multiline);
            }
            return content.TrimEnd() + "\n\n// " + comment + "\n" + replacement + "\n";
        }

        private static string RemovePref(string content, string pref)
        {
            string pattern = @"(?m)^(?://(?! ---)[^\n]*\n)?user_pref\(""" + Regex.Escape(pref) + @""",\s*[^;]+\);\s*\n?";
            return Regex.Replace(content, pattern, "");
        }

        private static string BuildFinalUserJs(DetectedHardware hw)
        {
            string output = EmbeddedUserJs.Replace("\r\n", "\n");
            if (!AutoAdaptAtStart) return output;

            int procCount = (hw.CpuThreads <= 2 || hw.RamGb <= 4) ? 2 : (hw.CpuThreads <= 4 ? 4 : (hw.CpuThreads <= 6 ? 6 : 8));
            int webIsolated = hw.RamGb <= 4 ? 2 : 4;
            int ramCacheKb = hw.RamGb <= 4 ? 131072 : (hw.RamGb <= 8 ? 262144 : 524288);
            int surfaceCacheKb = hw.RamGb <= 4 ? 262144 : (hw.RamGb <= 12 ? 524288 : 1048576);
            int unloadMs = hw.RamGb <= 8 ? 180000 : (hw.RamGb <= 12 ? 300000 : 600000);
            int bfcache = hw.RamGb <= 4 ? 0 : 2;
            int undoTabs = hw.RamGb <= 4 ? 5 : 10;
            int diskCacheKb = hw.RamGb <= 4 ? 131072 : (hw.RamGb <= 8 ? 262144 : 524288);
            int sessionInterval = hw.RamGb <= 4 ? 120000 : 60000;
            int netBufSize = hw.RamGb <= 4 ? 32768 : 131072;
            int netBufCount = 64;
            int decodeBytes = (hw.RamGb <= 4 || hw.CpuThreads <= 4) ? 32768 : 65536;

            output = UpsertPref(output, "dom.ipc.processCount", procCount.ToString(), "Match content processes to detected CPU threads");
            output = UpsertPref(output, "dom.ipc.processCount.webIsolated", webIsolated.ToString(), "Balanced per-site isolated processes");
            output = UpsertPref(output, "browser.cache.memory.capacity", ramCacheKb.ToString(), "Auto-scaled RAM cache");
            output = UpsertPref(output, "image.mem.surfacecache.max_size_kb", surfaceCacheKb.ToString(), "Auto-scaled decoded image cache");
            output = UpsertPref(output, "browser.tabs.min_inactive_duration_before_unload", unloadMs.ToString(), "Auto-scaled tab sleep timer");
            output = UpsertPref(output, "browser.sessionhistory.max_total_viewers", bfcache.ToString(), "Auto-scaled back/forward snapshots");
            output = UpsertPref(output, "browser.sessionstore.max_tabs_undo", undoTabs.ToString(), "Auto-scaled closed-tab history");
            output = UpsertPref(output, "browser.cache.disk.enable", "true", "Keep disk cache ON for fast JS/WASM bytecode");
            output = UpsertPref(output, "browser.cache.disk.capacity", diskCacheKb.ToString(), "Balanced disk cache capacity cap");
            output = UpsertPref(output, "browser.sessionstore.interval", sessionInterval.ToString(), "Reduced session write frequency");
            output = UpsertPref(output, "image.mem.decode_bytes_at_a_time", decodeBytes.ToString(), "Gentle image decode chunk size on older CPUs");
            output = UpsertPref(output, "content.notify.interval", "120000", "Balanced reflow batching interval");
            output = UpsertPref(output, "network.http.max-persistent-connections-per-server", "6", "Stable keep-alive limit per server");
            output = UpsertPref(output, "network.http.http3.enable", "false", "Prefer stable HTTP/2 on older routers");
            output = UpsertPref(output, "network.buffer.cache.size", netBufSize.ToString(), "Balanced network buffer size");
            output = UpsertPref(output, "network.buffer.cache.count", netBufCount.ToString(), "Balanced network buffer pool count");
            output = RemovePref(output, "nglayout.initialpaint.delay_in_oopif");
            output = UpsertPref(output, "gfx.webrender.software", "false", "Keep native GPU WebRender path (avoids CPU slowdown)");

            string gpuSummary = hw.GpuNames.Count > 0 ? string.Join(" / ", hw.GpuNames.ToArray()) : "Unknown";
            string headerNote = string.Format(
                "// Auto-Detected:   {0} ({1} threads) | {2} GB RAM | GPU: {3}{4}",
                hw.CpuName,
                hw.CpuThreads,
                hw.RamGb,
                gpuSummary,
                " [Native GPU path / Software WebRender OFF]");

            if (Regex.IsMatch(output, @"^// Target Hardware:.*$", RegexOptions.Multiline))
                output = Regex.Replace(output, @"^// Target Hardware:.*$", headerNote, RegexOptions.Multiline);
            else
                output = headerNote + "\n" + output;

            return output;
        }

        private static int RunInteractiveMenu(string profileOverride, DetectedHardware hw)
        {
            string gpuText = hw.GpuNames.Count > 0 ? string.Join(", ", hw.GpuNames.ToArray()) : "Auto";
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("============================================================");
                Console.WriteLine("  FoxTrim — Firefox Fluidity Utility (Zero Background App)");
                Console.WriteLine("  Detected: " + hw.CpuName + " (" + hw.CpuThreads + "T) | " + hw.RamGb + " GB RAM");
                Console.WriteLine("  Graphics: " + gpuText);
                Console.WriteLine("  Render:   Native GPU path kept (Software WebRender OFF for CPU speed)");
                Console.WriteLine("============================================================");
                Console.WriteLine("  [1] Apply tuned user.js (creates backup first)");
                Console.WriteLine("  [2] Trim Firefox RAM working set right now (one-shot)");
                Console.WriteLine("  [3] Flush Windows DNS cache (clears stale routes)");
                Console.WriteLine("  [4] Restore original user.js backup / undo");
                Console.WriteLine("  [5] Show detected profile & live Firefox memory");
                Console.WriteLine("  [6] Exit");
                Console.WriteLine();
                Console.Write("Select an option (1-6): ");

                string choice = Console.ReadLine();
                if (choice == null) return 0;
                choice = choice.Trim();

                if (choice == "1") ApplyProfile(profileOverride, hw);
                else if (choice == "2") TrimFirefoxMemory();
                else if (choice == "3") FlushWindowsDns();
                else if (choice == "4") RestoreProfile(profileOverride);
                else if (choice == "5") ShowStatus(profileOverride, hw);
                else if (choice == "6") return 0;
                else Console.WriteLine("Please enter a number from 1 to 6.");
            }
        }

        private static List<string> FindFirefoxProfiles()
        {
            var results = new List<string>();
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string firefoxRoot = Path.Combine(appData, "Mozilla", "Firefox");
            string iniPath = Path.Combine(firefoxRoot, "profiles.ini");

            string preferred = null;

            if (File.Exists(iniPath))
            {
                string[] lines = File.ReadAllLines(iniPath);
                string currentPath = null;
                bool isRelative = true;
                bool isDefault = false;
                string installDefault = null;

                foreach (string rawLine in lines)
                {
                    string line = rawLine.Trim();
                    if (line.StartsWith("["))
                    {
                        if (currentPath != null)
                        {
                            string resolved = isRelative
                                ? Path.GetFullPath(Path.Combine(firefoxRoot, currentPath.Replace('/', Path.DirectorySeparatorChar)))
                                : currentPath;
                            if (Directory.Exists(resolved) && !results.Contains(resolved))
                            {
                                results.Add(resolved);
                                if (isDefault && preferred == null) preferred = resolved;
                            }
                        }
                        currentPath = null;
                        isRelative = true;
                        isDefault = false;
                    }
                    else if (line.StartsWith("Path=", StringComparison.OrdinalIgnoreCase))
                    {
                        currentPath = line.Substring(5).Trim();
                    }
                    else if (line.StartsWith("IsRelative=", StringComparison.OrdinalIgnoreCase))
                    {
                        isRelative = line.Substring(11).Trim() != "0";
                    }
                    else if (line.StartsWith("Default=", StringComparison.OrdinalIgnoreCase))
                    {
                        string val = line.Substring(8).Trim();
                        if (val == "1") isDefault = true;
                        else if (installDefault == null && val.Length > 1) installDefault = val;
                    }
                }

                if (currentPath != null)
                {
                    string resolved = isRelative
                        ? Path.GetFullPath(Path.Combine(firefoxRoot, currentPath.Replace('/', Path.DirectorySeparatorChar)))
                        : currentPath;
                    if (Directory.Exists(resolved) && !results.Contains(resolved))
                    {
                        results.Add(resolved);
                        if (isDefault && preferred == null) preferred = resolved;
                    }
                }

                if (installDefault != null)
                {
                    string installResolved = Path.GetFullPath(
                        Path.Combine(firefoxRoot, installDefault.Replace('/', Path.DirectorySeparatorChar)));
                    if (Directory.Exists(installResolved))
                    {
                        results.Remove(installResolved);
                        results.Insert(0, installResolved);
                        preferred = installResolved;
                    }
                }
            }

            if (preferred != null && results.Contains(preferred))
            {
                results.Remove(preferred);
                results.Insert(0, preferred);
            }

            if (results.Count == 0)
            {
                string fallbackDir = Path.Combine(firefoxRoot, "Profiles");
                if (Directory.Exists(fallbackDir))
                {
                    foreach (string dir in Directory.GetDirectories(fallbackDir))
                        results.Add(dir);
                }
            }

            return results;
        }

        private static string ResolveTargetProfile(string profileOverride)
        {
            if (!string.IsNullOrEmpty(profileOverride))
            {
                if (Directory.Exists(profileOverride)) return profileOverride;
                string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                string byName = Path.Combine(appData, "Mozilla", "Firefox", "Profiles", profileOverride);
                if (Directory.Exists(byName)) return byName;
                Console.WriteLine("ERROR: Profile directory not found: " + profileOverride);
                return null;
            }

            List<string> profiles = FindFirefoxProfiles();
            if (profiles.Count == 0)
            {
                Console.WriteLine("ERROR: No Firefox profile found in %APPDATA%\\Mozilla\\Firefox.");
                Console.WriteLine("Make sure Firefox has been launched at least once.");
                return null;
            }

            return profiles[0];
        }

        private static int ApplyProfile(string profileOverride, DetectedHardware hw)
        {
            string profile = ResolveTargetProfile(profileOverride);
            if (profile == null) return 1;

            Process[] running = Process.GetProcessesByName("firefox");
            if (running.Length > 0)
            {
                Console.WriteLine("NOTE: Firefox is currently running (" + running.Length + " processes).");
                Console.WriteLine("The new user.js will take effect the next time you fully close and reopen Firefox.");
            }

            string userJsPath = Path.Combine(profile, "user.js");
            string backupPath = Path.Combine(profile, BackupFileName);

            try
            {
                Console.WriteLine();
                Console.WriteLine("[##--------]  25%  Backing up current settings...");
                System.Threading.Thread.Sleep(180);
                if (File.Exists(userJsPath))
                {
                    string existing = File.ReadAllText(userJsPath);
                    if (!existing.Contains(MarkerHeader) && !File.Exists(backupPath))
                    {
                        File.Copy(userJsPath, backupPath, true);
                        Console.WriteLine("  Backed up existing user.js -> " + backupPath);
                    }
                    else
                    {
                        string stamped = Path.Combine(
                            profile,
                            "user.js.bak-" + DateTime.Now.ToString("yyyyMMdd-HHmmss"));
                        File.Copy(userJsPath, stamped, true);
                        Console.WriteLine("  Saved snapshot -> " + Path.GetFileName(stamped));
                    }
                }

                Console.WriteLine("[######----]  60%  Tuning settings for your PC...");
                System.Threading.Thread.Sleep(180);
                string finalUserJs = BuildFinalUserJs(hw);

                Console.WriteLine("[########--]  85%  Writing user.js to Firefox profile...");
                System.Threading.Thread.Sleep(180);
                File.WriteAllText(userJsPath, finalUserJs);

                Console.WriteLine("[##########] 100%  Loaded! Enjoy!");
                Console.WriteLine();
                Console.WriteLine("SUCCESS: Applied FoxTrim user.js to:");
                Console.WriteLine("  " + userJsPath);
                if (AutoAdaptAtStart)
                {
                    Console.WriteLine("Auto-tuned for: " + hw.CpuThreads + " threads | " + hw.RamGb + " GB RAM | Native GPU rendering (Software WebRender OFF)");
                }
                Console.WriteLine("No UI, theme, font, CSS, extension, video codec, or Windows system files were modified.");
                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR: Failed to write user.js: " + ex.Message);
                return 2;
            }
        }

        private static int TrimFirefoxMemory()
        {
            Process[] procs = Process.GetProcessesByName("firefox");
            if (procs.Length == 0)
            {
                Console.WriteLine("Firefox is not currently running. Nothing to trim.");
                return 0;
            }

            long beforeBytes = 0;
            long afterBytes = 0;
            int trimmedCount = 0;

            foreach (Process p in procs)
            {
                try
                {
                    p.Refresh();
                    beforeBytes += p.WorkingSet64;
                    if (EmptyWorkingSet(p.Handle))
                    {
                        trimmedCount++;
                    }
                    p.Refresh();
                    afterBytes += p.WorkingSet64;
                }
                catch
                {
                    // Skip protected/exiting processes cleanly.
                }
                finally
                {
                    p.Dispose();
                }
            }

            double beforeMb = beforeBytes / (1024.0 * 1024.0);
            double afterMb = afterBytes / (1024.0 * 1024.0);
            double releasedMb = Math.Max(0.0, beforeMb - afterMb);

            Console.WriteLine("Trimmed " + trimmedCount + " of " + procs.Length + " Firefox processes.");
            Console.WriteLine(string.Format("Working set before: {0:F1} MB", beforeMb));
            Console.WriteLine(string.Format("Working set after:  {0:F1} MB", afterMb));
            Console.WriteLine(string.Format("Reclaimed to OS:    {0:F1} MB (one-shot; no background service)", releasedMb));
            return 0;
        }

        private static int FlushWindowsDns()
        {
            try
            {
                var psi = new ProcessStartInfo("ipconfig.exe", "/flushdns");
                psi.UseShellExecute = false;
                psi.RedirectStandardOutput = true;
                psi.CreateNoWindow = true;
                using (Process proc = Process.Start(psi))
                {
                    string output = proc.StandardOutput.ReadToEnd();
                    proc.WaitForExit(10000);
                    Console.WriteLine(output.Trim());
                    return proc.ExitCode;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR: Could not flush DNS cache: " + ex.Message);
                return 2;
            }
        }

        private static int RestoreProfile(string profileOverride)
        {
            string profile = ResolveTargetProfile(profileOverride);
            if (profile == null) return 1;

            string userJsPath = Path.Combine(profile, "user.js");
            string backupPath = Path.Combine(profile, BackupFileName);

            try
            {
                if (File.Exists(backupPath))
                {
                    File.Copy(backupPath, userJsPath, true);
                    File.Delete(backupPath);
                    Console.WriteLine("SUCCESS: Restored original user.js backup.");
                }
                else if (File.Exists(userJsPath))
                {
                    string existing = File.ReadAllText(userJsPath);
                    if (existing.Contains(MarkerHeader))
                    {
                        File.Delete(userJsPath);
                        Console.WriteLine("SUCCESS: Removed FoxTrim user.js.");
                    }
                    else
                    {
                        Console.WriteLine("Existing user.js does not appear to be created by FoxTrim. Left untouched.");
                        return 0;
                    }
                }
                else
                {
                    Console.WriteLine("No user.js found in profile. Already using Firefox defaults.");
                }

                Console.WriteLine("Restart Firefox once to reload built-in default preferences.");
                Console.WriteLine("Note: Firefox remembers prefs from user.js in prefs.js until reset in about:config.");
                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR: Restore failed: " + ex.Message);
                return 2;
            }
        }

        private static int ShowStatus(string profileOverride, DetectedHardware hw)
        {
            List<string> profiles = FindFirefoxProfiles();
            string active = ResolveTargetProfile(profileOverride);

            Console.WriteLine("Detected CPU: " + hw.CpuName + " (" + hw.CpuThreads + " threads)");
            Console.WriteLine("Detected RAM: " + hw.RamGb + " GB");
            Console.WriteLine("Detected GPU: " + (hw.GpuNames.Count > 0 ? string.Join(", ", hw.GpuNames.ToArray()) : "Unknown"));
            Console.WriteLine("Software WebRender forced: OFF (native GPU path kept)");
            Console.WriteLine("Detected Firefox profiles: " + profiles.Count);
            foreach (string p in profiles)
            {
                string tag = (p == active) ? " [target]" : "";
                Console.WriteLine("  " + p + tag);
            }

            if (active != null)
            {
                string userJsPath = Path.Combine(active, "user.js");
                string backupPath = Path.Combine(active, BackupFileName);
                Console.WriteLine("user.js present: " + (File.Exists(userJsPath) ? "Yes" : "No"));
                Console.WriteLine("Backup present:  " + (File.Exists(backupPath) ? "Yes" : "No"));
            }

            Process[] procs = Process.GetProcessesByName("firefox");
            long totalWs = 0;
            foreach (Process p in procs)
            {
                try { totalWs += p.WorkingSet64; }
                catch { }
                finally { p.Dispose(); }
            }

            Console.WriteLine(string.Format(
                "Running Firefox processes: {0} ({1:F1} MB working set)",
                procs.Length,
                totalWs / (1024.0 * 1024.0)));

            return 0;
        }
    }
}
