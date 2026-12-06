# LUNA — Changelog

## Unreleased

- Sửa bốn đường dẫn scene chiến đấu trong Build Settings theo vị trí hiện tại, giữ nguyên GUID.
- Thêm bảng nghiệm thu toàn dự án và nhật ký tự quản lý tiến độ.
- Nối control Mute và FPS trên trang Settings; sửa đường về menu dự phòng.
- Thêm kiểm tra pre-build và menu Validate Playable Build. Generator thẻ chỉ chạy khi được gọi rõ ràng.
- Bật lại Resolution Dropdown trong SettingsScene, sau khi kiểm tra Play Mode phát hiện hàng Resolution thiếu control.
- Thêm panel tài khoản local trên menu và phân tách save tiến trình theo hồ sơ, giữ chế độ khách.
- Tách migration hồ sơ khách khỏi tài khoản đăng nhập. Thêm lớp UI và Input Actions dự phòng trên menu.
- Giới hạn panel tài khoản vào menu chính để Lobby không hỏi đăng nhập lần hai và kiểm tra đích scene trước khi khóa nút.
- Xác nhận luồng khách Menu → Lobby trong Unity và làm rõ nút dành cho khách trên panel.
- Thêm smoke test Auth và save tách hồ sơ chạy từ Unity Editor, xác nhận pass.
- Các thay đổi gameplay, Gacha, save, hồ sơ và HUD trước mốc này được tổng hợp trong IMPLEMENTATION_PROGRESS.md.
