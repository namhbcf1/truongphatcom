# Bản đồ Mã nguồn & Chức năng — truongphatcom

> Đọc trực tiếp file này trước khi sửa mã để đi thẳng vào đúng file/hàm. **Chỉ test phân hệ vừa sửa** và luôn chạy `.\build.ps1` cho mã C#/WPF hoặc `node --test diagnostics\test.mjs` cho Worker Sổ lỗi.

## 1. Sơ đồ Nhanh Module -> Lệnh Kiểm tra

| Phân hệ / Vấn đề | File chính | Lệnh test | Ghi chú |
| :--- | :--- | :--- | :--- |
| Build & kiểm tra tổng thể | `build.ps1`, `verify-all.ps1`, `tweaker.csproj` | `powershell -ExecutionPolicy Bypass -File .\build.ps1` | Build MSBuild C# 5.0 (`dist\truongphatcom.exe`, `dist\Tests.exe`), kiểm tra UTF-8 BOM, PS AST, SHA-256 `tweaks.json` |
| Sổ lỗi & Telemetry App | `src/engine/TelemetryService.cs`, `app.xaml.cs` | `powershell -ExecutionPolicy Bypass -File .\build.ps1` | Bắn `/v1/events` về `https://truongphatcom-reports.bangachieu2.workers.dev/v1/events`; kèm `detail` khi panic |
| Worker Sổ lỗi Cloudflare | `diagnostics/worker.mjs`, `diagnostics/api.mjs`, `diagnostics/panel.mjs`, `diagnostics/schema.sql`, `diagnostics/wrangler.jsonc` | `node --test diagnostics\test.mjs` + `node C:/Users/Administrator/.agents/skills/anti-ai-design/scripts/audit-anti-ai.mjs` | D1 `truongphatcom-reports`, tự prune dữ liệu > 30 ngày |
| Registry store & Watcher | `src/engine/iregistrystore.cs`, `src/common/registrywatcher.cs`, `mainwindow.xaml.cs` | `powershell -ExecutionPolicy Bypass -File .\build.ps1` | `RealRegistryStore.ValueExists` dùng `GetValue` với sentinel (tránh race `GetValueNames()` gây `IOException: No more data is available`) |
| Động cơ tinh chỉnh (Tweaks) | `data/tweaks.json`, `src/engine/tweakengine.cs`, `SpecialTweakExecutor.cs`, `statemanager.cs`, `journalmanager.cs` | `powershell -ExecutionPolicy Bypass -File .\build.ps1` | Snapshot rollback trong `C:\ProgramData\Tweaker\state.json` |
| Bảo vệ an toàn & Phần cứng | `src/engine/SafeGuardPolicy.cs`, `SystemHealthService.cs`, `systeminfoservice.cs`, `NvDrsService.cs`, `gpuhwschservice.cs`, `gamemodewnfservice.cs`, `mmcsstaskservice.cs` | `powershell -ExecutionPolicy Bypass -File .\build.ps1` | Phát hiện phần cứng, NVML/DRS, HAGS, MMCSS, WNF |
| Giao diện WPF & ViewModels | `mainwindow.xaml`, `mainwindow.xaml.cs`, `src/UI/AxisDialogWindow.xaml(.cs)`, `src/viewmodels/mainviewmodel.cs`, `tweakcardviewmodel.cs`, `categoryitemviewmodel.cs` | `powershell -ExecutionPolicy Bypass -File .\build.ps1` + `--mock --screenshot` | WPF .NET 4.6.2; Brush mới phải `.Freeze()` |
| Bộ test unit/tích hợp | `tests/program.cs`, `tests/Tests.csproj` | `dist\Tests.exe` | Yêu cầu tương thích C# 5.0 100% |
| Dọn cache trung gian | `clean.ps1` | `powershell -ExecutionPolicy Bypass -File .\clean.ps1` | Xóa `obj/`, `bin/`, `tmp/`, `scratch/`; giữ `dist\truongphatcom.exe` |

## 2. Đường dẫn Dữ liệu Runtime trên Windows

- `C:\ProgramData\Tweaker\state.json`: Trạng thái snapshot trước khi áp dụng tweak để khôi phục nguyên bản.
- `C:\ProgramData\Tweaker\journal.log`: Nhật ký kiểm toán các thao tác tinh chỉnh.
- `C:\ProgramData\Tweaker\crash.log`: Log ngoại lệ `AppDomain.UnhandledException` / `DispatcherUnhandledException` (tự gửi `panic` kèm tóm tắt `detail` về `truongphatcom-reports`).

## 3. Ràng buộc Kỹ thuật Cứng (Cấm Vi phạm)

1. **C# 5.0 thuần**: Tuyệt đối không dùng `$"..."`, `?.`, `=>` expression body, `nameof(...)`, pattern matching `is Type v`, hay auto-property initializer (`.NET MSBuild 4.0`).
2. **UTF-8 BOM bắt buộc**: Tất cả file `.ps1` khai báo trong `verify-all.ps1` (`build.ps1`, `verify-all.ps1`, `sync-upstream.ps1`, `scripts/*.ps1`) bắt buộc có UTF-8 BOM.
3. **Dung lượng EXE < 5.0 MB**: `verify-all.ps1` sẽ báo lỗi nếu `dist\truongphatcom.exe >= 5 MB` hoặc `tweaks.json` nhúng khác bản trên đĩa.
