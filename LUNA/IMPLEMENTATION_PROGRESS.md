# Tiến độ LUNA

## Đã kiểm tra

- Unity 6000.3.18f1 đã chạy công cụ tạo và xác thực danh mục. Generated có 20 thẻ, mỗi hệ 4 thẻ. LegacyGenerated giữ 90 asset cũ và GUID.
- Assembly-CSharp biên dịch thành công sau khi nối các hiệu ứng vào lượt, với 0 lỗi và 3 cảnh báo có sẵn.

## Gameplay đang tích hợp

- Deck giữ draw pile, discard và thẻ Kim đã dùng qua các lượt. Stage giới hạn cấp độ. Thẻ thường dùng trọng số 50/40/25/15 và thẻ Kim có cơ hội riêng mặc định 20% khi cả hai nhóm đều có bài.
- Đã nối hồi theo phần trăm, hồi theo lượt, giải Stun, Purification, Time Stop, Burn/Poison, bảo hộ sát thương chí tử, hồi sinh, chặn hit và khóa skill vào luồng hiện có.
- Multi-hit được tách theo nhịp 0,18 giây. Cinematic đợi hiệu ứng kết thúc. Earth Curse bỏ qua Shield và giới hạn ở 20% Max HP với địch cuối màn Boss. Earth Binding kéo địch cận chiến, chặn dash và trả về điểm cũ khi Root hết. Stone Shield dùng vòng đời VFX theo khiên. Mephiles phân biệt các đòn thường đánh xa và Freeze Breath với hit vật lý. Các trường hợp này chưa test riêng trong Play Mode.
- Fireball và Rock Throw có thời gian bay mặc định 0,35 giây và gây sát thương khi đến mục tiêu. Cinematic ưu tiên prefab projectile và dùng artwork làm hình tạm khi có. Nala hiện dùng multi-hit. Còn animation triệu hồi và đồng bộ VFX.
- Slime có 30% Poison mỗi đòn thường và gây 5 sát thương khi chết trước khi xác định thắng. Còn animation lao tới và VFX nổ.

## Việc còn lại

- Lobby Profile dùng cùng save với battle và Shop cho level, EXP, Coin, Gem, trận thắng/thua, tên, avatar và frame. Tên/avatar/frame cũ được đọc từ PlayerPrefs khi migrate. Chọn hero khôi phục lựa chọn đã lưu. Settings áp dụng độ phân giải, quality và FPS đã lưu khi khởi động. Mute và FPS có hỗ trợ code, còn cần gán hoặc tạo control trong SettingsScene. Các màn hồ sơ và thiết lập chưa được kiểm thử lại trong Play Mode.

- HUD hiện có hàng trạng thái riêng dưới cụm thanh của hai bên, hiển thị tên, màu và số lượt hoặc số lần còn lại. Hàng tự ẩn khi hết hiệu ứng. C# build qua; cần quan sát nhiều trạng thái đồng thời và kiểm tra bố cục trong Play Mode.

- Play Mode ở LV1 đã xác nhận nhãn HP mới có nền tương phản và không đè thanh Mana. Flame Slash ở lượt kiểm tra trước đó giảm HP Slime từ 50 xuống 38. Sửa lỗi mở LV1 trực tiếp để deck lấy giới hạn cấp từ Test Stage; tay bài quan sát sau sửa chỉ có cấp 1–2. Console ở lượt kiểm tra sau sửa hiện 0 lỗi và 1 cảnh báo. Chưa xác nhận riêng popup và Fireball ở lượt kiểm tra này.

- Đã thêm popup nổi trong trận cho sát thương, hồi máu, khiên chặn toàn bộ, Mephiles đỡ đòn và chí mạng của CriticalStrikeSkill. Popup tự mờ và hủy theo thời gian, hiển thị trên nhân vật ngay cả khi HUD bị ẩn trong cinematic. C# đã build, cần kiểm tra vị trí và độ đọc trong Play Mode.

- HUD trận đấu hiển thị HP hiện tại/tối đa, phần trăm và Shield cho hai bên trên khung máu cũ. Sprite máu trống chỉ dùng khi HP bằng 0. Có thể gán nhãn TMP riêng trong Inspector cho các scene cần bố cục khác. Cần kiểm tra vị trí nhãn trong Play Mode.

- Event Gacha có panel riêng trong Shop với nền modal chặn tương tác phía sau, bố cục bảng tỷ lệ và kết quả lớn hơn, số dư Gem hiển thị trực tiếp, trạng thái hover/disabled và hiệu ứng reveal. Bản giao diện mới đã compile, cần kiểm tra ảnh trong Unity ở nhiều tỷ lệ màn hình.

- Unity Play Mode đã xác nhận scene shop tải đủ bốn thẻ Kim và mở được panel Event Gacha, hiển thị tỷ lệ cùng hai nút quay. Kiểm tra màn hình phát hiện nút sự kiện che vùng Gem, đã dời xuống dưới thanh tiền. Cần xác nhận lại bố cục sau chỉnh và thử giao dịch bằng hồ sơ kiểm thử.

- Shop có Event Gacha để quay x1 hoặc x10 bằng 10/90 Gem. Tỷ lệ Kim mặc định 5%, phần còn lại phân bổ theo bốn trọng số Inspector. Thẻ vượt giới hạn sở hữu đổi thành 50 Coin. Số dư, thẻ và bộ đếm lượt quay được lưu cùng nhau. Cần kiểm tra vị trí nút trên Canvas và giao dịch thật trong Play Mode bằng hồ sơ kiểm thử.

- Màn 5 Frostworks và màn 6 Blizzard Spire dùng đấu trường ICE1. Cả sáu StageData đã được kiểm tra đường dẫn scene bật trong build và chỉ số quái từng round. ICE1 bỏ spawn tự động vì RoundManager chịu trách nhiệm sinh quái.
- IceBlizard ở round cuối màn 6 chuyển pha một lần khi còn tối đa 50% HP. Boss có 30% chí mạng x1,25, và pha hai có 40% Burn mỗi hành động. Pha hai dùng đổi màu sprite, cần thử trong Play Mode. Đây là boss băng hiện có, còn Elsa cần prefab và animation riêng.

- Inventory và deck chính thức lưu theo Card ID vào save tiến trình. Save ghi qua file tạm và dùng bản dự phòng khi file chính lỗi. Cần kiểm thử mua, equip và mở lại Unity với dữ liệu kiểm thử.
- Shop dùng Coin và Gem từ save tiến trình. Khi mua thành công, Shop ghi số dư và thẻ mới trong cùng lần lưu. C# build thành công với 0 lỗi và 3 cảnh báo có sẵn. Unity Play Mode đọc được tiến trình cũ ở SelectMap1(n), Console hiện 0 lỗi khi khởi tạo map. Chưa thử giao dịch trên hồ sơ kiểm thử riêng.
- Thắng lần đầu nhận mặc định 5 Gem, boss nhận 10. Thắng lại vẫn có Coin và EXP. Điểm và sao kết quả dùng sát thương đã nhận, với ngưỡng 450/250 trên 600. Gem dùng nhãn riêng khi đã gán, hoặc hiển thị kèm vàng. Cần xác minh một lượt thắng đầu và một lượt thắng lại trong Play Mode.

- Đã thử trong Unity đường đi SelectMap1(n) → Graveyard Card → LV2 → Rock Throw → lượt địch → lượt người chơi. Console hiện 0 lỗi, 2 cảnh báo cho lượt thử đó.
- BlackWolf, FrostMedusa, Qua, MechaFrost, IceBlizard và GreenGoblem đã được chỉnh chỉ số. Các đòn phụ mới có logic sát thương và nhịp hit, dùng animation đánh thường tạm thời. VFX riêng và Play Mode cho từng hành vi vẫn cần kiểm tra.

- Kiểm thử Play Mode và bổ sung kiểm thử tự động cho deck, trạng thái, hồi sinh và khóa lượt.
- Hoàn thiện enemy, animation nổ Slime, Elsa phase 2, map, phần thưởng, inventory/deck save, kinh tế, gacha, tài khoản, skin, settings và polish.
- Kiểm tra scene/prefab, tạo bản build Windows, và lập IMPLEMENTATION_REPORT.md sau khi đối chiếu tiêu chí nghiệm thu.
