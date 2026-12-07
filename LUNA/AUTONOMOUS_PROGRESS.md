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
- Nối Wardrobe từ Lobby qua scene chọn Hero và sửa đường quay về Lobby. Skin gồm bốn biến thể màu, dùng level/Coin để mở khóa và lưu theo hồ sơ. Battle áp dụng màu lên SpriteRenderer, giữ Animator gốc. Đã bổ sung ca test giao dịch và tải lại skin, cần chạy lại test và kiểm tra hình ảnh trong Unity.
- Nút Wardrobe ở Lobby giờ mở thẳng panel trong scene chọn Hero, tự chọn skin đang trang bị. Không chạy được bài test skin ở lượt này vì Unity đang nhận thao tác người dùng; tiếp tục kiểm chứng ở Editor khi có thể.
- Thêm Build Windows QA trong Unity, dùng toàn bộ scene đang bật và validator. Đã khởi chạy build Windows x64 Development trên Editor 6000.3.18f1. Thư mục output là Builds/Windows-QA/20261206-211214-891, timestamp UTC.
- Unity báo Windows QA build thành công, tổng 816.546.146 byte. Đã mở LUNA.exe và xác nhận process tạo cửa sổ LUNA. Computer Use chưa được phép xem cửa sổ executable nên chưa xác nhận luồng trong bản build.

## Điểm tiếp tục

- Unity Play Mode dùng nút thẻ Duo Slash với Warrior. Bài thử thấy sprite Dash Attack, VFX, trừ 4 Mana và chuyển lượt. Unity log ghi hai hit 16 sát thương đưa Qua từ 50 còn 18 HP. Ca Wardrobe/Death và chiến dịch tiếp tục pass. Skill dùng bộ frame Dash Attack có sẵn trong gói Warrior.

- Unity Play Mode đã chạy sát thương chí tử trên Warrior ở ICE1 sau khi Retry. QA ghi nhận sprite từ chuỗi Death, đến frame Warrior_Death_11 trước khi kiểm tra panel Defeat, rồi nút Home trở về vùng băng. Đây là kiểm tra runtime qua CardEffectManager; còn cần đánh giá animation Skill riêng và lượt chơi tự nhiên.

- Thêm Warrior vào Wardrobe ở Level 3, giá 350 Coin. Bộ Warrior có license cho sử dụng trong sản phẩm cá nhân và thương mại, cấm phân phối lại asset riêng. Nối Idle/Attack/Hurt và dựng Death từ 11 frame có sẵn. QA Play Mode xác nhận ảnh preview, mua/trang bị, giữ quyền sở hữu sau reload và đúng sprite/Animator trong LV3. Đã nhìn Game View sau khi chỉnh tỷ lệ 33 frame. Skill dùng chung clip Attack. Death chưa kiểm thử trực quan.

- Run Isolated Campaign QA mở Wardrobe với hồ sơ tạm Level 6 và 400 Coin. Dùng nút Previous Skin để xem ảnh riêng của Pyromancer, mua/trang bị 300 Coin, nạp lại còn 100 Coin và xác nhận nút trang bị không mua lần hai. Back to Lobby trả về sảnh, sau đó QA tải LV3 và xác nhận animator override lẫn sprite Pyromancer. Luồng chiến dịch/thẻ tiếp tục chạy đạt. Bài thử bắt đầu trực tiếp ở Wardrobe, chưa xác minh lại click từ sảnh trong lần này.

- Kiểm thử lại Pause trên cả sáu đảo ở Game View 16:9 và 16:10. Bài thử kiểm tra khung Settings nằm trong màn hình, xác nhận đòn trúng ở LV1 chỉ rung camera khi bật, và camera tự trở về vị trí chuẩn. Pause trả focus sau Continue và dùng chế độ Expand để giữ toàn bộ khung ở tỷ lệ hẹp. Mức âm lượng cảm nhận vẫn chưa được nghe trực tiếp.

- Unity Play Mode Run Pause QA pass toàn bộ LV1–LV3 và ICE1–ICE3. Mở Settings giữ Time.timeScale = 0, Music/SFX điều chỉnh độc lập hai AudioSource, Camera Shake đổi trạng thái lưu, Continue giữ vòng/HP/tay bài, hủy Exit quay về Pause và xác nhận Exit tải bản đồ. Bài thử khôi phục PlayerPrefs. Đã sửa khóa input trong lúc đổi scene để click không bị mất. Còn cần nghe trực tiếp mức âm lượng, kiểm tra biên độ rung qua đòn đánh và các tỷ lệ màn hình.

- Ưu tiên Pause: sáu scene chiến đấu có nút Pause nối bốn scene BattlePause, BattlePauseContinue, BattlePauseSettings và BattlePauseExit. Play Mode LV3 đã mở Settings, đổi và trả lại Camera Shake, Continue giữ nguyên vòng và tay bài, Exit tải SelectMap1(n). Đã nhập lại cấu hình âm thanh riêng cho Music/SFX và Unity biên dịch thành công. Cần đối chiếu âm lượng runtime, kiểm tra lại các nút trên những đảo còn lại và nhiều tỷ lệ màn hình.

- Unity Play Mode xác nhận Stone Shield tạo hiệu ứng, hấp thụ sát thương trước HP và tắt hiệu ứng khi vỡ. Minor Heal hồi HP đã mất và tạo hào quang. Hai ca gọi trực tiếp bộ xử lý hiệu ứng, chưa đi từ thao tác bấm hai thẻ hoặc đánh giá hình ảnh các thẻ hỗ trợ còn lại.

- Đã gán lại 14 cấu hình VFX thẻ bằng asset có sẵn. 20/20 thẻ có prefab hiệu ứng. Unity Play Mode xác nhận hiệu ứng Flame Slash được tạo trong lượt đánh và QA chiến dịch vẫn pass. Cần đánh giá hình ảnh, kích thước và thời điểm của từng VFX đã đổi trong Game View.

- Unity Play Mode QA gửi sự kiện bấm lên Flame Slash ở LV3. Khi Mana bằng 0, thẻ vẫn ở tay và không chạy. Khi đủ Mana, thẻ trừ 1 Mana, gây 12 sát thương, vào chồng bài bỏ, rồi chuyển sang địch và trả lượt. Bài thử sau đó vẫn dùng sát thương mô phỏng để kết thúc hai vòng và đi qua màn kết quả. Toàn bộ bài thử pass.

- Sáu đấu trường dùng tiêu đề Victory/Defeat và số Gem riêng. Trong Unity, ảnh LV3 xác nhận tiêu đề nằm trên hàng sao và giá trị Gem xuất hiện. Sau ảnh đã canh số Gem vào giữa ô, cần nhìn lại căn chỉnh cuối cùng trên Game View. QA dùng sự kiện nút thật: Next mở bản đồ, Again khởi động trận ICE1 mới, Home trở về đúng vùng băng. Unity báo pass. Chưa chạy trọn qua thao tác thẻ.

- Unity Play Mode chạy Run Isolated Campaign QA và báo pass. Bài thử hạ Qua rồi GreenGoblem qua EnemyHealth, xác nhận vòng 1 chưa ghi clear, thắng LV3 ghi 3 sao cùng 450 Coin/675 EXP và Gem, ba đảo đất mở vùng băng, rồi thua ICE1 và quay lại đúng vùng với ICE2 vẫn khóa. Save thử nằm trong thư mục tạm riêng. Bài thử gọi trực tiếp damage/defeat nên vẫn cần chơi thủ công với bài, animation, VFX và nút kết quả.

- Hai panel bản đồ dùng chung công thức Coin/EXP/Gem với kết quả trận. Play Mode trên SelectMap1(n) xác nhận bảng Chaos Gate hiện Qua rồi Green Goblem, chữ tiếng Việt đọc được, Normal hiện 450 Coin / 675 EXP, Hard hiện 600 Coin / 900 EXP và cả hai hiện +10 Gem thắng lần đầu. HUD đã cập nhật tổng tối đa từ 9 lên 18.
- Sửa điều kiện sang vùng băng: danh sách trước đó tham chiếu cả sáu đảo, gây vòng lặp khóa ICE1–ICE3. Giờ chỉ yêu cầu LV1–LV3. Khi quay lại từ trận ở vùng băng, bản đồ chọn vùng băng nếu đã mở. Unity Validate Playable Build đã pass với kiểm tra sáu ô và ba đảo tiên quyết. Cần kiểm chứng thắng LV3, nhấn sang vùng băng và quay lại sau một trận ICE bằng hồ sơ kiểm thử.

- LV3 đã cấu hình hai vòng, Qua trước và GreenGoblem sau. Unity Play Mode xác nhận Qua xuất hiện với HUD 1/2. Validate Playable Build đã pass với quy tắc mới bắt buộc sáu đảo đúng tên scene, thứ tự và hai vòng. Còn cần kiểm tra chuyển sang GreenGoblem sau khi Qua bị hạ và kết quả thắng/thua.

- Pyromancer dùng sprite và animation riêng có sẵn. Wardrobe đã có preview tương ứng, cấp 2 và giá 300 Coin. Clip Idle/Attack/Hurt/Death được map vào controller chính bằng AnimatorOverrideController, Skill tạm dùng clip Attack. License.txt đi kèm cho phép dùng asset này trong game thương mại, không phân phối lại riêng. Còn cần Unity Play Mode xác nhận prefab/animation/preview và QA mua trên hồ sơ thử.

- Wardrobe: Unity log phát hiện tham chiếu script cũ không ổn định. Đổi sang WardrobeSceneController có file trùng tên lớp. Play Mode xác nhận Lobby → Btn_Collection → Wardrobe → Back to Lobby. Hình preview cũ có GUID không tồn tại; đã trỏ sang sprite player thật từ MainCharacter, cần xác nhận lại hình và đổi skin trong Battle trước khi đóng.
- Sáu đảo đã trỏ đến sáu scene. ICE2 và ICE3 dùng hai phông đấu trường có sẵn, khung trận ICE1 và cấu hình hai round riêng. Unity validator mở cả sáu scene và báo pass. Bản sao trước khi chuyển đổi nằm trong Builds/CampaignSceneBackup.
- Play Mode mở trực tiếp ICE2 và ICE3, xác nhận bài, HUD, tuyết, FrostMedusa/MechaFrost xuất hiện và kết thúc lượt. FrostMedusa đánh 18 HP và MechaFrost đánh 12 HP trước khi trả lượt. Sửa MechaFrost bị che dưới tay bài bằng PointSpawn và gắn trigger Attack vào transition Idle → Attack. Sau khi import lại, ảnh Game View xác nhận MechaFrost hiển thị phía trên tay bài. Cần chơi hết hai round, kiểm tra animation khi địch đánh, luồng bản đồ và thưởng, đồng thời kiểm tra LV3 chỉ có một round trong StageData.

- Theo yêu cầu mới, Wardrobe đã tách sang Assets/Scenes/Wardrobe.unity, bật trong Build Settings. Btn_Collection của Lobby gọi SceneNav để mở Wardrobe. Nút Back to Lobby đưa về sảnh. Đã bỏ nút Wardrobe sinh thêm trên HUD và panel cũ khỏi scene chọn Hero. Cần thử chuyển scene hai chiều trong Play Mode; bản Windows QA trước đó chưa chứa scene mới.

- Kiểm tra bố cục và lưu Mute/FPS trong SettingsScene; kiểm tra xuất/nhập save với hồ sơ kiểm thử.
- Smoke test bản Windows QA đã xuất, rồi chạy lại sau các sửa lỗi.
- Kiểm tra UI nhập liệu Auth trong Play Mode. Tiếp tục skin, luồng thưởng thẻ và ma trận test chiến đấu.
