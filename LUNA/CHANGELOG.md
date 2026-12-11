# LUNA — Changelog

## Unreleased

## 2026-12-12 — Playtest fixes

- Corrected Stun turn consumption and Earth Binding damage/attack flow; added campaign regression assertions for both.
- Added in-settings SFX preview, shop click sound and button pulse feedback, persisted English/Vietnamese UI toggle for common actions, clearer bilingual combat status tooltips and HP labels, profile name validation, card frame element tinting, and a main-menu account sign-out button, shown only while signed in.
- Unity compile, playable-build validation, Campaign QA, and six-arena Pause QA passed. New Windows x64 Development QA build: `Builds/Windows-QA/20261211-172957-814/LUNA.exe`.

## 2026-12-11 — Windows QA build

- Xuất Windows x64 Development QA build sau khi validator playable build pass. Build report thành công; `Builds/Windows-QA/20261211-021450-088/LUNA.exe` và thư mục dữ liệu Unity đã được tạo. Chưa xác nhận Release build hoặc chạy EXE.

- Tối ưu project an toàn: thêm Unity asset audit; chuyển hai MP4 trùng hash và một PNG dư không được tham chiếu ra ProjectArchive (giữ .meta và hướng dẫn phục hồi). Giữ PNG Background đang được AUTOSAVE dùng. Audit Unity sau thay đổi: 0 exact duplicate lớn, 0 Console error/warning; chưa build EXE hoặc giảm chất lượng video/texture.
- Tối ưu `CurvedTMPText`: bỏ mảng `Keyframe[]` cấp phát từ `AnimationCurve.keys` mỗi frame, đọc key bằng indexer và dùng lại signature trong cùng frame. Unity 6.3 compile thành công sau Asset Refresh. Profiler trước đó cho thấy 1.8 KB allocation tại `UpdateScene` nhưng chưa truy được chính xác tới script; cần capture mới để đo. Không build EXE.


- Theo yêu cầu mới, Player chỉ còn MainCharacter: vô hiệu hóa chọn hero trong Build Settings, bỏ hệ thống mua/trang bị skin khỏi battle, chuyển Wardrobe thành hồ sơ MainCharacter và đưa controller/clip skin cũ ra khỏi `Resources` để không tự nạp. Giữ field save skin cũ để đọc dữ liệu tài khoản đã có. Unity compile pass sau sửa helper UI; không xuất EXE.
- Isolated Campaign Play Mode QA pass route Btn_Collection → hồ sơ → Lobby, kiểm tra ảnh hồ sơ và xác nhận legacy skin không thay sprite/controller MainCharacter trong battle. QA toàn chuỗi quest, economy, card drop, gacha, Mana, support card và combat status pass; bỏ dữ liệu fixture đánh dấu ICE stages clear trước bài test khóa chương.

- (Đã thay thế theo yêu cầu chỉ dùng MainCharacter) Trước đây Frost Dragon được thêm làm skin mua/trang bị; hiện luồng skin này đã bị gỡ khỏi game. Ghi lại để lịch sử thay đổi không bị hiểu là chức năng vẫn còn.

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

- CardAnimator ngừng ghi RectTransform khi idle; bật lại cập nhật khi state/slot/target thay đổi. Chưa benchmark bằng Profiler.
- Đo Profiler trong Editor Play Mode tại LV1: frame cuối CPU 53.89 ms bị EditorLoop chi phối (51.4 ms); PlayerLoop 2.05 ms, UpdateScene 0.66 ms với 1.8 KB GC allocation. Kết quả không đại diện cho FPS của bản build. Không có hotspot gameplay rõ ràng để thay đổi an toàn; không build EXE, thoát Play Mode sau capture.
- Settings chỉ áp dụng lại quality/FPS/resolution/fullscreen khi giá trị thay đổi; đổi FPS hoặc quality không còn gọi `Screen.SetResolution` dư thừa.
- Chuyển sáu ảnh source lớn không có GUID reference/runtime load path khỏi `Assets` vào archive có giữ `.meta` và đường dẫn restore (~32.9 MiB import/index bớt trong Editor, không giảm runtime/build size). Giữ lại art có scene tham chiếu, video/scene recovery.
- Ngăn refresh StageManager trong `OnDisable` lúc scene unload; giữ refresh ở đường hoàn tất reveal.
- Bỏ cảnh báo lặp cho dash Enemy không có rig/target; thiếu rig không cản đòn đánh.
- Không tạo EXE trong lượt tối ưu này.
- Isolated Campaign QA hậu compile pass, kết thúc tại Lobby. Console runtime: 0 error / 0 warning. Unity compiler ghi một warning CS0108 có sẵn (`FantasySettingsPROController.audio` che `Component.audio`); chưa xử lý vì không thuộc phần tối ưu đang làm.
- Settings audio tab field được đổi tên, giữ lại scene reference và loại warning CS0108; fallback object scan chỉ dùng khi field trống.
- ICE intent banner chuyển sang góc xa ROUND/PHASE. Pause QA fixture khớp thứ tự chọn intent → preview → EndTurn; test ICE1/Mecha cannon và sáu arena pass.
- CardAnimator idle-update optimization chưa được benchmark. Không build EXE.

## 2026-12-11 — Runtime allocation review

- Cache SpriteRenderer địch dùng bởi ICE intent banner để `LateUpdate` không quét lại hierarchy hoặc tạo mảng.
- Cache SpriteRenderer của mỗi đảo trong `IslandDistanceEffect.Awake()` thay vì gọi `GetComponentsInChildren` trong mỗi `Update`. Unity 6.3 compile pass; chưa có benchmark runtime.
- Giảm refresh Legendary Sale countdown từ 4 Hz xuống 1 Hz; chỉ ghi TMP text khi nội dung thay đổi. Unity compile pass; cần kiểm tra countdown trực quan.
- Thu một mẫu Profiler LV1 Play Mode mới: PlayerLoop 2.32 ms; UpdateScene 0.79 ms/1.3 KB GC. EditorLoop chiếm 17.76 ms trên tổng CPU 20.58 ms; call tree chưa chỉ được method cấp phát. Không coi là benchmark player và không so chênh với capture khác điều kiện.
- BattleTurnUIController chỉ cập nhật CanvasGroup khi alpha/interactable/raycast state đổi, tránh ghi lại sáu thuộc tính UI mỗi frame. Unity compile pass; chuyển trạng thái cần kiểm tra trực quan.
- Không build EXE.

## 2026-12-11 — Profiler allocation follow-up

- Thêm Editor menu `Chaos Card > Game Completion > Optimization > Toggle GC Allocation Call Stacks` và auto-disable sau assembly reload để capture nặng không bị giữ bật thường trực.
- Capture LV1 frame 8.746 với CPU Editor 19,72 ms, EditorLoop 16,64 ms và GC ~1,3 KB ở UpdateScene. Timeline selection là `Profiler.FlushMemoryCounters`, không xác nhận nguồn allocation C#. Không tuyên bố giảm hiệu năng từ khác biệt giữa các capture.
- Unity Tundra compile ExitCode 0 và Mono reload pass. Không build executable.
- `IslandInfoPanel` no longer updates morph transforms/CanvasGroups after opening/closing finishes. Kept the existing interpolation and initialized its closed position explicitly. Unity compile/reload pass; interaction and CPU delta still need a representative play/profile pass.
- Map hover controllers stop idle transform/color writes after their transition settles while retaining active hover glow and the final fade-to-zero frame. Unity Tundra compile/reload pass; no Play Mode interaction QA or CPU benchmark yet.

## 2026-12-11 — Combat status HUD

- Replaced the small status text strip under each health bar with colored status badges, remaining duration/count, and hover tooltips for Player and Enemy effects.
- Added Break to the enemy readout and made its duration functional: remove enemy shield, increase direct card damage by 25% until the duration expires at the end of an enemy action. Damage-over-time is unchanged.
- Assigned Break for one turn to Earth Curse while preserving its 18 direct HP reduction and boss cap; updated both the official card generator and active ScriptableObject.
- Added a Resource icon catalog backed by the project's existing colored status sprite sheet; badge QA confirms the Break sprite loads into the HUD.
- Unity Assets Refresh/compile completed with Console 0 errors and 0 warnings. Playable build validator passed. Extended isolated Campaign QA verified Earth Curse removes 20 Shield, applies Break, raises the following Flame Slash hit from 12 to 15, creates the icon badge row, and expires Break at enemy-action end. Campaign QA returned to Lobby; no EXE build.

## 2026-12-11 — Card draw audio feedback

- Added randomized, low-volume book-flip SFX on successful in-battle card draws. The audio uses the existing SFX channel and avoids consecutive repeats.
- Integrated three CC0 clips from Kenney RPG Audio and retained its license. Added a partial source/license inventory; broader asset provenance still requires review.
- Unity import/compile and Campaign Play Mode route checks passed; direct listening and in-match SFX slider verification remain open. No EXE build.
- Unity import/compile pass; Campaign QA đi qua các lần rút bài thật trong LV1 và các lượt chiến dịch khác, chạy xong về Lobby/Edit Mode với 0 lỗi/0 cảnh báo trong Console. Playback route gắn vào SFX bridge; nghe trực tiếp/chỉnh slider SFX trong trận vẫn cần kiểm tra thủ công.
- Wired authored `CardData.audioClip` into card cinematics via the battle SFX source; Flame Slash and Duo Slash now use the existing CC0 slash whoosh. The official card generator retains these assignments. In-game QA plus listening/SFX slider verification pending.

## 2026-12-11 — Catalog validation strengthened

- `LunaBuildValidation` now checks the 20 official CardData assets more deeply: complete five-element distribution, authored content, usable artwork, assigned VFX, mana range, effect-specific fields, shield VFX lifetime/target, and Metal one-use rules.
- Open Unity 6.3 Editor validator passed after refresh. Console 0 warnings / 0 errors. No EXE build.
- Card catalog checks now also reject unsupported legacy combat effects and incomplete positive duration/damage/heal values. Unity validator passed; isolated Campaign QA completed and returned to Lobby with 0 warnings/0 errors. No EXE build.

## 2026-12-12 — Account sign-out correction

- Replaced the previously added Exit Game menu action with a conditional account SIGN OUT button. New QA build: `Builds/Windows-QA/20261211-172957-814/LUNA.exe`.
- Final output refreshed after the signed-in button visibility initialization: `Builds/Windows-QA/20261211-172957-814/LUNA.exe`.

## 2026-12-12 — Settings UI cleanup

- Replaced the confusing Apply action with one `SIGN OUT` control and kept a single `SAVE ALL` plus `RESET SETTINGS`.
- Restyled the three actions with a consistent fantasy frame and readable bilingual text. Replaced the audio-only heading with a general Settings header.
- Sign Out saves settings and the local profile before returning to `MENU_GAME`; it is disabled for Guest sessions. Reset still applies and persists the default values.
- Current `Assembly-CSharp.csproj` compile succeeded with 0 errors (one existing `CS0649` warning in `RoundManager`); Unity Tundra also passed for the core Settings changes. Manual Play Mode layout and account sign-out interaction still need a fresh Unity session review.
