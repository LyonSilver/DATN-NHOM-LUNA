# LUNA — Changelog

## Unreleased

- Added a Windows x64 Release build command alongside the existing Development QA build. Unity 6.3 produced a successful non-development build at `Builds/Windows-Release/20261222-092556-656/LUNA.exe`; executable smoke testing remains open.
- Shortened Earth Curse's English and Vietnamese card copy to the player-facing effects so the full description fits its parchment panel. LV1 Game View at Full HD confirmed the full text is visible after an explicit Unity asset refresh; damage, Shield break, and one-turn +25% card-damage vulnerability remain unchanged.
- Added an editable fantasy Inventory sort button for rarity, Mana cost, localized name and owned copies. It preserves the element filter and was checked against the 12 owned cards in Unity Shop Play Mode at Full HD. Card detail stats and equipped count now use the selected English/Vietnamese locale.
- Campaign Play Mode QA now refreshes its timeout after each successful step and cleanly detaches after abort; a full isolated campaign/economy replay passed, including defensive skills, statuses, ICE3, shop, gacha, quests, wallet and reward drops.
- Settings audio labels now identify `Master`, `Music` and `SFX`, and the live-preview hint is shorter and translated in English/Vietnamese. The existing single Save All, Sign Out and Reset actions remain.
- Battle score evaluates average damage per encounter, so multi-round stages use the same star-rating standard as single-round stages; automated boundary checks cover one and two rounds.
- Reduced the LV3-only GreenGoblem from 100 to 72 HP after a live starter-deck playthrough exposed a stall. Kept its two-hit Critical Strike; the actual four-card starter deck now clears LV3 Normal with three stars.

- Gacha now plays summon and per-card reveal cues through the shared SFX channel and translates its title, odds, card details, errors and result totals in English/Vietnamese. The playable-build validator checks both scene audio references; Campaign QA asserts a funded pull starts Gacha audio.
- Corrected Lobby radial button anchors and serialized positions to match the runtime ring; reloaded and visually checked at 1280×720, 16:9 and 16:10.
- Fixed Settings Close, which retained a stale SceneTransition listener to the missing TutorialScene and also ran the controller Back handler. Removed the serialized listener/component and added validator checks for stale Close routes and the removed duplicate Fullscreen shortcut. Unity playable-build validation passes.

- Simplified Settings navigation by removing the duplicate Fullscreen rail shortcut; Fullscreen remains in Display. Reviewed the three-action Save All / Sign Out / Reset row and title in Unity Play Mode.
- Verified the Settings Sign Out click with an authenticated local QA account: it closes the account session and returns to `MENU_GAME` with the account chooser visible. The temporary account registry record remains in LocalLow because the host rejected cleanup; the save file that existed before this UI test was preserved.
- Guarded UI click audio against calling `PlayOneShot` on a disabled AudioSource; runtime C# build passes. After a fresh Unity Play Mode domain, repeated the profile close interaction and confirmed 0 warnings/0 errors. An intermediate missing-script warning during Refresh did not recur in the fresh session.
- `Validate Playable Build` now checks every enabled build scene for missing MonoBehaviour components and reports the exact GameObject hierarchy. Editor build and Unity 6.3 validator pass; standalone prefab assets are not included in this scan yet.

- Integrated licensed looping Emerald Shield and animated Lotus Bloom effects for Stone Shield and Minor Heal; card generator and build validation now keep these bindings consistent.
- Added isolated save schema QA cases for legacy migration, `.bak` recovery, and future-version write protection.
- Playable-build validation now checks SettingsScene's action count, navigation references, page defaults, and absence of duplicate mute/apply controls.
- Migrates previously saved Mute All state into Master volume so existing muted players stay muted after the redundant toggle is removed.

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

## 2026-12-18 — Save and build configuration integrity

- Added versioned migration for unversioned player saves, preserved existing progress, normalized legacy stage stars, and refuse writes when a save schema is newer than this game version.
- Removed seven stale disabled Build Settings scene references; all 22 remaining scene paths exist (21 enabled).
- Strengthened playable-build validation to report missing enabled or disabled scene paths and added a safe cleanup menu command.
- .NET runtime compile passed with 0 errors and 23 warnings; Unity Editor validation and migration Play Mode QA remain pending while VFX assets import.

## 2026-12-18 — Settings clarity pass

- Simplified the audio page by removing the redundant “Mute All” checkbox; Master controls all sound, while the music control only toggles music.
- Added visible Audio/Display labels with selected-tab contrast, bilingual status labels, and a brief “Saved” confirmation after Save All.
- Kept the single Save All, Sign Out, and Reset Settings actions; Reset still applies and persists defaults.
- Runtime and Editor C# compilation passed; Unity visual review is pending asset import completion.
- Unity Play Mode review completed after asset refresh at 16:9: Audio/Display page switching and English/Vietnamese labels display; Save All responds. Shortened Reset and immediate-apply helper to avoid wrapping; Vietnamese Master label shortened to avoid slider overlap. Runtime build passes with 23 existing VFX importer/QA field warnings and 0 errors; Editor build passes with 0 warnings/0 errors. Reset was not activated to preserve player preferences; Sign Out could not be exercised because the current profile is Guest. No EXE build.
- `Validate Playable Build` rerun in Unity after the Settings changes; scene paths, stages, and official card catalog passed. Console reported 0 errors/0 warnings.
- Rock Throw giờ kết thúc bằng hiệu ứng va chạm tạo hố đá thay cho tia sét; generator và playable-build validation giữ đúng hiệu ứng theo chủ đề Earth.
- Fireball nay kết hợp projectile riêng với hiệu ứng nổ lửa đúng chủ đề thay cho slash lửa bị phóng quá cỡ.
- SettingsScene đồng bộ tiêu đề Cài đặt theo ngôn ngữ đang chọn; giữ ba hành động lưu toàn bộ, đăng xuất và đặt lại cài đặt.

## 2026-12-18 — Visual QA hiệu ứng hỗ trợ

- Đã xem trực tiếp Stone Shield (+35 khiên, vòng Emerald và hạt phép) và Minor Heal (+10 HP, luồng sáng xanh) trong trận Unity.
- Isolated Campaign QA tiếp tục qua ICE1–ICE3, Gacha, Quest, Wallet, Shop, card drop, replay reward và tự quay về Lobby/Edit Mode; Console runtime 0 error/0 warning.
- Gỡ các điểm dừng xem VFX khỏi Editor QA sau lượt review; `Assembly-CSharp-Editor.csproj` compile 0 warning/0 error, `git diff --check` không có lỗi nội dung. Không build EXE.

## 2026-12-18 — Save schema and profile QA

- `Validate Playable Build` passed in Unity for build scene paths, six campaign stages and official 20-card catalog.
- Isolated local account smoke test passed independent Guest/Alpha/Beta progression and wallets, auth edge cases, one-time quest reward, exchange and test Gem receipt, schema migration, backup recovery and protection against future-schema overwrite.
- Fixture runs under the temporary cache and restores current profile identity in `finally`. Four expected yellow warnings are generated by corrupted-save and future-schema fixtures. No personal account was signed in or modified.

## 2026-12-18 — Combat status locale regression

- Status badges now rebuild after language changes so their short labels and tooltips follow the selected English/Vietnamese locale immediately.
- Shield text in the shared HP readout now uses the localization dictionary for both player and enemy health bars.
- Unity Campaign QA passed after the change and returned to Lobby/Edit Mode; runtime/editor compile passed (0 errors; runtime has 23 existing importer/QA-field warnings, editor 0 warnings). No EXE build.

- Re-ran the Unity playable-build validator after campaign regression; scene paths, campaign stages and the official card catalog passed. No EXE build.

## 2026-12-18 — Weak status effect

- Implemented the ROM's missing Weak effect: enemy attacks deal 25% less damage for the configured number of enemy actions; status resets on enemy replacement/death.
- Added localized enemy HUD badge, icon and tooltip. Campaign QA verifies damage reduction, exact duration, expiry, and badge; playable-build validation passed.
- Fixed a duplicate case-insensitive WEAK dictionary entry found by Unity QA. Final Editor Console had 0 warnings/0 errors. No EXE build.


## 2026-12-18 — Official card gameplay regression

- Expanded isolated Campaign QA through the official CardData effects for Rock Throw, Burning Magic, Greater Heal, Regeneration, Immortality, Lisa, Kuriana, and all three Nala hits.
- Unity Editor log confirms the card-effect suite and the playable-build validator passed for scene paths, stages, and the official catalog. No EXE build.


## 2026-12-18 — Duo Slash exact click-path QA

- Strengthened the actual LV1 card click regression to require both Duo Slash hits, exact 32 damage, one Mana payment, discard, and authored VFX.
- Full Isolated Campaign QA returned to the Lobby with no Unity warnings/errors; Editor C# build passed with 0 warnings/errors. No EXE build.


## 2026-12-18 — Earth Binding Root regression

- Added read-only Root duration state and Campaign QA assertions for applying the authored Root to a melee enemy and expiring it after the configured enemy action.
- Unity full Campaign QA passed after asset refresh; Console ended at Lobby with 0 warnings/errors. Runtime/editor C# builds had 0 errors; Runtime retains 23 CS0649 warnings in importer/QA fixture fields. No EXE build.


## 2026-12-18 — One-shot Stun Cleanse window

- Fixed a turn-loop edge case where holding Stun Cleanse could indefinitely bypass Stun turn consumption without using the card.
- Stun grants one explicit Cleanse opportunity; an unused opportunity is followed by the normal skipped turn. Freeze still consumes the turn and blocks Cleanse.
- Campaign QA verifies Cleanse can be clicked while Stunned, the grace is one-shot, and unused Stun is consumed. Full Unity QA returned to Lobby with 0 Console warnings/errors; runtime/editor C# builds pass. No executable build.
- Added a real-card Time Stop regression: QA clicks the card, confirms the enemy action is skipped, checks Mana is charged once and deck-cycle retention, and verifies the player can act again. Fixed the one-action turn lock after Time Stop's synchronous enemy-turn skip. Full Unity Campaign QA passed and returned to Lobby with 0 Console errors/warnings; no EXE build.
- Settings Reset was clicked in Play Mode and verified across Audio and Display defaults. Pre-test PlayerPrefs were restored after visual verification; local-account smoke test and authenticated Settings Sign Out UI flow both passed.

## 2026-12-18 — Remove duplicate Settings navigation
- Removed the visible Fullscreen shortcut from the Settings rail; the actual Fullscreen control remains in Display.
- Hid the duplicate Close button because Back already returns to the previous scene. The Settings controller no longer stores or wires the stale references.
- Play Mode review confirmed the Audio and Display pages still switch correctly, with one Save All, Sign Out and Reset action row. `Validate Playable Build` passed after Unity reloaded the scene.
- Serialized Reset label is now simply `RESET`, preventing the two-line label before runtime UI setup; the validator checks this exact action name.

## 2026-12-18 — Healing card UI click regression
- Added real UI click QA for Greater Heal and Regeneration, asserting Mana, discard, VFX, healing and duration through an enemy action.
- Full isolated campaign QA returned to Lobby after victory/reward, economy and card-drop checks; Unity Console 0 errors/0 warnings. Editor C# build and playable-build validator passed. Immortality still has official CardData/lethal-effect coverage, but its real click path remains unverified. No EXE build.

## 2026-12-18 — Localize combat popups; scope Settings validator
- Combat popups now translate through the existing English/Vietnamese service, including dynamic block and revive values. Campaign QA checks locale translation and completed the full isolated campaign with no Console warnings/errors.
- Fixed a false positive in the Settings validator by restricting duplicate Close detection to the preview SettingsScene. Unity validator passed after the fix. Editor C# build passed with 0 errors (23 existing Runtime CS0649 warnings). No EXE build.

## 2026-12-18 — Battle hand bounds
- Repositioned `HandContainer` in all six battle scenes to y=-420 after Game View inspection found bottom clipping. Added build validation for the campaign hand container and active-card bounds checking in Pause QA.
- Unity Pause QA passed all six arenas; `Validate Playable Build` passed scene paths, stages and card catalog. Editor C# compile passed with 0 warnings/0 errors. No EXE build.
- Settings controls remain Save All, Sign Out and Reset; Reset defaults and signed-in Sign Out flow were verified earlier.

## 2026-12-18 — Earth Binding attack cinematic
- Extended Campaign QA to use the real hand click for Earth Binding and verify its effective hit, Mana cost, discard, VFX, Root, and melee pull. Isolated leftover Poison/Burn in the fixture so turn-end DoT does not distort the damage assertion.
- Fixed the actual attack branch: Earth Binding now keeps its range and calls the bound-enemy pull after applying the hit. Unity's full isolated Campaign QA passed Earth Binding and continued through ICE3 rewards, Shop, Gacha, quests, sale boundaries, card drop, and economy replay.
- Editor C# build completed with 0 errors and 23 pre-existing CS0649 warnings in VFX importer/QA fixture fields. No EXE build.

## 2026-12-18 — Purification real click flow
- Added a live card-hand QA for Purification, confirming that it removes both Player DoTs, pays Mana, discards the card and plays its VFX. The fixture seeds Poison/Burn and waits for the next turn's action limit to reset before clicking.
- Full Isolated Campaign QA completed to Lobby/Edit Mode with 0 Unity Console errors and warnings; Editor C# build passed with 0 warnings/errors. No EXE build.

## 2026-12-18 — Immunity real click flow
- Added battle-hand QA for Immunity: verifies the duration after a complete enemy action, blocks incoming Poison/Stun, and checks Mana, discard and VFX. Reordered Immunity before Purification and Earth Curse so an earlier Freeze Breath cannot make the test miss its action window.
- Corrected fixture timing to check the discard at EnemyTurn start before the card can be reshuffled into a tiny test deck; waits for PlayerTurn before checking the remaining Immunity duration. The support-card fixture removes duplicate injected copies from active piles.
- Full refreshed Unity Campaign QA logged pass markers for Earth Binding, Immunity, Purification and Earth Curse, then continued through ICE3 rewards, quests, sale, wallet and economy replay to Lobby/Edit Mode. Editor C# build passed with 0 warnings/errors. No EXE build.

## 2026-12-18 — Immortality card-click regression
- Added a real battle hand flow for Immortality and verified it prevents lethal damage at 1 HP, with correct Mana charge, discard, duration and VFX.
- Refreshed Unity scripts, ran the full Isolated Campaign QA, confirmed the new pass marker and completed the suite back to Lobby/Edit Mode. Console: 0 errors, 0 warnings. Editor compile: 0 warnings/errors. No EXE build.

## 2026-12-18 — Summon Lisa click and one-time revive
- Added the actual hand click path for Summon Lisa, including Mana cost, VFX, Exhausted pile disposition and its one-time 35% Max HP revive after lethal damage.
- Corrected the QA expectation after confirming the card is marked `oneTimeUse`; its Exhausted disposition is intended. Refreshed full Unity Campaign QA passed both Lisa and Immortality and returned to Lobby/Edit Mode. Latest Console: 0 errors / 0 warnings; Editor compile clean. No EXE build.
- Added a real battle click-path regression for Summon Mephiles, covering Mana, one-time Exhausted disposition, VFX and a physical hit block. Full isolated Campaign QA passed in Unity and returned to Lobby/Edit Mode.
- Re-ran Unity's Playable Build validator after the combat regression; scene paths, six-island stages and official 20-card catalog passed. No standalone build was generated.
- Expanded isolated campaign regression coverage: Rock Throw and Burning Magic now pass actual battle hand clicks, including damage, Mana, discard, VFX and Burn duration. The full Unity Campaign QA completed and returned to Lobby/Edit Mode.

## 2026-12-18 — Summon Kuriana and Nala UI click regression
- Added real battle-hand click coverage for the two remaining Metal cards. Kuriana checks its persistent skill lock, Mana, Exhausted pile and VFX; Nala checks three shield-absorbed hits, unchanged HP, Mana, Exhausted pile and VFX.
- Unity's final refreshed Campaign QA run logged the Kuriana/Nala pass marker, then completed status/card checks, ICE3 victory/rewards, Shop/Gacha, quests, wallet, drops and economy replay back to Lobby. Current Unity Console: 0 errors / 0 warnings. Historical failed attempts remain in Editor.log; later full rerun passed. No EXE build.
- All 20 official cards now have at least one real hand-click QA path. Longer varied-deck/difficulty balance and release QA remain open.

## 2026-12-18 — Validate runtime-reachable prefabs
- `Validate Playable Build` now walks recursive dependencies of enabled Build Settings scenes and opens each referenced Prefab asset to check every child for missing MonoBehaviours.
- Editor C# compilation: 0 warnings / 0 errors. Unity 6.3 validator passed scene paths, stages, the official card catalog and the new prefab scan; Console showed 0 warnings / 0 errors. No EXE build.

## 2026-12-18 — Official card-use audio coverage
- Added five original synthesized elemental card cues and assigned SFX to all 20 official CardData assets; Flame Slash and Duo Slash retain the licensed CC0 swing sound.
- The official card generator now restores the per-element SFX assignment, and the build validator rejects cards with no audio clip. `dotnet build Assembly-CSharp-Editor.csproj --no-restore -v:q` passed with 0 warnings/errors. Unity 6.3 validator and full Campaign QA passed after import; no EXE build.
- Listening review could not be completed because audio loopback is unavailable to the active model. Enemy/status/result cues, category-specific music and subjective audio review remain open.

- Set the five generated one-shot cues to preload because their total raw size is under 220 KiB; reran the Unity validator after reimport with no warnings/errors.

## 2026-12-18 — Combat impact audio and campaign QA
- Added three selected Kenney Impact Sounds CC0 clips for normal impact, critical hits and shield blocks. Existing swing sound now plays on the shared enemy attack path; routed block/critical events through the battle SFX source and assigned cues on LV1–LV3, ICE1–ICE3 and Chaos Rift.
- Playable-build validation now checks all six battle audio references on each of the seven scenes. Unity validator passed; Editor C# build completed with 0 warnings and 0 errors.
- Full Campaign QA returned to Lobby/Edit Mode and passed combat/card effects, defeat, ICE3 victory/rewards, Gacha x10, quest navigation/claim, shop/wallet and economy replay. Unity Console showed 0 warnings/errors. No EXE build.
- Listening review remains open; result/shop cues and subjective mix review are still incomplete. Healing/status feedback and region-specific music were added in later entries below.

## 2026-12-18 — Region-specific music routing
- Added selected OpenGameArt CC0 tracks for map ambience, early battle, winter encounters and finale battles. Each battle scene now points to its progression/region track; map ambient loads through Resources while the existing lobby/menu track is preserved.
- Updated the Unity build validator to reject missing map music and wrong per-scene battle-track assignments. Unity 6.3 validation passed after import; Console showed 0 warnings and 0 errors. Editor build completed with 0 errors and 23 existing CS0649 warnings from JSON/importer/QA fixture fields.
- Music has been imported and routed but was not auditioned during this pass. No standalone EXE build.

## 2026-12-18 — Healing and status audio feedback
- Added original generated cues for successful player healing and Poison/Burn/Stun/Freeze application. Playback goes through the shared battle SFX channel and respects the player's existing SFX volume controls.
- Playable-build validation now checks both gameplay cue resources. Editor C# build passed with 0 errors and 23 existing `CS0649` warnings; Unity import and final validator passed. Isolated Campaign QA returned to Lobby with 0 warnings/errors. No EXE build.

## 2026-12-18 — Battle result audio
- Confirmed existing Shop feedback for open/close, hover, purchase success and rejection. Added original generated Victory/Defeat cues when the battle result panel is shown, through the shared SFX channel.
- Playable-build validator now requires all four gameplay cue resources. Unity 6.3 import and validation passed; the full Isolated Campaign QA reran through victory, rewards, economy/shop and returned to Lobby. Console finished with 0 warnings/errors. No EXE build.

- Unity Campaign QA completed after Gacha audio/localization changes; validator and full suite passed, including x1/x10 pulls and gallery reopening. Game View review confirmed all result stat labels and Victory rewards are visible. Quest Journal QA now waits for the Side Quests list to rebuild before clicking a row, avoiding a flaky immediate assertion.
- Battle result reward tiles now remain visible on defeat with explicit zero amounts for Coin, EXP and Gems. Campaign QA asserts values for both outcomes; full Unity suite, playable-build validator and isolated account-save smoke test passed. The account smoke test intentionally emits recovery/future-schema warnings against temporary test data. No EXE build.
- Follow-up: centered and bolded result reward amounts after seeing that small zero labels were hard to read. Campaign QA now asserts the visible text value, font weight, size and alignment; victory result reviewed in Game View, suite returned to Lobby, Console 0 warnings/errors.

## 2026-12-18 — Settings UX
- Gộp nút lưu thành Save All, giữ Reset và thêm Sign Out tài khoản; loại bỏ điều khiển nhạc trùng, sắp gọn Audio/Display và bổ sung nhãn FPS rõ ràng.
- Căn lại hàng nút và nhãn ngôn ngữ; giảm cỡ/auto-size nhãn Volume để bản dịch tiếng Việt cách thanh trượt.

## 2026-12-18 — Playability regression check
- Re-ran Unity Playable Build validation and complete Isolated Campaign QA after the Settings work. Validator and campaign/economy/card/quest/Gacha markers passed; the run returned Unity to Lobby/Edit Mode. No executable was built.

## 2026-12-18 — Settings navigation spacing
- Moved Audio/Display/Back captions below their decorative icon frames. Rechecked Vietnamese Audio and Display pages at 1920×1080; labels and all control rows fit without overlap.

## 2026-12-18 — Settings responsive UI check
- Verified Settings Audio and Display at 1280×720 in both languages. All controls and action buttons remain inside the panel and translated labels fit.

## 2026-12-18 — Editor profiler capture utility
- Added an Editor Play Mode capture utility and CSV audit output. It records 300 post-warmup frames and reports available runtime counters by scene/resolution.
- Fixed frame-time unit scaling and explicitly started ProfilerRecorders; all-zero counters are now omitted. First verified SettingsScene sample (1920×1080): frame median/p95 6.948/7.258 ms, CPU main thread 4.247/4.802 ms, render thread 1.071/1.303 ms, GC allocation median 9,469 bytes/frame, Gfx memory 296 MB, texture memory 269 MB. GPU timing is unsupported/zero on the current setup. Treat results as Editor-only, not a Player benchmark. Editor build passed 0/0; no EXE built.

## 2026-12-18 — Battle guide in Pause
- Added a four-page English/Vietnamese battle guide in the existing Pause scene for turns, cards/Mana, enemy intent, defense/healing and status effects. Previous/Next/Back navigation and an Escape-to-close handler are included.
- Fixed an instance-binding bug found during QA and coordinated Escape handling to keep the battle paused.
- Visually checked the guide in Unity Play Mode. Expanded Pause QA to validate every page and both navigation directions; all six campaign arenas passed Settings, Continue, cancel and Exit checks. Editor C# compile: 0 errors; 23 existing CS0649 warnings in VFX importer/QA fixture fields. No EXE build.

## 2026-12-18 — ICE intent localization
- ICE enemy telegraphs now localize their action names plus damage/hit/freeze details, with auto-sized text to fit longer translations. Existing status badges and their hover descriptions were reviewed and already support Vietnamese.
- Added a runtime regression that switches to Vietnamese for an ICE1 telegraph assertion and restores the user's setting in a `finally` block. Full Pause QA passed all six arenas; Editor C# build had 0 errors and 23 existing CS0649 warnings. No EXE build.

## 2026-12-18 — Remaining combat popup localization
- Translated the Frozen “cannot play” restriction and critical damage labels (for example, `CRIT -12` ↔ `CHÍ MẠNG -12`).
- Campaign QA checks both translation directions and exercises an actual Frozen card click in Vietnamese, verifying the popup while Mana/card state remain unchanged and restoring the previous language.
- Full isolated Campaign QA passed the new regression plus existing battle/card/economy/quest systems and returned Unity to Lobby/Edit Mode. Editor C# build: 0 errors, 23 existing CS0649 warnings. No EXE build.

## 2026-12-18 — Local asset license inventory
- Added `ASSET_LICENSE_AUDIT.md` documenting bundled license evidence, attribution conditions, and unresolved provenance/runtime checks.
- Recorded the personal-use-only Pixel Game example font and incomplete local license evidence for Elemental Magic VFX Lite; static scan found no Pixel Game references outside TMP Examples & Extras, but final Player inclusion still needs verification.
- No assets were deleted or changed; no EXE build.

## 2026-12-18 — Six-island Editor performance baseline
- Added six 300-frame Editor Play Mode captures (LV1–LV3, ICE1–ICE3, 1920×1080) and summarized them in `ProfilerAudits/campaign-editor-baseline-2026-12-18.md`.
- Observed 6.821–6.941 ms frame median / 7.393–9.294 ms p95 and 10.62–11.80 KB/frame median GC allocations. DX12 Editor GPU timing is unavailable; LV2/LV3 texture memory counters are highest (~731–732 MiB).
- Left project graphics settings unchanged pending call-stack diagnosis and Development Player/device measurements. No EXE build.

## 2026-12-18 — GC allocation call-stack follow-up
- Captured Profiler evidence on ICE3 with GC.Alloc call-stack capture enabled. The selected sample was polluted by EditorLoop/RenderLoop (~76 ms), and no script-specific allocation stack could be attributed. Kept source code unchanged pending a clean sample.
- Editor C# project build passed with 0 warnings and 0 errors. No EXE build.

## 2026-12-18 — Combat feedback and Lobby startup
- Re-ran Unity Isolated Campaign QA through healing/shield card clicks, status effects, campaign rewards, Gacha, quests, Shop, wallet and economy replay; final marker passed. Live captures showed heal aura/HP recovery and ICE1 `BLOCK 12` feedback with VFX.
- Added a static portal background fallback while Lobby H.264 video prepares its first frame and on decode error; the RawImage switches to video after its first valid frame. Unity imported the change and the scene displays the animated Lobby art. The video's timestamp correction warning remains.
- Runtime C# build: 0 errors, 23 existing CS0649 importer warnings. No EXE build.

## 2026-12-18 — Playable build validation
- Ran Unity's Validate Playable Build after importing the Lobby video fallback. Scene paths, stages and official card catalog passed; no EXE was built. Runtime profiling, multi-resolution localization, full encounter balance and final release QA remain open.

## 2026-12-18 — Enemy skill variety
- Enemy AI now avoids selecting the same special skill consecutively when it has another authored skill; normal attacks reset the sequence, and one-skill enemies are unchanged.
- Full Unity Campaign QA verifies this deterministically during the Elsa ICE3 encounter and passes through the campaign, Gacha, quests, wallet, card drop and economy replay. No EXE was built.

## 2026-12-18 — VFX license audit correction
- Corrected the Elemental Magic VFX Lite inventory: its bundled README grants commercial-game use and editing, with optional credit and no standalone redistribution. Verified eight HD fire-projectile frames are referenced by the Fireball VFX. Kept all assets in place; original source/version provenance remains open.

## 2026-12-18 — Quest and Wallet localization
- Filled missing English/Vietnamese Quest Journal and Wallet status text, including quest readiness counts and simulated purchase receipts; added translation regression assertions and checked for duplicate case-insensitive keys.
- Runtime and Editor C# builds passed; Unity Campaign QA returned to the Lobby/Edit Mode after Quest, Wallet and economy checks. Full visual localization/resolution review remains open.

## 2026-12-18 — Campaign HUD localization
- Removed mixed-language copy from the stage-selection player HUD, localized ENERGY and the card-drop notification, and added EN/VI round-trip assertions for each dynamic label.
- Runtime and Editor builds passed; the full Unity Campaign QA passed the new assertions and completed through Quest, Wallet and the final economy replay marker. Returned to Lobby/Edit Mode; no EXE build.

## 2026-12-18 — Shop audio regression
- Added a Campaign QA check for all Shop one-shot clips, shared SFX routing and actual hover-triggered playback.
- Refreshed Unity's script assemblies before the final full QA run. The Shop audio check and complete campaign/economy suite passed; direct listening remains open because this session cannot capture audio input.

## 2026-12-18 — Wardrobe localization
- Localized the fixed MainCharacter profile's complete text, including multiline copy and navigation, and added a live EN/VI Play Mode assertion for the actual Wardrobe scene.
- Unity build and full Campaign QA passed through Quest, Wallet and final economy replay; the Editor returned to Lobby/Edit Mode.

## 2026-12-18 — Map difficulty localization
- Added bilingual handling for the dynamic difficulty value in island info panels, with QA confirming the numeric stage rating is preserved when switching both directions.
- Runtime and Editor builds succeeded; full isolated Campaign QA completed and returned to the Lobby in Edit Mode.

## 2026-12-18 — Main-menu account sign-out QA
- Added a regression through the actual Lobby profile account UI, checking registration, account action label, sign-out back to Guest, and sign-in restoration of the same account.
- Unity Editor build and full Isolated Campaign QA passed; the Editor returned to Lobby Edit Mode. No EXE build.

## 2026-12-18 — Combat status tooltip fix
- Corrected the status tooltip to position within its actual RectTransform parent instead of requiring a Canvas ancestor; this restores tooltip visibility for fallback parents and guards narrow bounds.
- Added real badge-hover content assertions for Stun in EN/VI. Fixed isolated Campaign QA cleanup for nested local-account files. Runtime/Editor builds and the full Campaign QA suite passed.

## 2026-12-21 — QA audit and editable UI panels
- Fixed Dragon and Medusa Animator controller references and added clearer isolated campaign QA raycast diagnostics.
- Materialized Gacha, Quest, Wallet and Wardrobe runtime-authored panels into editable scene hierarchies. Bound their actions through serialized controller references, reused each scene's EventSystem and removed duplicate event systems. Verified mouse interaction at 4:3 and restored the Unity Game View to Full HD.
- Added deterministic production Gacha distribution QA and refreshed the project asset dependency audit. No economy tuning or asset deletion was made.
- Built and opened the current Windows Development QA Player. Confirmed Exit Game crashes in UnityPlayer.dll on DX12 and DX11; release status is recorded in `IMPLEMENTATION_REPORT.md`.

## 2026-12-20 — Gacha odds readability and campaign QA fixture
- Gacha drop rates now use two readable lines; duplicate compensation is concise and localized. Play Mode QA checks 1280×720 odds/duplicate copy for wrapping and clipping.
- Corrected the campaign progression QA fixture to spend Coin on Coin-only cards; its previous first choice was a Gem-only Stone Shield.
- Editor build and full isolated Campaign QA passed through the final replay economy marker. ICE3 Normal still failed in the progression probe after 170 damage and remains an open balance task. No EXE build.

## 2026-12-18 — Shop wallet persistence and campaign balance
- Shop card purchases now use the shared CurrencyManager spend/persistence path. Corrected isolated Campaign QA wallet initialization; after three 500-Coin purchases, 1,800 Coin becomes 300 and reload preserves wallet, inventory, and equipped cards.
- Reduced the LV3-only GreenGoblem to 48 HP, 10 normal-hit damage and 4 base damage on its two-hit Critical Strike after confirming LV1–LV3 starter-deck Normal progression with three stars on LV3.
- Balanced Elsa's ICE3 Normal encounter at 55 base / 65 awakened HP, with 7 base attack, 9 awakened attack and 6 Critical Strike base damage. The awakening and authored combat presentation remain intact.
- Full Unity Campaign QA passed to the final replay economy marker. Automated campaign probe cleared ICE3 Normal with one star after 173 received damage; three-star final-boss balance remains open. Runtime and Editor builds passed with 0 warnings/errors. No EXE build.

## 2026-12-18 — Replay EXP balance
- Reduced EXP on repeat wins at the same stage and difficulty to 35%, matching the existing replay Coin multiplier. First-time clears for each difficulty still receive full EXP.
- Updated island reward previews and Campaign QA to verify the map quote and persisted XP after replay. Full Unity Campaign QA and runtime/Editor C# builds passed; no EXE was built.

## 2026-12-18 — Locked island requirements
- Locked island clicks now open the stage preview and show the exact unlock requirement in English or Vietnamese. Difficulty and battle-start controls stay disabled until the island is unlocked; closing restores map interaction.
- Kept the locked requirement concise and enabled bounded TMP auto-sizing; live QA confirms its title and message fit in EN/VI and all locked controls remain disabled.
- Fixed the stage-map validation warning to report live array sizes. Added a live regression for the LV1 map unlock flow and verified the full Campaign QA, including replay rewards. No EXE was built.

## 2026-12-18 — Combat status tooltip fix
- Corrected the status tooltip to position within its actual RectTransform parent instead of requiring a Canvas ancestor; this restores tooltip visibility for fallback parents and guards narrow bounds.
- Added real badge-hover content assertions for Stun in EN/VI. Fixed isolated Campaign QA cleanup for nested local-account files. Runtime/Editor builds and the full Campaign QA suite passed.
