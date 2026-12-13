# truongphatcom (`v3.4.2`)

**truongphatcom** là công cụ tối ưu hóa Windows 10/11 chuyên game, giảm độ trễ hệ thống (DPC Latency, GPU/MMCSS, mạng, Registry) được Việt hóa **100%** với cơ chế bảo vệ an toàn tuyệt đối cho Anti-Cheat và các dịch vụ thiết yếu của Windows.

## Tính năng chính
- **Chế độ Gaming An Toàn (`SafeGuardPolicy`)**: Tự động khóa 179 tinh chỉnh rủi ro cao để bảo vệ tuyệt đối:
  - Anti-Cheat & bảo mật nhân Windows (**Valorant / Vanguard**, **CS2 / Faceit AC**, **League of Legends**: giữ nguyên VBS, HVCI, Secure Boot, TPM, Firewall, UAC, Spectre/Meltdown mitigations)
  - **Windows Defender & SmartScreen**
  - **Windows Update**
  - **Bluetooth & Radio**
  - **Microsoft Store & Xbox / GameDVR**
  - **Máy in (`Print Spooler`)**
  - **Điểm khôi phục (`System Restore` / `VSS`)**
- **Kiểm tra sức khỏe Anti-Cheat & Windows theo thời gian thực (`SystemHealthService`)**:
  - Theo dõi trực tiếp trạng thái `Secure Boot`, `Windows Defender`, `Windows Update`, `Bluetooth`, `Print Spooler` và `System Restore`.
  - Hỗ trợ nút **`Bật lại` / `Tắt` 1 chạm** ngay trên giao diện — có thể gỡ chặn Policy/WSUS giả (`UseWUServer`, `DisableWindowsUpdateAccess`, `NoAutoUpdate`) và khôi phục dịch vụ kể cả khi máy từng bị phần mềm tối ưu khác tắt trước đó.
- **Xem trước Dry-Run & Tự nhận diện phần cứng**:
  - Trước khi áp dụng gói **Gaming An Toàn**, hiển thị danh sách chính xác những mục sẽ thay đổi theo cấu hình thực tế (PC bàn / Laptop, Windows Build, GPU NVIDIA / AMD).
  - Tự động bảo vệ các thiết lập tiết kiệm điện/nhiệt độ trên Laptop, giữ IPv6/mDNS cho mạng LAN/máy in, và tránh bật BBR2 không tương thích trên Windows 10.
- **Sao lưu & Hoàn tác chính xác**:
  - Lưu giá trị gốc vào `C:\ProgramData\Tweaker\state.json` và `backups\` trước khi thay đổi, tự động tạo Điểm khôi phục Windows và hỗ trợ hoàn tác 1 chạm.
- **Báo cáo sự cố ẩn danh (`TelemetryService`)**:
  - Gửi thông tin khởi động/lỗi nghiêm trọng (không thu thập dữ liệu cá nhân hay serial) về hệ thống giám sát Cloudflare Worker chung của **TRUONGPHAT**.
  - Kiểm tra bản cập nhật mới trực tiếp từ GitHub Releases (`namhbcf1/truongphatcom`).

## Hướng dẫn sử dụng nhanh
1. Tải `truongphatcom.exe` tại trang [Releases](https://github.com/namhbcf1/truongphatcom/releases/latest) và chạy trực tiếp (không cần cài đặt).
2. Vào **Tổng quan** kiểm tra trạng thái Anti-Cheat & các dịch vụ Windows; nếu `Windows Update` hay `Bluetooth` đang bị tắt bởi tool khác, bấm **`Bật lại`** trực tiếp trên thẻ đó.
3. Bấm **`Gaming An Toàn`** ở màn hình **Tinh chỉnh**, xem lại danh sách Dry-Run rồi bấm **`Áp dụng ngay`**.

## Biên dịch & Kiểm thử từ mã nguồn
Yêu cầu `.NET Framework 4.x` (`MSBuild.exe` có sẵn trên Windows 10/11) và PowerShell 5.1+:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\build.ps1
```

Lệnh trên sẽ biên dịch `dist\truongphatcom.exe`, `dist\Tests.exe`, kiểm tra AST/BOM của toàn bộ script, đối chiếu SHA-256 `data\tweaks.json` nhúng và chạy đầy đủ bộ kiểm thử tự động (`8416` test cases).
