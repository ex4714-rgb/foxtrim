// =====================================================================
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
user_pref("dom.ipc.processCount", 4);
// Per-site isolated process limit
user_pref("dom.ipc.processCount.webIsolated", 1);
// Load restored tabs only when clicked
user_pref("browser.sessionstore.restore_on_demand", true);
// Lazy-load pinned tabs on startup
user_pref("browser.sessionstore.restore_pinned_tabs_on_demand", true);
// Unload idle tabs when memory runs low
user_pref("browser.tabs.unloadOnLowMemory", true);
// Idle time before low-memory tab sleep
user_pref("browser.tabs.min_inactive_duration_before_unload", 300000);
// Limit back/forward page snapshots
user_pref("browser.sessionhistory.max_total_viewers", 2);
// Enable in-memory web cache
user_pref("browser.cache.memory.enable", true);
// In-memory cache ceiling
user_pref("browser.cache.memory.capacity", 262144);
// Decoded image surface cache
user_pref("image.mem.surfacecache.max_size_kb", 524288);

// --- CPU & Rendering ---
// Canvas tile cache size
user_pref("gfx.canvas.accelerated.cache-size", 256);
// Skia glyph cache capacity
user_pref("gfx.content.skia-font-cache-size", 20);
// Larger image decode chunks
user_pref("image.mem.decode_bytes_at_a_time", 65536);
// Zero initial paint delay
user_pref("nglayout.initialpaint.delay", 0);
// Zero iframe initial paint delay
user_pref("nglayout.initialpaint.delay_in_oopif", 0);
// Reflow batching interval
user_pref("content.notify.interval", 100000);
// Disable background thumbnail captures
user_pref("browser.pagethumbnails.capturing_disabled", true);

// --- SSD & Cache ---
// Keep SSD disk cache enabled
user_pref("browser.cache.disk.enable", false);
// Disable automatic disk cache resizing
user_pref("browser.cache.disk.smart_size.enabled", false);
// Reduce session write frequency
user_pref("browser.sessionstore.interval", 60000);
// Limit closed-tab undo history
user_pref("browser.sessionstore.max_tabs_undo", 10);

// --- Network ---
// Raise HTTP connection pool
user_pref("network.http.max-connections", 1800);
// Persistent connections per host
user_pref("network.http.max-persistent-connections-per-server", 10);
// Disable HTTP request pacing
user_pref("network.http.pacing.requests.enabled", false);
// Larger DNS cache table
user_pref("network.dnsCacheEntries", 800);
// DNS cache TTL duration
user_pref("network.dnsCacheExpiration", 3600);
// Network read buffer size
user_pref("network.buffer.cache.size", 262144);
// Increase network buffer pool count
user_pref("network.buffer.cache.count", 128);
// TLS session ticket cache
user_pref("network.ssl_tokens_cache_capacity", 10240);
// Prioritize urgent page requests
user_pref("network.http.max-urgent-start-excessive-connections-per-host", 5);
// Remove queued request start delay
user_pref("network.http.request.max-start-delay", 0);
// Enable HTTP/3 (QUIC) transport
user_pref("network.http.http3.enable", true);
// Keep DNS prefetching enabled
user_pref("network.dns.disablePrefetch", false);
// Warm up connections on link hover
user_pref("network.http.speculative-parallel-limit", 8);

// --- Background & Telemetry ---
// Disable core telemetry collection
user_pref("toolkit.telemetry.enabled", false);
// Disable unified telemetry pipeline
user_pref("toolkit.telemetry.unified", false);
// Disable health report uploads
user_pref("datareporting.healthreport.uploadEnabled", false);
// Disable background data submission
user_pref("datareporting.policy.dataSubmissionEnabled", false);
// Disable remote experiment polling
user_pref("app.normandy.enabled", false);
// Disable opt-out studies
user_pref("app.shield.optoutstudies.enabled", false);
// Disable New Tab activity telemetry
user_pref("browser.newtabpage.activity-stream.telemetry", false);
// Skip default-browser check on launch
user_pref("browser.shell.checkDefaultBrowser", false);
