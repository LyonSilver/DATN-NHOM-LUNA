# LUNA — Autonomous progress

## Phiên hiện tại

- Đối chiếu master prompt và IMPLEMENTATION_PROGRESS.md với Git, scene và Build Settings.
- Phát hiện LV1, LV2, LV3 và ICE1 đã rời thư mục LevelPlay. Xác minh từng GUID .meta trùng dữ liệu build trước khi cập nhật đường dẫn. Giữ các file scene tại vị trí hiện tại.
- Bảng nghiệm thu theo nhóm nằm trong MASTER_TASK_LIST.md. Các test Unity cũ chỉ chứng minh đúng đường chạy đã quan sát, chưa đủ để đóng nhóm.
- Kiểm tra đủ 11 scene bật trong Build Settings có file và GUID khớp.
- Settings sinh FPS và Mute từ control có sẵn nếu scene chưa gán, giữ sprite và font hiện có. Đã sửa scene dự phòng về MENU_GAME. Cần kiểm thử vị trí, chọn giá trị, lưu và tải lại bằng Unity.
- Thêm Unity Build validator cho scene, StageData, round, prefab chiến đấu và danh mục thẻ. Generator 20 thẻ chuyển sang chạy theo menu hoặc lệnh batch để giữ các chỉnh sửa sau khi khởi động lại Editor. Assembly-CSharp-Editor compile qua, còn cần chạy validator thực tế trong Unity.
- Unity hiển thị thông báo validator đã pass. Play Mode Settings hiển thị Mute ở Audio và dropdown FPS ở Graphics; danh sách FPS mở được. Phát hiện dropdown Resolution bị inactive trong scene và đã bật lại. Chưa thay đổi giá trị hoặc ghi đè thiết lập người dùng trong lượt kiểm tra.
- Menu có panel hồ sơ local với đăng ký, đăng nhập, đăng xuất và chơi khách. Mật khẩu dùng PBKDF2-SHA256 210.000 vòng với salt riêng. Save tiến trình dùng ID tài khoản; kho và deck nạp lại khi đổi hồ sơ. Save khách giữ đường dẫn cũ. C# build qua, chưa test đăng ký hoặc đăng nhập trong Play Mode. Các PlayerPrefs cũ như Settings vẫn dùng chung máy.
- Đã tách lựa chọn hero/avatar/frame cũ khỏi tài khoản mới. Unity Play Mode hiển thị nút Account nhưng click thử chưa mở được panel. Thêm Canvas input riêng, fallback Input Actions mặc định cho asset bị thiếu và mở panel lúc vào menu khi chưa có phiên. Cần xác nhận lại click, nhập và luồng khách trước khi nghiệm thu.
- Play Mode xác nhận panel hiện đúng ở MENU_GAME và Continue chạy animation rồi tải Lobby. Phát hiện Lobby cũng dùng MainMenuTransition nên panel tự hiện lại; đã giới hạn khởi tạo UI tài khoản trong MENU_GAME. Bản sửa cần tái kiểm tra để xác nhận Lobby mở thẳng. Chưa đăng ký hay đăng nhập bằng tài khoản thật.
- Kiểm tra lại trong Unity: panel xuất hiện ở menu, nút tiếp tục tải Lobby và Lobby không mở lại panel. Đã sửa nhãn thành Play as Guest khi chưa đăng nhập và tắt nút Sign Out ở trạng thái khách. Chưa kiểm thử giao dịch tài khoản hoặc save giữa hai hồ sơ.
- Unity Edit Mode đã chạy Test Local Account Saves và ghi pass trong Editor.log. Hai hồ sơ giả kiểm tra tên trùng, mật khẩu sai, đăng xuất trở lại khách, nạp lại Coin/Gem/deck/stage, cách ly hồ sơ thứ hai và định dạng hash/salt. Bài test tự dọn dữ liệu tạm, giữ save thật bên ngoài thư mục test.

## Điểm tiếp tục

- Kiểm tra bố cục và lưu Mute/FPS trong SettingsScene; kiểm tra xuất/nhập save với hồ sơ kiểm thử.
- Kiểm thử đường dẫn scene mới trong Unity và chạy Windows build sau khi các dependency đã sẵn sàng.
- Kiểm tra UI nhập liệu Auth trong Play Mode. Tiếp tục skin, luồng thưởng thẻ và ma trận test chiến đấu.
