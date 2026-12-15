# AGENTS.md — Universal AI Contributor & Autonomous Agent Guide

**First action for every agent, including subagents** — Before any project work, read the [truongphatcom error register](https://truongphatcom-reports.bangachieu2.workers.dev/) for all versions and states over 30 days, and consult [`CODEBASE-MAP.md`](CODEBASE-MAP.md) to go straight to the exact module without guessing. Never test or build inside `dpi-unblock` (`TRUONGPHATDPI` is a separate project).

This document is the single source of truth for AI coding agents (Claude Code, Cursor, Windsurf, Gemini, GitHub Copilot, ChatGPT) and human engineers working on **truongphatcom** (`truongphatcom.exe`).

---

## 1. Project Mission & North Star

AXIS is an ultra-compact (~1.2 MB), zero-overhead, native Windows 10/11 optimization suite designed for competitive esports players and system engineers.

**Guiding Principles**:
1. **Never break user systems**: Every modification must have an isolated, deterministic rollback mechanism in `state.json`. Guard risky or experimental flags with `apply_block` so bulk actions cannot freeze Windows.
2. **Hardware honesty**: UI switches and sensors must reflect live registry/WinAPI/NVML values in Windows, never an assumed or mocked state.
3. **Zero bloat**: Strictly zero external NuGet dependencies. The binary size must stay strictly below 5.0 MB (`~1.55 MB` currently).
4. **Build once, verify all**: Every change must pass 100% of all `8,852+` unit and integration tests via `.\build.ps1`.
5. **Follow the 2026 Design System**: Every UI change MUST adhere strictly to [`docs/architecture/DESIGN_SYSTEM.md`](docs/architecture/DESIGN_SYSTEM.md) (pixel-equal Bento row heights, 3-row card Grids, unified `FontDisplay` metrics, adaptive Y-axis ticks, clean centered Russian legends).

---

## 2. Hard Technical Constraints (Must Follow)

### 2.1 Language & Compiler Rules
- **Target Runtime**: .NET Framework 4.6.2 (WPF / XAML x64).
- **C# Language Level**: **C# 5.0 compatible**.
- **PROHIBITED SYNTAX** (will break MSBuild v4.0 on clean Windows environments):
  - ❌ String interpolation: `$"text {val}"` ➔ Use `string.Format("text {0}", val)`.
  - ❌ Null-conditional operator: `obj?.Prop` ➔ Use `if (obj != null) { ... }`.
  - ❌ Expression-bodied members: `public int X => 5;` ➔ Use `public int X { get { return 5; } }`.
  - ❌ Auto-property initializers: `public int X { get; set; } = 1;` ➔ Initialize in constructor.
  - ❌ `nameof(...)` operator ➔ Use string literals like `"PropertyName"`.
  - ❌ Pattern matching `is Type t` ➔ Use `as` and null checks.

### 2.2 WPF Resource Rules
- Any new `Brush` added to theme palettes must be explicitly frozen via `brush.Freeze()`.
- Unfrozen brushes cause visual tree notification churn and memory leaks during theme transitions.

---

## 3. Essential Commands

| Action | Command | Expected Output |
| :--- | :--- | :--- |
| **Full Build & Test** | `powershell -ExecutionPolicy Bypass -File .\build.ps1` | All suites PASS / 0 FAIL, 0 AST errors, `dist\truongphatcom.exe` generated |
| **Run Tests Only** | `dist\Tests.exe` | Console test runner exits 0 |
| **Verify Code & Scripts**| `powershell -ExecutionPolicy Bypass -File .\verify-all.ps1` | AST checks, BOM, schema validation, SHA-256 parity |
| **Diagnostics Worker Test** | `node --test diagnostics\test.mjs` | Cloudflare Worker API & D1 logic 100% PASS |
| **Cleanup Build Cache** | `powershell -ExecutionPolicy Bypass -File .\clean.ps1` | Removes `obj/`, `bin/`, temp dumps; keeps `dist\truongphatcom.exe` |
| **Headless Screenshot** | `dist\truongphatcom.exe --mock --screenshot test.png --tab overview` | Generates offscreen render |

---

## 4. Documentation Navigation Map (Single Source of Truth)

All project documentation is organized in [`docs/`](docs/) and visual assets in [`assets/`](assets/). **Never guess paths**; use this index:

| Domain | File Path | Scope & Purpose |
| :--- | :--- | :--- |
| **Architecture** | [`docs/architecture/ARCHITECTURE.md`](docs/architecture/ARCHITECTURE.md) | Component model, state isolation, registry store abstraction, MVVM patterns |
| **Design System** | [`docs/architecture/DESIGN_SYSTEM.md`](docs/architecture/DESIGN_SYSTEM.md) | 2026 Bento color tokens, typography rules, row grids, 60s oscilloscope telemetry spec |
| **Decisions (ADR)** | [`docs/architecture/DECISIONS.md`](docs/architecture/DECISIONS.md) | Architectural decision records (C# 5.0, Frozen Brushes, WNF, JSON state) |
| **Development** | [`docs/development/DEVELOPMENT.md`](docs/development/DEVELOPMENT.md) | Compiler setup, MSBuild paths, build & test CLI commands |
| **Contributing** | [`docs/development/CONTRIBUTING.md`](docs/development/CONTRIBUTING.md) | Code style, commit rules, pull request checklist |
| **Project State** | [`docs/project/PROJECT_STATE.md`](docs/project/PROJECT_STATE.md) | Current operational status, metrics, recent changes, active limitations |
| **Roadmap** | [`docs/project/ROADMAP.md`](docs/project/ROADMAP.md) | Feature roadmap, planned milestones (v2.1, v2.2) |
| **Changelog** | [`docs/project/CHANGELOG.md`](docs/project/CHANGELOG.md) | Version history in Keep a Changelog format |
| **Known Issues** | [`docs/project/KNOWN_ISSUES.md`](docs/project/KNOWN_ISSUES.md) | Documented edge cases, OS build requirements, and workarounds |
| **Security** | [`docs/security/SECURITY.md`](docs/security/SECURITY.md) | Security model, registry safety boundaries, vulnerability disclosure |
| **Support** | [`docs/guides/SUPPORT.md`](docs/guides/SUPPORT.md) | Diagnostics export instructions and support workflow |
| **AI Guide (RU)** | [`docs/guides/AI_INSTRUCTIONS.md`](docs/guides/AI_INSTRUCTIONS.md) | Deep technical context and reference guide in Russian |
| **Animations** | [`assets/animations/demo.gif`](assets/animations/demo.gif) | Full UI walkthrough animation (original quality) |
| **Screenshots** | [`assets/screenshots/`](assets/screenshots/) | Tab screenshots: overview, tweaks, settings, about |
| **Branding** | [`assets/branding/`](assets/branding/) | App icons (`app.ico`) and vector logos (`logo.svg`) |
| **Diagrams** | [`assets/diagrams/`](assets/diagrams/) | Visual architecture diagrams (`architecture.svg`) |

---

## 5. Key Codebase Directories

```
win-tweaker/
├── MainWindow.xaml / .cs           # Primary WPF shell, sidebar navigation, Bento views
├── App.xaml / .cs                  # Entry point, frozen ThemePalette, CLI argument parsing
├── tweaker.csproj                  # MSBuild configuration for Axis.exe
├── build.ps1                       # Continuous compilation and verification harness
├── verify-all.ps1                  # 4-stage strict verification pipeline
├── data/
│   ├── tweaks.json                 # Core database of 856 Windows optimizations
│   └── tweaks.schema.json          # JSON Schema validating every tweak definition
├── src/
│   ├── engine/
│   │   ├── tweakengine.cs          # Core engine executing WinAPI/registry mutations
│   │   ├── statemanager.cs         # Isolated snapshot management (state.json)
│   │   ├── journalmanager.cs       # Structured audit trail (journal.jsonl)
│   │   ├── systeminfoservice.cs    # WMI & hardware telemetry provider
│   │   ├── gamemodewnfservice.cs   # Windows Notification Facility (WNF) Game Mode tracker
│   │   ├── gpuhwschservice.cs      # WDDM 3.0 Hardware Flip Queue & HAGS detector
│   │   └── mmcsstaskservice.cs     # MMCSS multimedia scheduling priority service
│   ├── models/                     # TweakItem, TweakStatus, RegistryActionItem
│   └── viewmodels/
│       ├── mainviewmodel.cs        # Primary application state, search, categories, restore points
│       └── tweakcardviewmodel.cs   # Tweak card state, live system value querying, inspector
└── tests/
    └── program.cs                  # Standalone test runner (13 suites, 7,760 assertions)
```

---

## 6. Agent Verification Checklist Before Completing Work

1. Did you run `powershell -ExecutionPolicy Bypass -File .\build.ps1` (and `node --test diagnostics\test.mjs` if touching `diagnostics/`)?
2. Did `dist\Tests.exe` exit 0 with zero FAILs?
3. Did `dist\truongphatcom.exe` compile with a file size under 5.0 MB?
4. Are all modified `.ps1` scripts valid under PowerShell AST and saved with UTF-8 BOM?
5. Did you run `powershell -ExecutionPolicy Bypass -File .\clean.ps1` and verify `git status` before finishing?
