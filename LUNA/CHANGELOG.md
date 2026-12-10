# LUNA — Changelog

## Unreleased

- Thêm Frost Dragon vào Wardrobe bằng bộ sprite có license cho game thương mại: preview idle riêng, mở khóa từ Level 5 với giá 750 Coin, cùng animation Idle/Attack/Skill/Hurt/Death qua AnimatorOverrideController. Isolated Campaign QA xác nhận mua/equip và lưu hồ sơ, vào LV3 với sprite Dragon và dùng Duo Slash với animation Skill riêng.

- Sửa thanh Music/SFX ở SettingsScene: gỡ viên ngọc bị kéo dãn thành vạch dọc, đồng bộ kiểu thanh với Master và giữ tương tác slider hoạt động. Play Mode xác nhận phần trăm cập nhật khi kéo.

- Chuẩn hóa audio qua Music/SFX channel bridge cho giao diện, âm thanh trận và Pause. Master và slider từng kênh áp dụng đúng nguồn; Music ON/OFF được lưu; Reset trả Music về ON và đồng bộ trạng thái UI. Sửa Pause slider bỏ qua cài đặt chung. Pause Play Mode QA pass đủ sáu đảo, bao gồm kiểm tra Music không đổi SFX và ngược lại.

- Mở rộng Campaign QA cho Immunity và Summon Mephiles: chặn debuff theo thời lượng, chặn đúng một đòn vật lý, vẫn nhận sát thương phép và hiển thị `GUARDED`. Campaign Play Mode QA đã xác nhận các hành vi này.

- Unity Isolated Campaign QA đã chạy trọn lại sau khi sửa fixture Retry, auto-reshuffle và animation rig; status, chiến dịch ICE3/Elsa, thưởng, Gacha, tiền tệ, Quest, shop và economy đều có pass markers.

- Popup chặn thẻ Stun/Freeze rộng hơn, tự co cỡ chữ, không xuống dòng và tồn tại lâu hơn để người chơi kịp đọc.

- Khi Stun hoặc Freeze khóa hành động, click lá bài giờ hiện lời giải thích nổi trên nhân vật; thao tác bị chặn không tiêu Mana hoặc bỏ lá khỏi tay. Campaign Play Mode QA đã xác minh click checks cho hai trạng thái.

- Phản hồi sống còn rõ ràng trong trận: Immortality hiện nhãn và burst xanh khi chặn lethal hit tại 1 HP; Summon Lisa hiện lượng HP hồi sinh bằng nhãn vàng, giữ mức hồi tối thiểu 1 HP và chỉ kích hoạt một lần. Bài Campaign QA kiểm tra hai tình huống và Regeneration hồi đúng theo lượt.

- Bổ sung kiểm tra status trong battle scene: Freeze tiêu thụ một lượt skip, Stun Cleanse gỡ Stun, Purification gỡ Poison/Burn, DoT tick đúng sát thương qua Shield và tự hết hạn, Time Stop tiêu thụ một action địch.

- Sắp lại đội hình theo mô tả chiến dịch: FrostMedusa mở màn ICE1 và ICE2; round hai lần lượt là IceWolf và MechaFrost. IceWolf có Glacier Pounce với cảnh báo damage/freeze; MechaFrost có Frost Cannon 18 damage, xác suất 35% và 15% cơ hội đóng băng. Cue của chiêu thay thế hiện tên và chỉ số thay vì “ENEMY ACTION”.

- Tăng độ rõ của đòn băng: projectile riêng từng hit, burst impact, tinh thể văng và impact lớn hơn cho chiêu đóng băng. Pause QA đã chạy qua sáu đấu trường và xác nhận cảnh báo, VFX bay và sát thương; kiểm tra ICE1/ICE2 đúng enemy theo thứ tự.

- LV3 có cổng thành hoàng hôn, ICE2 có xưởng rèn trong hang băng. Mỗi đảo có hướng chuyển động riêng và bão ICE3 mạnh lên khi Elsa thức tỉnh.

- LV2 dùng nền nghĩa địa lúc chạng vạng. Sáu đảo có hạt môi trường theo tông riêng. Player phát sáng theo hệ khi dùng thẻ, địch có dấu hiệu chuẩn bị đòn và cả hai có tia lửa khi trúng đòn.

- Mỗi đảo lưu riêng số sao Easy, Normal và Hard. Hard mở sau 3 sao Normal ở cùng đảo. Thắng trận có 1%/2%/5% cơ hội rơi thẻ và hiện bảng thông báo có hình khi thẻ đã được lưu.

- Bảng thắng trận hiển thị riêng Coin, EXP và Gem, kể cả 0 Gem khi thắng lại. Độ khó được nhớ theo hồ sơ. Easy giảm còn 80% HP và 75% sát thương, Hard tăng lên 125% HP và 120% sát thương, với thưởng Coin/EXP 180% mức Easy.

- Shop có Legendary Sale mở 18:00–22:00 giờ Việt Nam hằng ngày. Banner đếm ngược và lọc tám thẻ huyền thoại. Shop kiểm tra giờ lúc mua.

- Cân bằng Coin và Gem. Ví mới có 250 Coin và 0 Gem, thắng lại nhận 35% Coin với EXP giữ nguyên, Gem chỉ thưởng lần thắng đầu. Đổi 1 Gem được 8 Coin, thẻ trùng ở giới hạn được bù 15 Coin. Thẻ cấp 2 chỉ dùng Coin và giảm phần giá Gem từ cấp 3 trở lên.

- Hai nút cộng trong Shop mở Treasury. Coin đổi từ Gem theo báo giá và xác nhận. Tab mua Gem có gói thử nghiệm ghi rõ không thu tiền, chỉ bật trên Editor hoặc Development Build cho hồ sơ đã đăng nhập.

- Btn_Quests ở sảnh mở Quest Journal. Sáu nhiệm vụ chính theo chiến dịch và bảy nhiệm vụ phụ đọc tiến độ từ hồ sơ, hiển thị điều kiện và ghi phần thưởng Coin/Gem cùng trạng thái đã nhận.

- Gacha có scene Metal Summon riêng. Nút Summon Cards mở từ Shop và Back to Shop quay lại. Bố cục mới tách bộ thẻ, thông tin và nút quay, với viền theo hệ và hai dòng riêng cho thao tác và giá Gem.

- Làm lại bảng Gacha với khung và nút fantasy của Shop, hiệu ứng lật thẻ, lưới x10 và khung xem hình, hệ, độ hiếm, cấp, Mana cùng mô tả. Thẻ trùng hiện số Coin được bù.

- Thanh Mana giữ khung xanh hiện có, hiển thị số điểm trên 10 và rút phần màu xanh theo chi phí thẻ. Đã nối lại TurnManager bị thiếu ở LV1.

- Stone Shield hiển thị lượng khiên nhận được. Minor Heal báo HP FULL khi HP đã tối đa.

- Dọn tám component trỏ tới script cũ đã xóa trong sáu scene chiến đấu. Chạy lại Pause QA trên cả sáu đảo.

- Gacha hiển thị tỷ lệ rơi cùng kết quả và giữ lần mở thẻ gần nhất khi mở lại bảng trong Shop. Thông báo thiếu Gem hiển thị chi phí và số dư.

- Easy và Hard thay đổi HP và sát thương đòn đánh của địch. Bảng chọn màn hiển thị hệ số cùng phần thưởng.

- Fireball có đạn lửa động từ bộ Elemental Magic VFX Lite sẵn trong dự án.

- Hồ sơ mới nhận bốn thẻ khởi đầu trong Inventory và Deck khi vào LV1.

- Đồng bộ mô tả Blizzard Spire với hai dạng Elsa và hiển thị chỉ số Phase trên HUD trận cuối.

- Khôi phục vùng bản đồ sau khi trở về từ trận và kiểm thử hai dạng Elsa, thưởng thắng trận, cùng nút Next ở ICE3.

- Warrior có clip Skill từ 10 khung Dash Attack. Duo Slash kích hoạt Skill và giữ nguyên hai lần sát thương.

- Thêm ca Play Mode kiểm tra Warrior chạy đến khung Death cuối và hiện Defeat khi nhận sát thương chí tử.

- Thêm Warrior với ảnh xem trước và sprite/animation riêng cho Wardrobe và Battle.

- Mở rộng Play Mode QA để kiểm tra ảnh xem trước, mua, lưu trang bị và sprite chiến đấu của Pyromancer bằng hồ sơ thử.

- Căn khung Pause theo tỷ lệ màn hình và trả focus về nút trước đó sau Continue. Thêm kiểm thử Camera Shake qua sát thương thật.

- Chỉ bật control Pause khi scene đích sẵn sàng, thêm kiểm tra bốn scene trong trình xác thực và Play Mode QA cho cả sáu đảo.

- Nối Pause ở sáu đấu trường với bốn scene tải chồng. Continue giữ trận, Settings lưu Music/SFX/Camera Shake và Exit xác nhận trước khi về bản đồ.

- Căn hiệu ứng Stone Shield theo sprite người chơi và chuyển hiệu ứng Water Immunity, Wood Immortality và Summon Mephiles về đúng phía người chơi.

- Gán lại hiệu ứng cho 14 thẻ bằng prefab có sẵn, hoàn tất tham chiếu VFX cho 20 thẻ và chỉnh thứ tự vẽ hiệu ứng trước sprite mục tiêu cùng lớp.

- Sửa đường bấm thẻ để kiểm tra và trừ Mana đúng chi phí, đồng thời hoàn Mana nếu cinematic không khởi động.

- Hiển thị tiêu đề thắng/thua và số Gem riêng ở màn kết quả của sáu đấu trường. Kiểm thử các nút Next, Again và Home bằng Unity Play Mode.

- Thêm bài kiểm thử Play Mode cách ly save cho hai vòng LV3, lưu thắng trận, mở vùng băng và kiểm tra ICE2 vẫn khóa sau khi thua ICE1.

- Sửa điều kiện mở vùng băng để chỉ yêu cầu thắng LV1–LV3, giữ vùng băng khi quay lại từ trận tại đó và sửa tổng sao chiến dịch thành 18.

- Điền đội hình từng vòng trên bản đồ, hiển thị Gem thắng lần đầu và đồng bộ công thức thưởng với kết quả trận.
- Thêm kiểm tra tham chiếu sáu ô đảo trong SelectMap1(n).

- Bổ sung Qua làm vòng mở màn LV3 trước GreenGoblem. Validator yêu cầu đúng sáu đảo theo thứ tự chiến dịch và hai vòng mỗi đảo.

- Bật ICE2 và ICE3, nối Stage 05 và 06 đến hai đấu trường riêng có khung chiến đấu và cấu hình hai round.
- Căn điểm xuất hiện MechaFrost để địch hiển thị trên tay bài và sửa trigger cho animation đánh thường.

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
- Thêm Wardrobe, xem trước và mua/trang bị skin màu; Battle đọc skin từ save.
- Wardrobe mở thẳng từ Lobby và chọn sẵn skin đã trang bị.
- Thêm lệnh xuất Windows QA build vào thư mục riêng, loại output khỏi Git.
- Unity đã xuất thành công Windows x64 Development build và executable đã tạo cửa sổ.
- Tách chọn skin sang scene Wardrobe và gắn nút Btn_Collection có sẵn trong Lobby.
- Sửa tham chiếu script và sprite preview của Wardrobe. Xác minh chuyển scene hai chiều trong Play Mode.
- Thêm Pyromancer với sprite và bộ animation riêng vào Wardrobe, giữ hệ thống chiến đấu và save hiện có.
- Các thay đổi gameplay, Gacha, save, hồ sơ và HUD trước mốc này được tổng hợp trong IMPLEMENTATION_PROGRESS.md.
- Làm rõ telegraph ICE1–ICE3 bằng cue hành động có nền/viền tương phản và thông tin damage, hit, freeze; tạo root riêng để VFX không bị biến đổi theo Manager. Bổ sung trail cho từng hit ICE multi-hit. Sửa các race/timeout trong fixture Campaign QA (khởi tạo intent, stage LV3 bị giữ từ scene trước, và cue được xóa sau defeat). Unity Game View đã xem ICE1; isolated Campaign QA hoàn tất các nhóm chiến dịch, player progression, shop/gacha/wallet, nhiệm vụ và drop; compile runtime/editor thành công.

- ICE battle telegraph: thay nhãn hành động nổi dễ tràn khỏi màn hình bằng banner ý định có khung, camera-clamped; giữ hiệu ứng tích năng lượng cho lượt đánh.

- ICE telegraph banners stay in the upper arena band so large bosses remain visible; verified in ICE1–ICE3 Play Mode.
