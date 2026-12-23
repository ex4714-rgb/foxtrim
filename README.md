# FoxTrim

<p align="center">
  <img src="https://i.postimg.cc/kXLtPM4z/foxtrim-logo.png" alt="FoxTrim dark workstation showcase" width="25%" />
</p>

**Lightweight, zero-bloat Firefox performance, multi-tab memory, SSD, and connection optimizer for Windows.**  
Built for real hardware (tested on a 2011 **Intel Core i3 2nd Gen**, **12 GB RAM**, **SSD**) — zero background services, zero registry edits, zero UI or extension changes, and **100% locally compiled from readable C# source**.

---

## Why FoxTrim?

Most browser "tweakers" either ship opaque binaries, force placebo `about:config` flags that break hardware rendering, or run tray daemons in the background. FoxTrim takes a strict, measurable approach:

- **Eliminates multi-tab startup freezes** via lazy session restore (`restore_on_demand` for standard and pinned tabs) and low-memory idle tab unloading.
- **Keeps native GPU rendering active** (`gfx.webrender.software = false`) and preserves a capped **512 MB** SSD disk cache (`browser.cache.disk.enable = true`) so JavaScript & WebAssembly bytecode stays fast across reloads.
- **Cuts SSD session-recovery writes by 4×** by spacing crash-recovery snapshots from every `15 s` to every `60 s` (`120 s` on HDD / 4 GB systems).
- **Reduces connection & TLS startup latency** with larger DNS/TLS session ticket caches, expanded HTTP pools, urgent-start request priority, and stable HTTP/2.
- **Compiles locally on your own machine** via Windows' built-in `.NET Framework` compiler (`csc.exe`) — inspect every single line of `FirefoxFluidTuner.cs` before running.
- **Zero visual, extension, or codec side effects** — writes `0` CSS tweaks, `0` `extensions.*` rules, and `0` `media.*` video player changes.

---

## Verified Benchmarks

Real before-and-after runs captured on **Windows 10 (Intel Core i3 2nd Gen 2C/4T, 12 GB DDR3 RAM, SSD)** comparing **Stock Firefox** vs **FoxTrim (Adaptive Mode, 512 MB RAM/SSD Cache + Native GPU)**:

| Metric / Workload | Stock Firefox | With FoxTrim | Delta |
| --- | --- | --- | --- |
| **JetStream 3.0** (JS & WebAssembly throughput) | `26.92` | **`28.06`** *(2 active tabs)* | **+4.2%** |
| **Speedometer 3.1** (UI & DOM responsiveness) | `3.41 ± 0.18` | **`3.59 ± 0.12`** | **+5.3%** (**-33%** variance) |
| **SSD session snapshot interval** | Every `15 s` | **`60 s`** (`120 s` HDD) | **4× fewer SSD writes** |
| **Background services / tray processes** | `0` | **`0`** | Zero overhead |
| **UI, themes, extensions & video codecs changed** | — | **`0`** | 100% untouched |

### JetStream 3.0 — `26.92` → `28.06` (`+4.2%`)

<table>
  <tr>
    <th width="50%">Stock Firefox (Without FoxTrim) — <code>26.92</code></th>
    <th width="50%">With FoxTrim Active — <code>28.06</code> (+4.2%)</th>
  </tr>
  <tr>
    <td><img src="https://foxtrim.the-agency.eu.cc/assets/jetstream-stock.png" alt="JetStream 3.0 stock Firefox 26.92" /></td>
    <td><img src="https://foxtrim.the-agency.eu.cc/assets/jetstream-foxtrim.jpeg" alt="JetStream 3.0 with FoxTrim 28.06" /></td>
  </tr>
  <tr>
    <td><sub>Clean baseline run before applying FoxTrim profile.</sub></td>
    <td><sub>Measured higher after FoxTrim ON.</sub></td>
  </tr>
</table>

### Speedometer 3.1 — `3.41 ± 0.18` → `3.59 ± 0.12` (`+5.3%`, `-33%` jitter)

<table>
  <tr>
    <th width="50%">Stock Firefox (Without FoxTrim) — <code>3.41 ± 0.18</code></th>
    <th width="50%">With FoxTrim Active — <code>3.59 ± 0.12</code> (+5.3%)</th>
  </tr>
  <tr>
    <td><img src="https://foxtrim.the-agency.eu.cc/assets/speedometer-stock.png" alt="Speedometer 3.1 stock Firefox 3.41" /></td>
    <td><img src="https://foxtrim.the-agency.eu.cc/assets/speedometer-foxtrim.png" alt="Speedometer 3.1 with FoxTrim 3.59" /></td>
  </tr>
  <tr>
    <td><sub>Baseline DOM/CSS/JS responsiveness and ±0.18 frame variance.</sub></td>
    <td><sub>Higher throughput and 33% tighter run-to-run frame pacing (±0.12).</sub></td>
  </tr>
</table>

---

## Quick Setup

1. **[Download the release archive]([[https://github.com/ex4714-rgb/foxtrim/archive/refs/tags/v.1.zip](https://github.com/ex4714-rgb/foxtrim/archive/refs/tags/v.1.zip)](https://github.com/ex4714-rgb/foxtrim/archive/refs/tags/v.1.zip))** (or clone this repository) and extract all files into a normal folder (e.g. `Desktop\FoxTrim`).
2. **Close Firefox completely** (make sure no background `firefox.exe` window remains open).
3. **Double-click `Build-EXE.bat`**:
   - Locates `csc.exe` (Windows built-in .NET Framework 4.0+ C# compiler).
   - Compiles `FirefoxFluidTuner.cs` locally into a ~15 KB standalone `FirefoxFluidTuner.exe`.
   - Automatically detects your CPU, RAM, and GPU, backs up any existing `user.js` as `user.js.foxtrim.bak`, writes the tuned `user.js`, and prints **`100%  Loaded! Enjoy!`**.
4. **Reopen Firefox.** You never need to run it again on reboot — Firefox reads `user.js` automatically at startup.

### Instant Rollback

Double-click **`Restore-Default.bat`** (or run `FirefoxFluidTuner.exe --restore`) and restart Firefox. Any original `user.js` you had before FoxTrim is restored from `user.js.foxtrim.bak`.

---

## Technical Architecture

FoxTrim consists of a tiny C# console utility (`FirefoxFluidTuner.cs`) compiled locally by `Build-EXE.bat` plus a clean Firefox `user.js` profile generator.

### 1. Local Zero-Dependency Compilation (`Build-EXE.bat`)

Instead of distributing an unsigned binary compiled elsewhere, `Build-EXE.bat` searches the standard Windows .NET Framework directories:

- `%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe`
- `%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe`
- `%WINDIR%\Microsoft.NET\Framework64\v3.5\csc.exe` / `v3.5`

It compiles `FirefoxFluidTuner.cs` with `/nologo /optimize+ /platform:anycpu` and immediately invokes `FirefoxFluidTuner.exe --apply`.

### 2. Hardware Detection at Runtime (`DetectHardware()`)

At startup, `FirefoxFluidTuner.exe` reads real hardware metrics with zero external libraries or registry writes:

| Signal | Source / API | Purpose |
| --- | --- | --- |
| **Logical CPU threads** | `Environment.ProcessorCount` | Matches `dom.ipc.processCount` to real thread count |
| **Processor model** | Read-only `HKLM\HARDWARE\DESCRIPTION\System\CentralProcessor\0` (`ProcessorNameString`) | Display & diagnostics |
| **Physical RAM** | `kernel32.dll!GlobalMemoryStatusEx` (`ullTotalPhys`) | Scales RAM, image surface, disk cache, and unload timings |
| **GPU adapters** | WMI `SELECT Name FROM Win32_VideoController` *(diagnostics)* | Reports adapter path while keeping `gfx.webrender.software = false` |

### 3. Adaptive Scaling Matrix (`BuildFinalUserJs()`)

Preferences scale automatically to your machine's memory and thread budget:

| Preference | `<= 4 GB` RAM (2T) | `6–8 GB` RAM (4T) | `12 GB+` RAM (4T+) | `16 GB+` RAM (8T) |
| --- | --- | --- | --- | --- |
| `dom.ipc.processCount` | `2` | `4` | `4` | `8` |
| `dom.ipc.processCount.webIsolated` | `2` | `4` | `4` | `4` |
| `browser.cache.memory.capacity` | `128 MB` (`131072`) | `256 MB` (`262144`) | **`512 MB`** (`524288`) | `512 MB` (`524288`) |
| `browser.cache.disk.capacity` | `128 MB` (`131072`) | `256 MB` (`262144`) | **`512 MB`** (`524288`) | `512 MB` (`524288`) |
| `image.mem.surfacecache.max_size_kb` | `256 MB` (`262144`) | `512 MB` (`524288`) | **`512 MB`** (`524288`) | `1024 MB` (`1048576`) |
| `browser.tabs.min_inactive_duration_before_unload` | `3 min` (`180000`) | `3 min` (`180000`) | **`5 min`** (`300000`) | `10 min` (`600000`) |
| `browser.sessionhistory.max_total_viewers` | `0` | `2` | **`2`** | `2` |
| `browser.sessionstore.max_tabs_undo` | `5` | `10` | **`10`** | `10` |
| `browser.sessionstore.interval` | `120 s` (`120000`) | `60 s` (`60000`) | **`60 s`** (`60000`) | `60 s` (`60000`) |
| `gfx.webrender.software` | `false` | `false` | **`false`** | `false` |

### 4. Profile Discovery & Atomic Backup

`FirefoxFluidTuner.exe` parses `%APPDATA%\Mozilla\Firefox\profiles.ini` (handling `[Install*]` default paths, `Default=1` sections, `IsRelative=1` vs absolute paths, and manual `--profile="..."` overrides). Before writing `user.js`, any pre-existing non-FoxTrim `user.js` is preserved as **`user.js.foxtrim.bak`**.

### 5. One-Shot Win32 RAM Trim & DNS Flush

No resident daemon runs in the background. When invoked manually or via `M` menu:

- **`--trim`**: Iterates active `firefox` processes (`Process.GetProcessesByName("firefox")`) and invokes Win32 `psapi.dll!EmptyWorkingSet(proc.Handle)` once, measures `WorkingSet64` delta before/after in MB, prints the reclaimed pages, and **exits immediately**. Active tabs keep working and Windows faults only hot pages back on demand.
- **`--flush-dns`**: Executes `ipconfig.exe /flushdns` cleanly and exits.

### 6. Command-Line Flags (`FirefoxFluidTuner.exe`)

| Flag | Behavior |
| --- | --- |
| *(none)* | Auto-detect hardware, apply/update `user.js`, prompt to press `M` for tools or `Enter` to exit |
| `--apply` | Non-interactive hardware detect + backup + write `user.js` (called by `Build-EXE.bat`) |
| `--menu` | Open 6-option interactive toolbox |
| `--trim` | One-shot Win32 `EmptyWorkingSet` RAM trim on running `firefox.exe` processes |
| `--flush-dns` | One-shot Windows DNS resolver flush (`ipconfig.exe /flushdns`) |
| `--restore` | Restore `user.js.foxtrim.bak` or remove FoxTrim's `user.js` |
| `--status` | Print detected CPU/RAM/GPU, active Firefox profile path, and live `firefox.exe` RAM usage |
| `--profile="PATH"` | Target a specific Firefox profile directory manually |

---

## Complete Preference Reference

All **43** preferences applied by default (showing Adaptive values for **12 GB RAM / 4T CPU / SSD**):

### Memory & Multi-Tab (10 prefs)

| Preference | Value | Technical Rationale |
| --- | --- | --- |
| `dom.ipc.processCount` | `4` *(scaled)* | Matches standard content processes to CPU thread count to cut context-switching |
| `dom.ipc.processCount.webIsolated` | `4` *(scaled)* | Prevents same-site tabs & JS/WASM benchmarks from serializing on a single Fission process |
| `browser.sessionstore.restore_on_demand` | `true` | Restored tabs remain unloaded placeholders until clicked on browser launch |
| `browser.sessionstore.restore_pinned_tabs_on_demand` | `true` | Pinned tabs also lazy-load on click instead of spiking CPU at cold start |
| `browser.tabs.unloadOnLowMemory` | `true` | Allows Firefox to sleep idle background tabs automatically if Windows RAM gets tight |
| `browser.tabs.min_inactive_duration_before_unload` | `300000` *(5 min)* | Minimum inactivity window before a tab is eligible for low-memory unloading |
| `browser.sessionhistory.max_total_viewers` | `2` *(scaled)* | Caps BFCache page snapshots kept frozen in memory for instant Back navigation |
| `browser.cache.memory.enable` | `true` | Keeps active web scripts, stylesheets, and assets in fast RAM |
| `browser.cache.memory.capacity` | `524288` *(512 MB)* | High RAM web asset ceiling while leaving >7 GB headroom on 12 GB systems |
| `image.mem.surfacecache.max_size_kb` | `524288` *(512 MB)* | Keeps decoded image surfaces in RAM so scrolling back up avoids CPU re-decoding |

### CPU & Rendering (7 prefs)

| Preference | Value | Technical Rationale |
| --- | --- | --- |
| `gfx.webrender.software` | `false` | Keeps hardware GPU WebRender active so CPU cores aren't bogged down compositing |
| `gfx.canvas.accelerated.cache-size` | `256` | Caches 2D `<canvas>` tiles to reduce redraw load on charts, maps, and web apps |
| `gfx.content.skia-font-cache-size` | `20` | Expands rasterized Skia glyph cache without altering fonts or ClearType |
| `image.mem.decode_bytes_at_a_time` | `32768` *(32 KB)* | Balances larger image decode chunks with lower thread scheduling overhead |
| `nglayout.initialpaint.delay` | `0` | Starts initial layout paint immediately instead of waiting a fixed millisecond timer |
| `content.notify.interval` | `120000` | Smoothly batches HTML reflows during streaming page loads (`120 ms`) |
| `browser.pagethumbnails.capturing_disabled` | `true` | Disables silent background thumbnail snapshot rendering without touching UI |

### SSD & Disk Cache (5 prefs)

| Preference | Value | Technical Rationale |
| --- | --- | --- |
| `browser.cache.disk.enable` | `true` | Preserves compiled JS & WebAssembly bytecode cache on disk across page reloads |
| `browser.cache.disk.smart_size.enabled` | `false` | Enforces deterministic disk cache ceiling instead of unbounded automatic growth |
| `browser.cache.disk.capacity` | `524288` *(512 MB)* | Caps disk cache at 512 MB on 12 GB+ SSDs for speed without drive bloat |
| `browser.sessionstore.interval` | `60000` *(60 s)* | Cuts session crash-recovery SSD writes by **4×** (`15 s` → `60 s`) |
| `browser.sessionstore.max_tabs_undo` | `10` | Limits closed-tab history to 10 entries (down from 25) to shrink session JSON writes |

### Network & TLS/DNS (13 prefs)

| Preference | Value | Technical Rationale |
| --- | --- | --- |
| `network.http.max-connections` | `1800` | Raises total HTTP socket pool for asset-heavy modern sites |
| `network.http.max-persistent-connections-per-server` | `6` | Keeps balanced keep-alive connections per host without flooding routers |
| `network.http.pacing.requests.enabled` | `false` | Dispatches queued HTTP requests immediately without artificial pacing |
| `network.dnsCacheEntries` | `800` | Doubles local hostname cache capacity (`400` → `800`) |
| `network.dnsCacheExpiration` | `3600` | Caches resolved DNS records for 1 hour (`3600 s`) |
| `network.buffer.cache.size` | `131072` *(128 KB)* | Uses 128 KB stream read buffers to lower syscall overhead |
| `network.buffer.cache.count` | `64` | Pairs 64 buffers with 128 KB chunk size for sustained download throughput |
| `network.ssl_tokens_cache_capacity` | `10240` | Expands TLS session resumption ticket cache to save CPU crypto work on repeat HTTPS |
| `network.http.max-urgent-start-excessive-connections-per-host` | `5` | Prioritizes critical HTML/CSS/JS requests ahead of low-priority assets |
| `network.http.request.max-start-delay` | `0` | Eliminates queuing delay before firing ready HTTP requests |
| `network.http.http3.enable` | `false` | Defaults to stable HTTP/2 to prevent UDP/QUIC stalls on older home routers |
| `network.dns.disablePrefetch` | `false` | Keeps link DNS prefetching active for snappier click-to-load navigation |
| `network.http.speculative-parallel-limit` | `8` | Pre-warms TCP/TLS sockets on link hover (`8` concurrent connections) |

### Telemetry & Background Bloat (8 prefs)

| Preference | Value | Technical Rationale |
| --- | --- | --- |
| `toolkit.telemetry.enabled` | `false` | Stops core telemetry collection |
| `toolkit.telemetry.unified` | `false` | Disables periodic unified telemetry pipeline pings |
| `datareporting.healthreport.uploadEnabled` | `false` | Disables health report serialization & uploads |
| `datareporting.policy.dataSubmissionEnabled` | `false` | Stops background diagnostic data submissions |
| `app.normandy.enabled` | `false` | Stops remote Normandy experiment recipe polling |
| `app.shield.optoutstudies.enabled` | `false` | Prevents background Shield study installs |
| `browser.newtabpage.activity-stream.telemetry` | `false` | Stops New Tab activity tracking without changing New Tab layout |
| `browser.shell.checkDefaultBrowser` | `false` | Skips shell default-browser check query on cold startup |

---

## Strict Safety Guarantees ("What FoxTrim Never Touches")

- **Zero visual or UI alterations**: No `userChrome.css`, `userContent.css`, theme, font, DPI (`devPixelsPerPx`), or smooth-scroll overrides.
- **Zero extension interference**: Writes zero `extensions.*` preferences — ad blockers and add-ons stay 100% untouched.
- **Zero media codec overrides**: Writes zero `media.*` preferences.
- **Zero Windows system modifications**: No services, no startup entries, no scheduled tasks, no power-plan edits, and no registry writes.
- **Zero personal data access**: Never touches bookmarks, saved passwords, cookies, browsing history, or open tabs.

---

## Repository Contents

```text
FoxTrim/
├── Build-EXE.bat          # One-click local csc.exe compiler + automatic setup
├── FirefoxFluidTuner.cs   # Full readable C# source (~770 lines, .NET 4.0+)
├── Restore-Default.bat    # Instant rollback to user.js.foxtrim.bak
├── user.js                # Standalone tuned profile (12 GB / 4T / SSD defaults)
├── README.md              # Technical documentation & benchmarks
├── README.txt             # Plain-text kit instructions
└── assets/                # Showcase & verified before/after benchmark screenshots
```

## Credits

Made by xCC because why not?
