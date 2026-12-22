## 2026-12-12 — QA fixes from Windows playtest

- Fixed Stun turn duration: End Turn no longer consumes a pending Stun before the next player-turn skip; consumption remains in the actual skipped-turn transition. Added a Campaign QA assertion for Stun/Freeze persistence through End Turn and recovery.
- Fixed Earth Binding: it is now classified as an attack/control card, plays the authored attack animation, deals 12 damage, and then applies its melee pull/Root. Ranged enemies still take the hit but are not pulled. Updated the generated CardData and added a Campaign QA damage assertion.
- Added live SFX preview when adjusting the SFX slider. Shop interactions now play the licensed Kenney UI clip and animate a short button punch. Added a localized language toggle to Settings, English/Vietnamese shared action labels, and bilingual combat status descriptions; HP readouts now explicitly label HP.
- Profile names now accept 1–16 letters/digits/spaces/underscore/hyphen; long legacy names are safely shortened in the profile display. Card outer frames join element tinting. Replaced the mistaken Exit Game action with a main-menu account sign-out button, shown only for signed-in players.
- Unity 6.3 Tundra compilation succeeded, playable-build validator passed, Campaign QA completed with the new Stun and Earth Binding assertions, and Pause QA passed all six arenas. Windows x64 Development QA build succeeded at `Builds/Windows-QA/20261211-172957-814/LUNA.exe` (build report: 856,704,870 bytes including data). No manual listen-through, language-toggle visual review, or Release build was performed.
## 2026-12-11 — Windows QA build

- Theo yêu cầu mới nhất “build game ra”, chạy `Chaos Card > Game Completion > Build Windows QA` trong Unity 6.3. Trước đó `Validate Playable Build` pass; build x64 Development hoàn tất, Editor.log ghi `Build Finished, Result: Success` và `[LUNA] Windows QA build succeeded`.
- Output: `Builds/Windows-QA/20261211-021450-088/LUNA.exe` cùng `LUNA_Data`, `UnityPlayer.dll`, `MonoBleedingEdge`, `D3D12` và crash handler. Đây là Development QA build; chưa kiểm tra Release configuration và không tự chạy EXE.
- Các ghi chú cũ “không build EXE” mô tả trạng thái/lệnh ở những lượt trước; mục tiêu build đã được đáp ứng theo chỉ dẫn mới nhất.
# LUNA — Autonomous progress

## Phiên hiện tại

- Theo yêu cầu mới nhất, đã thêm lệnh `Chaos Card > Game Completion > Build Windows Release` dùng `BuildOptions.None`, giữ nguyên lệnh Development QA. Unity 6.3 báo `Build Finished, Result: Success`; bản Windows x64 Release nằm tại `Builds/Windows-Release/20261222-092556-656/LUNA.exe` (667,136 bytes; gói gồm 239 file, 853,879,457 bytes). 21 scene đang bật trong Build Settings được đưa vào build. Chưa chạy EXE smoke test; lỗi thoát game từng được ghi nhận vẫn là hạng mục release QA riêng.

- Rà trực tiếp LV1 Game View ở Full HD, tái hiện Earth Curse bị cắt ở dòng cuối. Xác nhận runtime Text TMP nhận mô tả từ `LunaLocalization`, sau đó rút gọn câu EN/VI để đủ 4 dòng trong parchment; giữ nguyên sát thương 18 HP, phá Shield và +25% card damage nhận trong 1 lượt. Có lần Unity chưa tự nạp file ngoài; dừng Play Mode, dùng Assets > Refresh, khởi động lại rồi xác nhận cả bốn mô tả hiện đủ. Runtime compile sau đó pass 0 warning/0 error; chưa bấm thẻ, chưa kết thúc trận.
- Bổ sung sắp xếp thẻ vào Inventory: nút fantasy có thể chỉnh trực tiếp dưới `ShopCanvas/InventoryPanel/InventoryHeader`, bấm đổi giữa độ hiếm, Mana, tên và số bản sao; bộ lọc hệ vẫn áp dụng. Unity Shop Play Mode ở Game View Full HD xác nhận Inventory thật có 12 thẻ, nút đổi chế độ và danh sách đổi thứ tự. Chi tiết thẻ, chỉ số, hệ, số lượng trang bị và nút sort đều cập nhật theo EN/VI; card đang chọn được làm mới khi đổi ngôn ngữ. Thoát Play Mode, không thay đổi thẻ/tài khoản; runtime compile pass 0 lỗi, còn 23 CS0649 serialization/importer warnings cũ.
- SettingsScene được mở trực tiếp trong Unity Play Mode để rà ở 16:9. Xác nhận Audio/Display chuyển trang, ngôn ngữ English/Vietnamese cập nhật đồng bộ, Save All bấm được. Rút nhãn Reset về một dòng và helper còn `APPLIES NOW • SAVE ALL`; tiếng Việt dùng `ÁP DỤNG NGAY • LƯU TOÀN BỘ`, Master đổi thành `CHUNG` để chừa khoảng cách với slider. Runtime build qua 0 lỗi/23 warning có sẵn ở VFX importer/trường QA; Editor build 0 lỗi/0 warning. Chưa bấm Reset nhằm tránh thay đổi settings người chơi; phiên đang là Guest nên chưa xác minh thao tác sign-out tài khoản đã đăng nhập. Không build EXE.
- Sau chỉnh sửa Settings, chạy trực tiếp `Chaos Card > Game Completion > Validate Playable Build`: pass toàn bộ scene path, stage và official card catalog; Unity Console hiển thị 0 errors/0 warnings.

- Trạng thái hiện tại theo yêu cầu mới: MainCharacter là nhân vật duy nhất trong cả sáu battle scene; PlayerSkinCatalog, mua/trang bị skin và scene chọn Hero đã rời gameplay. Wardrobe là hồ sơ MainCharacter. Bộ skin/animation cũ ở archive ngoài `Resources`, save fields cũ vẫn đọc được nhưng bị bỏ qua. Unity compile + isolated Campaign QA + kiểm tra trực quan Wardrobe đã pass; không build EXE. Chi tiết lần tối ưu và phạm vi còn lại ở cuối file.

- Sửa UI thanh Music/SFX trong SettingsScene: artwork thanh lấp đầy cũ chứa viên ngọc giữa, khi kéo dãn phủ thành vạch đứng gây chồng lấn; đổi sang art thanh vàng đã có trong cùng scene, thu khung slider về đúng tỷ lệ và ẩn tay kéo xanh trùng với viên ngọc gắn trên thanh. Unity Play Mode xác nhận Music và SFX đều kéo được, phần trăm thay đổi theo vị trí; sau QA thoát Play Mode, không lưu giá trị thử. Visual review ở Game View Full HD.

- Ghi chú audit roster cũ (đã superseded): trước đây catalog chứa Warrior/Pyromancer/Dragon cùng các skin đổi tint; theo quyết định hiện tại các lựa chọn đó đã bị bỏ khỏi gameplay. Prefab Kirito vẫn là demo ngoài roster battle.

- Hoàn thiện luồng audio toàn cục cho Music/SFX: gắn audio button, player âm thanh đơn, Lobby music, Stage Select, âm thanh trận và Pause vào `FantasyAudioChannelSource`; slider đổi riêng từng kênh, Master áp dụng qua AudioListener, nút Music ON/OFF được lưu theo settings. Reset khôi phục Music ON và đồng bộ nhãn/nút. Pause QA ban đầu phát hiện slider Pause chưa cập nhật bridge; đã sửa và chạy lại thành công đủ LV1–LV3, ICE1–ICE3. Settings/Continue/Exit, Camera Shake và kiểm tra Music/SFX độc lập đều pass. Runtime + Editor build pass; còn 3 warning runtime cũ không liên quan. Chưa có AudioMixer asset trong project; routing hiện dùng AudioSource channel bridge. SettingsScene Play Mode đã kiểm tra Audio → Graphics → Audio. Tìm thấy Image alpha 0 của Content Panel vẫn bật Raycast Target, phủ lên nút Audio khi Graphics mở; đã tắt raycast tại `Assets/Scenes/SettingsScene.unity`. Trang Graphics cũng được đặt inactive mặc định để tránh hai trang chồng lên nhau khi mở scene trong Editor. Chạy lại Play Mode ở 16:9 và 16:10: cả hai tab nằm gọn, nhãn không bị cắt và chuyển qua lại được. Cần nghe trực tiếp và kiểm tra thêm độ phân giải nhỏ.

- Chạy lại toàn bộ Isolated Campaign QA trong Unity sau khi Editor import assembly mới. Pass các nhóm click Stun Cleanse, Freeze/Stun skip-turn, Immunity chặn debuff và giảm lượt, Mephiles chặn một hit vật lý/không chặn phép, Immortality, Revive, Regen; sau đó pass trận ICE3/Elsa, reward, gacha, wallet, quest, shop, economy và trở về lobby. Fixture được sửa: Retry kiểm tra battle mới; thẻ Stun Cleanse được phép nằm trong draw/hand sau auto-reshuffle; death gate kiểm tra trạng thái death rig thay vì tên frame Warrior không khớp clip MainCharacter. Log kết thúc không có exception.

- Mở rộng QA phòng thủ/hồi máu theo đúng thẻ: Immunity chặn Poison/Stun đúng hạn; Summon Mephiles chặn một hit vật lý, báo `GUARDED` và không chặn phép. Các hành vi này đã pass trong Unity Play Mode Campaign QA.

- Tinh chỉnh popup từ chối thẻ: khung rộng 8.5 units, auto-size không ngắt dòng và thời lượng 1.25 giây để lời giải thích Stun/Freeze đọc được. Build pass; còn bốn warning runtime cũ, Editor không warning.

- Bổ sung UX phản hồi khi Stun/Freeze khóa lá bài: click bị chặn hiện nhãn nổi `STUNNED - USE CLEANSE` hoặc `FROZEN - CANNOT PLAY`; không trừ Mana hay lấy lá khỏi tay. Campaign Play Mode QA dispatch click cho cả hai trường hợp và pass.

- Bổ sung end-to-end QA: bấm Stun Cleanse khi bị Stun; kiểm tra bài trừ Mana, giải Stun và theo dõi thẻ qua discard/reshuffle; Stun + Freeze khiến enemy action skip và tự khôi phục lượt. Unity Campaign QA đã pass.

- Mở rộng Campaign QA trạng thái: Freeze trừ đúng một lượt skip; Stun Cleanse gỡ Stun; Purification gỡ Poison và Burn; Poison/Burn gây đúng 5 HP tổng, bỏ qua Shield rồi hết sau một tick; Time Stop token chỉ chặn một action. Bài kiểm tra còn bao gồm Immortality, Revive và Regen. Unity chạy lại toàn Campaign QA đến lobby, các nhóm trước đó đều báo pass và không có timeout/exception mới; Editor build 0 warning và diff check sạch. Đây là kiểm thử status/controller trong scene battle, chưa thay thế kiểm thử click UI từng lá trong trận thật.

- Rà soát luồng phòng thủ/hồi máu: cú đánh chí mạng được chặn bởi Immortality nay hiện `IMMORTAL` màu xanh và giữ người chơi đúng 1 HP; Revive hiện `REVIVE +N HP`, khôi phục tối thiểu 1 HP theo phần trăm Max HP và chỉ dùng một lần. Campaign QA mở lại scene battle thật, ép lethal hit cho cả hai hiệu ứng, xác nhận popup, HP, cờ tiêu thụ Revive; kiểm tra Regeneration hồi đúng 8% sau Enemy Action và hết đúng một lượt. Unity Campaign QA chạy tới lobby và báo pass; runtime/editor build pass, Editor 0 warning, Runtime giữ 4 warning cũ.

- Kiểm tra lại `Nguyen_Glitch` với origin: local `5c55cb7ef`, remote `a819a055b`, local đang sau 1 commit. Commit remote thêm một actor MechaChaos vào ICE1 cùng clip/controller Idle và rút gọn mạnh hai TMP fallback assets (xóa 1880 và 830 dòng). Hai fallback trong workspace hiện khớp nội dung remote; chưa nhập commit, vẫn giữ nguyên trạng thái nhánh theo yêu cầu trước đó.

- Rà lại cue hành động địch ở ICE1–ICE3. Tạo bảng dự báo ICE có nền xanh đậm, viền sáng, tên hành động và sát thương/số hit/trạng thái; vị trí bám theo enemy nhưng kẹp trong vùng nhìn. Arena VFX được tách khỏi transform của RoundManager để không bị scale lệch. Chụp Game View khi chơi ICE1 xác nhận “ICE STRIKE / 10 DMG” đọc được ngay trên wolf. Tăng VFX nhiều hit để từng cú có đường băng và đợi đúng thời gian bay.

- Audit scene ICE tìm thấy đội hình bị đảo so với mô tả: ICE1 chạy IceWolf trước Medusa; ICE2 chạy MechaFrost trước IceBlizard thay vì FrostMedusa → MechaFrost. Sửa mảng prefab của hai scene để đúng thứ tự chiến dịch. Bổ sung Glacier Pounce có cue riêng cho IceWolf; Frost Cannon của MechaFrost được hạ xuống 18 damage, tỉ lệ dùng 35%, đóng băng 15%, và cue báo tên/damage/hit/freeze. Các projectile băng nhiều hit nay có impact burst cùng tinh thể văng; Freeze Breath có impact lớn hơn.

- Sửa fixture Pause QA đếm ambient mote và Battle Spark theo toàn scene vì ArenaEffects chủ ý tạo chúng dưới root độc lập. Unity Pause QA chạy đến cuối và báo pass đủ LV1–LV3/ICE1–ICE3; kiểm tra enemy đúng thứ tự, Freeze Breath ICE, MechaFrost/Frost Cannon, VFX bay và HP giảm. Unity Validate Playable Build cũng pass sau khi sửa tham chiếu. Runtime/editor C# build pass; runtime còn bốn warning cũ không liên quan, Editor không warning.

- Unity Run Isolated Campaign QA ban đầu lộ ba lỗi trong fixture: thiếu chờ RoundManager tạo intent, stage được giữ từ scene trước khi fixture mở LV3, và cue bị xóa sau Defeat khiến QA không bấm Retry. Sửa fixture để chờ intent thật, nạp Stage_03 rõ ràng và chỉ yêu cầu cue trước khi đánh bại ICE1. Reset timeout khi vào nhánh ICE. Lần chạy cuối vượt qua kiểm tra ICE1/ICE3, LV3, replay/reward, economy, Gacha, nhiệm vụ, wallet, Wardrobe và hoàn tất không có exception; log đánh dấu các nhóm pass. Compile runtime/editor đều thành công. Còn bốn warning C# cũ trong project runtime; bỏ warning dự kiến cho các đảo thường khi bỏ qua cue ICE.

- Tạo hai phông bằng ImageGen tích hợp: Chaos Gate Sunset Arena (LV3) và Frostworks Forge Arena (ICE2). ICE1 dùng tên Frostbound Crossing để phân biệt với LV3. Sáu đảo có hướng và tốc độ hạt riêng, hiệu ứng tăng từ vòng 2 và tuyết chuyển thành bão xanh ở pha thức tỉnh của Elsa. Unity Pause QA tải đủ sáu đảo và xác nhận sprite LV3/ICE2. Đã xem LV3 trong Game View, Campaign QA xác nhận bão đổi ngay khi Elsa vào pha 2.

  Prompt LV3: Original widescreen 16:9 2D battle arena background, painterly vivid fantasy JRPG. Chaos Gate on a floating citadel at amber sunset. Monumental broken stone gateway framing a muted violet portal centered in distant middle ground, wind-torn banners and fractured stone arches at sides, distant floating islands beyond. Bottom 38 percent broad solid flat cracked slate dueling courtyard free of all objects for characters and card HUD, top pale dark subdued sky for HUD readability, camera side view with slightly visible floor. No characters, text, UI, logos or borders.

  Prompt ICE2: Original widescreen 16:9 2D fantasy JRPG battle background. Frostworks, an abandoned arcane forge inside a cavern carved from glacial ice. Distinct from an outdoor ice island: dark indigo vault, turquoise crystal pillars, frost-covered bronze machinery and dormant furnaces at sides with restrained orange pilot flames, silhouettes of suspended chains in background. Wide continuous unobstructed slightly reflective flat stone-and-ice dueling platform occupies lower 38 percent. Medium-light clear floor with room for two opposing fighter sprites. Upper band subdued for HUD readability. Side-view perspective. No figures, text, UI, logos or borders.

- Thêm nền LV2 Graveyard Dusk Arena bằng ImageGen tích hợp. Giữ các nền khác và thêm hạt môi trường theo đảo, VFX tích tụ và trúng đòn cho hai phe. Unity Pause QA xác nhận cả sáu scene có hiệu ứng môi trường và player hiện tia khi nhận đòn. Game View 1920×1080 đã xem LV2, bấm Fireball trúng Qua và chờ phản đòn.

  Prompt ImageGen: Original widescreen 16:9 environment background for a 2D fantasy turn-based card battle game. An ancient forest graveyard clearing at violet dusk, cracked flat stone dueling platform in the bottom 35 percent, very broad unobstructed level ground for left and right character sprites, cool violet fog, silhouetted crypts, weathered headstones and blue wisps concentrated on the sides and distant middle ground, soft moonlight, saturated but restrained JRPG hand-painted game background style, clear silhouettes and a low detail upper band for the game HUD. No characters, lettering, borders, UI, logos, or foreground objects obscuring the floor. Landscape composition.

- Tách sao theo độ khó trong từng hồ sơ. Giữ tổng sao và màn đã qua từ save cũ; do dữ liệu cũ không lưu độ khó, Hard cần một lượt 3 sao Normal mới. Lần thắng Hard đầu nhận mức Coin đầy đủ, Gem vẫn cấp một lần mỗi đảo. Card drop Easy/Normal/Hard là 1%/2%/5%, giới hạn cấp thẻ lần lượt 1/2/3 và dùng giới hạn sở hữu hiện có. Unity Play Mode kiểm tra số sao Normal riêng, mở Hard sau khi nạp tiến trình 3 sao Normal và ép một lượt rơi ở LV1 để đối chiếu tên, hình cùng thẻ trong save.

- Sửa ô Gem bị tắt từ component cha trong bảng kết quả của cả sáu đấu trường. Bảng thắng hiển thị Coin/EXP/Gem, bảng thua ẩn thưởng. Cân độ khó theo hệ số HP/sát thương Easy 80%/75%, Normal 100%/100%, Hard 125%/120%; thưởng Coin/EXP theo 100%/150%/180%. Độ khó chọn trong bản đồ lưu theo tài khoản local, hồ sơ cũ mặc định Normal. Đã xem bảng thắng ICE3 trong Game View và xác minh Play Mode đủ ba giá trị ở LV1, LV3, ICE3, thắng lại hiện 0 Gem. Bài thử tài khoản xác nhận hồ sơ A chọn Hard và hồ sơ B có lựa chọn riêng.

- Legendary Sale dùng lịch 11:00–15:00 UTC cho mọi hồ sơ. Unity Play Mode xác nhận banner bấm được, lọc đúng tám thẻ, đóng đúng ở biên giờ mà không trừ ví và cho kiểm tra điều kiện mua ở biên mở. Lịch dùng giờ thiết bị vì chưa có backend thời gian.

- Cấu hình kinh tế mới tập trung trong GameEconomy. Ví mới thêm 250 Coin và 0 Gem một lần, giữ cả số dư cũ và thưởng đã kiếm. Thắng lại trả 35% Coin, độc lập với thưởng EXP. Trận thắng đầu của sáu đảo cho 39 Gem, nhiệm vụ chính cho 9 Gem và các mục tiêu phụ ngoài Gacha cho 9 Gem. Đây là mức tối đa từ các nguồn hữu hạn đã liệt kê, chưa trừ chi tiêu. Nhiệm vụ quay không hoàn Gem, Coin đổi còn 8 mỗi Gem và bù thẻ trùng còn 15 Coin. Thẻ cấp 1/2 dùng Coin, cấp 3/4 và Kim lần lượt thêm 8/18/55 Gem. Astral giá 650 Coin, giá các skin đầu giữ nguyên. Play Mode đã qua hồi quy chiến dịch, Shop, Gacha, nhiệm vụ, ví và thắng lại hai vòng LV1 Normal nhận đúng 52 Coin, 0 Gem, khớp bản đồ.

- Thêm scene Wallet nối AddCoinsButton và AddGemsButton trong Shop. Tỷ giá chọn 1 Gem = 10 Coin, có ba mức đổi, xác nhận và số dư dự kiến. Gói Gem 60/300/680 có giá minh họa trong Editor/Development và yêu cầu hồ sơ đăng nhập để mô phỏng. Giao dịch và nhật ký ghi cùng lần lưu theo hồ sơ. Đã xem hai tab trong Game View 1920×1080, qua QA nút thật, số dư, gói thiếu Gem, quay về Shop và ca mô phỏng mua Gems trên tài khoản thử. Chưa có cổng thanh toán thật hoặc backend, nên nút nạp tiền ở bản phát hành báo chưa khả dụng.

- Thêm scene Quests và nối Btn_Quests ở Lobby. Sáu nhiệm vụ chính dùng StageData, bảy nhiệm vụ phụ dùng số lần quay, thẻ khác nhau, trận thắng, sao, skin và cấp người chơi. Quest Journal có tab, điểm tiến độ, trạng thái khóa/đang làm/đủ điều kiện/đã nhận, ví và nút đi tới hoạt động. Quest claim ghi Coin/Gem với ID đã nhận trong một lần lưu và khôi phục bộ nhớ nếu ghi thất bại. Đã xem hai tab trong Game View 1920×1080, chạy Quest Journal QA, hồi quy chiến dịch toàn luồng và test độc lập hai hồ sơ local cùng Guest.

- Tách Metal Summon sang `Assets/Scenes/Gacha.unity` và đăng ký Build Settings. Shop có nút Summon Cards trong scene; Back to Shop tải lại Shop. Bố cục toàn màn hình có gallery, khung xem chi tiết, tỷ lệ và giá ở các vùng riêng. Đã nhìn lại trang thẻ nổi bật và lưới x10 trong Game View 1920×1080. Play Mode raycast được cả hai nút chuyển scene, kiểm tra x1/x10, lựa chọn thẻ giữ qua lần mở lại, thiếu Gem và bù Coin.

- Thay bảng chữ Gacha bằng bộ khung và nút Gilded Fantasy có sẵn trong Shop. Có thẻ Kim để xem trước, lật phần thưởng, lưới hai hàng khi quay x10, xem hình và thông tin từng lá, số dư Gem và tỷ lệ rơi. Giấy phép kèm bộ UI cho phép dùng trong game thương mại. Quan sát trực tiếp lưới và nút ở Game View 1920×1080. Play Mode xác nhận đủ hình và khung cho từng lá, giá trên nút nằm một dòng, chọn lá cuối đổi hình xem trước, mở lại giữ lựa chọn và giao dịch x1/x10 lưu đúng. Còn cần thử trên nhiều kích thước cửa sổ và bằng tay cầm.

- Nối lại TurnManager bị thiếu trên thanh Mana LV1. Kiểm tra cả sáu scene đều trỏ tới TurnManager có tối đa 10 điểm. Thanh Mana dùng sprite khung cũ, phần tô và số cập nhật qua OnEnergyChanged. Play Mode xác nhận thanh Mana giảm đúng khi bấm thẻ ở LV1 và LV3, đồng thời quan sát thanh giảm trực tiếp trong Game View LV1. Giao diện và chỉ số HP giữ nguyên.

- Nâng ca Stone Shield và Minor Heal từ gọi hiệu ứng sang bấm thẻ qua CardInputHandler ở LV3. Play Mode xác nhận trừ đúng Mana, chuyển thẻ vào chồng bài bỏ, khiên hấp thụ sát thương và tắt VFX lúc vỡ, Minor Heal hồi đúng HP và có hào quang. Dùng bộ bài thử và đòn mô phỏng để tạo điều kiện kiểm tra khiên. Thêm thông báo lượng khiên và HP FULL; kiểm tra phản hồi HP đầy bằng ca gọi hiệu ứng riêng.

- Rà m_Script trong các scene bật của Build Settings. Dọn tám tham chiếu còn sót tới TimingManager và BattleDemoController đã bị xóa tại commit `c591e3ad0`. Bản sao sáu scene trước sửa nằm ở `C:/Users/phucn/AppData/Local/Temp/luna-scene-backup-b9burhmg`. Chạy lại Pause QA, cả sáu đảo qua Settings, Continue, hủy và Exit. Editor.log của lượt chạy này không có cảnh báo missing script.

- Unity Play Mode với hồ sơ tạm xác nhận Gacha x1/x10 qua các nút Shop, lần thiếu Gem giữ nguyên dữ liệu, trừ 10/90 Gem khi thành công và khóa nút trong lúc mở thẻ. Bảng tỷ lệ hiển thị riêng, mười dòng phần thưởng vừa khung TMP và vẫn hiển thị khi đóng rồi mở lại. Ca kho đầy xác nhận bù đúng 50 Coin và không tăng số lượng thẻ sau khi nạp lại. Còn cần kiểm tra tỷ lệ qua nhiều lượt và rà bố cục ở các tỷ lệ màn hình.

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

- Easy dùng 85% HP và 80% sát thương đòn đánh của địch. Hard dùng 120% HP và 115% sát thương; Normal giữ chỉ số gốc. Map hiển thị cùng hệ số. Unit HP và damage được làm tròn và chặn tràn số. Unity QA thắng lại LV1 Normal, kiểm tra địch LV1 có 42/60 HP và đòn 10 giảm/tăng thành 8/12 ở Easy/Hard. Chưa chơi trọn từng độ khó hoặc kiểm tra trực quan mô tả map mới.

- Unity Play Mode dùng sự kiện bấm thẻ để thắng trọn hai vòng LV1 ở Normal, không đặt HP trực tiếp. Fireball tạo projectile động từ 8 frame HD Elemental Magic VFX Lite sẵn trong dự án. Thắng LV1 lưu 150 Coin/75 EXP, đạt cấp 2 và mở LV2 trong khi LV3 vẫn khóa. Ca này dùng chiến thuật ưu tiên sát thương, chưa đại diện cho mọi cách chơi hoặc độ khó.

- Hồ sơ mới và save cũ chưa khởi tạo kho nhận Flame Slash, Fireball, Earth Binding và Minor Heal. Deck đã lưu được giữ. Unity Play Mode xác nhận hồ sơ tạm mới có đúng bốn thẻ trong kho, deck và tay bài LV1. Cùng bài thử đã mua Time Stop bằng Coin và Gem, trang bị rồi nạp lại. Chưa cân bằng bằng lượt chơi LV1 trọn trận.

- Battle nạp deck đã lưu khi người chơi vào trận trực tiếp sau khởi động, kể cả khi EquippedDeckManager chưa được tạo bởi Shop. Equip từ chối thẻ chưa sở hữu. QA Play Mode dùng hồ sơ tạm xác nhận deck một thẻ ở LV3 trước lần đầu mở Shop, sau đó mua Flame Slash, trang bị và nạp lại đúng số Coin, số lượng thẻ và deck. Bài thử gọi StoreManager và EquippedDeckManager, chưa xác minh thao tác mua/quay gacha qua UI.

- Đã sửa mô tả ICE3 thành hai dạng Elsa và đổi chỉ số HUD từ Round sang Phase riêng cho boss. Unity Play Mode xác nhận PHASE 1/2 sang PHASE 2/2 khi Elsa thức tỉnh và toàn bộ QA Wardrobe/chiến dịch vẫn pass. Chưa kiểm tra trực quan layout HUD mới hoặc chơi trọn trận Elsa bằng thẻ.

- Đồng bộ QA với nhánh đồng đội: giữ cấu hình ICE3 một vòng đấu Elsa gồm hai dạng. Khôi phục chọn vùng bản đồ theo StageData khi quay về từ trận, đồng thời giữ hỗ trợ vùng 3 và tránh nút dẫn vào vùng chưa gán. Unity Play Mode kiểm tra dạng đầu về 0 HP chuyển sang dạng thức tỉnh 200 HP mà chưa ghi thắng; hạ dạng thức tỉnh lưu 638 Coin, 825 EXP và 10 Gem thắng lần đầu ở Normal, rồi Next tải bản đồ. Bài thử dùng sát thương mô phỏng và chưa kiểm thử toàn bộ kỹ năng Elsa. Mô tả ICE3 trong StageData vẫn nhắc Frost Medusa, khác với cấu hình đồng đội đã chốt giữ.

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
- Kiểm tra UI nhập liệu Auth trong Play Mode. Không tiếp tục hệ skin Player; tiếp tục hoàn thiện luồng thưởng thẻ và ma trận chiến đấu.

- Rà soát roster: xác nhận Kirito hiện là prefab demo (TestAnimation, VFX riêng); Animator chỉ có Idle/Attack/SummonSword, parameter Hurt không có state Hurt và thiếu Death. Chưa đưa vào roster để tránh nhân vật thiếu hành động trong battle.
- Kiểm tra nhánh theo yêu cầu: Nguyen_Glitch = origin/Nguyen_Glitch, local ahead 0 / behind 0 theo remote-tracking ref hiện có; working tree vẫn có thay đổi đã tồn tại, giữ nguyên. Không fetch/pull/merge.

- Combat ICE: chạy ICE1 trong Unity, xác nhận enemy preview hiển thị ICE STRIKE/damage/hit count và Freeze Breath preview; quan sát thấy nhãn ATTACK dạng chữ nổi bị cắt khỏi mép trên khi enemy dash. ArenaEffects.TelegraphIceAttack nay tái sử dụng banner có khung/camera clamp thay chữ nổi, đồng thời giữ charge burst; kiểm tra Play Mode lại có Freeze Breath VFX và damage sequence, Console 0 error / 0 warning. Còn phải kiểm tra banner lúc action và lặp lại ICE2/ICE3; chưa đóng toàn bộ VFX combat.

- Verified ICE1–ICE3 enemy telegraphs in Unity Play Mode: ICE1 normal and Freeze Breath, ICE2 Freeze Breath, ICE3 Elsa Ice Strike and Freeze Breath. The framed action banner was moved into the upper arena band to keep large bosses visible. Ice trails, Freeze Breath particles, hurt feedback, freeze status, and damage were observed. Temporary trace confirmed banner=True for ICE1 normal and Freeze Breath; all debug trace code was removed. Script compile has no errors; Console retains two unrelated warnings (DissolveChilds.PingPong and ChaosBossIntroController.finished). Play Mode stopped.

- Theo chỉ đạo mới, không xuất EXE và ưu tiên tối ưu. Gỡ áp dụng skin khỏi `PlayerAnimationController`, khóa `ChaosCardSelectHero` còn một MainCharacter và bỏ scene chọn Hero khỏi Build Settings. `Wardrobe`/`Btn_Collection` là hồ sơ MainCharacter cố định; save skin cũ vẫn được đọc nhưng không áp dụng. Chuyển AnimatorOverrideController/clip skin ra khỏi `Resources` sang `Assets/Optional/Player Skin Archive`, tránh tự đóng gói như tài nguyên Resources. Sửa helper Rect; Unity Tundra compile thành công, còn một warning legacy ở `FantasySettingsPROController.audio`. Isolated Campaign QA chạy lại pass: profile/portrait/điều hướng, controller và sprite MainCharacter, hai vòng LV1 qua click thẻ, độ khó, quest khóa chương và claim, shop/gacha/wallet, reward/drop, Mana, shield/heal, các trạng thái và luồng Elsa; QA dùng save tạm và tự dọn. Lượt đầu chỉ sai fixture quest đánh dấu ICE1–ICE3 clear quá sớm; fixture đã sửa, lần chạy sau pass. Mở scene Wardrobe trong Play Mode, xem UI thực tế và xác nhận ảnh MainCharacter, chữ/nút không tràn; sau đó thoát Play Mode. Không build EXE.

- Tiếp tục audit tối ưu: cả sáu scene chiến đấu đều trỏ đúng MainCharacter prefab, không có reference skin thay thế; `Resources` còn hai ScriptableObject (~2.4 KB). Lobby dùng video nền 5.6 MB qua RenderTexture 1280×720; cutscene 47 MB là asset được scene `CutsceneStory` dùng nên giữ nguyên, không giảm độ phân giải/bitrate khi chưa đo chất lượng đầu ra. Đã bỏ `Start`/`Update` rỗng khỏi `RewardWalletConnector`; asset script không được tham chiếu bởi scene/prefab nào. Audit file texture lớn phân biệt được source PNG với texture đã nén trong importer; chưa thay mức hình ảnh khi chưa có profiler/baseline.


## Tối ưu hóa project — 2026-12-10

- Thêm Unity Editor tool Assets/Editor/GameCompletion/ProjectOptimizationAudit.cs và báo cáo PROJECT_OPTIMIZATION_AUDIT.md. Audit metadata-only ghi nhận 20 scene bật, 732 dependency asset được scene build serialize tham chiếu, tổng raw 241.76 MiB (không phải dung lượng build) và Resources 2.35 KiB. Báo cáo được chạy lại sau dọn asset; duplicate lớn chính xác còn lại bằng 0; Console có 0 error và 0 warning tại thời điểm kiểm tra.
- Chuyển hai bản intro MP4 trùng hash SHA256 và một bản PNG trùng không có tham chiếu ra ProjectArchive/UnusedUnityAssetDuplicates/, giữ nguyên file .meta và README phục hồi. PNG bản Background được giữ lại vì AUTOSAVE.unity tham chiếu. Đây giảm asset Unity phải import/quét, không làm giảm dependency runtime/build; bản archive vẫn được bảo toàn.
- Giữ video cutscene 47.01 MiB, video Lobby 5.57 MiB và texture lớn đang được scene dùng. Chưa transcode/giảm texture do chưa có baseline hình ảnh/performance; chưa build EXE theo yêu cầu. Báo cáo audit liệt kê tài nguyên lớn không có static scene ref cần xác minh string-load trước khi cân nhắc.

## 2026-12-10 — Tối ưu idle card và xử lý cảnh báo

- Theo chỉ đạo hiện tại: không tạo executable; tiếp tục ưu tiên ổn định, hiệu năng và giữ một nhân vật Player là MainCharacter.
- `CardAnimator` dừng cập nhật RectTransform sau khi lá bài đã tới vị trí/kích thước đích; thao tác draw/play/discard/đổi slot bật lại theo dõi. Chưa đo bằng Profiler nên chưa ghi nhận mức tăng FPS.
- `IslandUnlockSequence.OnDisable` không gọi `IslandStageManager.Refresh()` trong lúc scene teardown; luồng hoàn tất bình thường vẫn refresh từ `Finish()`.
- Dash của Enemy là hiệu ứng tùy chọn. Khi prefab thiếu rig/target, bỏ qua dash và không phát cảnh báo lặp cho đòn đánh.
- Chạy lại Isolated Campaign QA trên assembly đã refresh: toàn bộ các nhóm test chiến dịch, economy, card/status, gacha, wallet/quest, MainCharacter đều pass; Unity trở về Lobby với Console 0 error / 0 warning. Không còn `Island 0 thieu StageData!` hoặc cảnh báo thiếu dash rig trong run hậu sửa. Lần QA đầu sau chỉnh sửa chạy trước khi Unity compile nên được bỏ qua làm bằng chứng.
- Compile mới thành công; đã đổi serialized field `audio` thành `audioTabButton` trong controller và SettingsScene, giữ nguyên fileID reference, bỏ warning CS0108 và chỉ quét Button khi reference thiếu. `git diff --check` sạch; chỉ có thông báo chuẩn hóa LF/CRLF của Git. Chưa build EXE.

- Profiler baseline trong Unity Editor Play Mode, LV1, Game View 1920×1080 tại scale 0.39x; capture gồm 3.606 frame và frame cuối được chọn. CPU của frame được chọn là 53.89 ms nhưng `EditorLoop` chiếm 95.4% (51.4 ms), nên đây không phải benchmark FPS của bản game. Nhánh `PlayerLoop` là 2.05 ms, trong đó `UpdateScene` 0.66 ms và báo 1.8 KB GC allocation; `ScriptRunBehaviour` trong frame đó khoảng 0.12 ms. Chưa thấy bằng chứng về CPU hotspot gameplay đủ lớn để sửa an toàn; không bật Deep Profile và không build EXE theo yêu cầu. Đã thoát Play Mode về Edit Mode.
- `FantasySettingsManager.ApplyGraphics()` nay chỉ đổi quality, giới hạn FPS, fullscreen/resolution khi thiết lập khác giá trị runtime; trước đó thay FPS hoặc quality vẫn gọi `Screen.SetResolution` lặp lại, có thể gây đổi display mode không cần thiết. Asset Refresh đã chạy, Unity hoàn thành ScriptAssemblies compile và reload; log lượt này không có lỗi C# mới. Chưa chạy QA Play Mode mới.
- Rà load động và lưu trữ có thể phục hồi: project chỉ gọi `Resources.Load` cho `OfficialCardDatabase` và `CardLevelWeights`; không tìm thấy loader Addressables, runtime AssetBundle hoặc tải asset theo đường dẫn trong script. Chuyển sáu ảnh lớn không có serialized GUID reference ra `ProjectArchive/UnreferencedLargeAssets/`, giữ nguyên `.meta`/đường dẫn restore; giảm khoảng 32.9 MiB file Unity phải import/index, không làm giảm kích thước runtime/build. Giữ lại ảnh được AUTOSAVE/Lobby dùng và video + hai scene recovery. Unity đã Asset refresh; báo cáo mới nhất vẫn 20 scenes, 732 build-scene dependencies, 241.76 MiB raw reachable, và list large unreferenced giờ chỉ còn video recovery cùng ảnh AUTOSAVE được bảo toàn.

- Profiler capture cũ của LV1 cho thấy `UpdateScene` có 1.8 KB GC allocation nhưng chưa quy được đến script: Details/Calls chỉ báo callback `LateBehaviourUpdate`. Rà soát code thấy `CurvedTMPText.ComputeSignature()` gọi `AnimationCurve.keys` trong `LateUpdate`; Unity trả về mảng mới mỗi lần truy cập. Đổi sang `curve.length` + indexer `curve[i]`, tái sử dụng signature đã tính, loại bỏ cấp phát mảng này mà vẫn giữ phát hiện thay đổi curve/label. Hai prefab đang dùng script (`Card 3`, `ShopCardItem`) đặt `forceEveryFrame: 0`. Unity refresh đầu tiên bắt lỗi API `GetKey` không tồn tại; sửa sang indexer rồi Tundra compile thành công và Mono reload hoàn tất. Capture LV1 bổ sung khi bật Deep Profile dừng ở 6.856 frame, frame chọn CPU Editor 61,10 ms; frame time chịu overhead Editor/Profiler và không phải benchmark. Dù capture đã thu, cây mẫu vẫn chưa chỉ ra method C#/allocation cụ thể; tối ưu trên chỉ là kết quả code review, chưa xác nhận đóng góp vào 1,8 KB. Thoát Play Mode về Edit Mode. Không chạy test, không build EXE.

## 2026-12-11 — Rà allocation cập nhật mỗi frame

- Đọc lại Unity Editor.log: compile của thay đổi trước tại `ArenaEffects` kết thúc Tundra ExitCode 0, không có lỗi C# mới sau lần reload assembly.
- `ArenaEffects` không còn gọi `GetComponentsInChildren<SpriteRenderer>()` trong `LateUpdate` của cue ICE; giữ trực tiếp renderer được chọn lúc tạo cue. Đây là bỏ scan/mảng mỗi frame theo source review, chưa đo được lượng GC giảm trên runtime capture.
- Source review phát hiện `IslandDistanceEffect.Update()` cũng cấp phát mảng renderer cho từng đảo mỗi frame dù cây sprite cố định. Đã đổi sang cache mảng trong `Awake`, đồng thời bảo vệ trường hợp danh sách đảo chưa được gán. Unity Assets Refresh tạo Tundra ExitCode 0 và Mono assembly reload thành công.
- Chưa chạy QA/test hoặc build EXE. Runtime allocation delta chưa được profile; tiếp tục rà source các vòng Update/LateUpdate trước khi chọn lượt profiling có giá trị.
- Source review Shop cho thấy countdown Legendary Sale render lại hai TMP label 4 lần/giây. Đã giảm poll còn 1Hz và chỉ gán label khi chuỗi thực sự đổi, giữ nguyên mốc sự kiện UTC và đổi trạng thái khi sale mở/đóng. Unity Tundra compile pass, Mono reload hoàn tất. Countdown/đổi trạng thái còn cần kiểm tra trực quan trong Play Mode.
- Thu runtime capture mới ở LV1 Play Mode (frame cuối 7.784): CPU Editor 20,58 ms; EditorLoop 17,76 ms; PlayerLoop 2,32 ms; UpdateScene 0,79 ms và 1,3 KB GC; ScriptRunBehaviour 0,21 ms/1,3 KB. Call tree chỉ truy đến `LateBehaviourUpdate`, không nêu method C#. Không so trực tiếp với capture trước (CPU Editor 53,89 ms, UpdateScene 1,8 KB), vì frame/state/capture khác điều kiện; không suy ra mức tối ưu từ chênh lệch. Capture dừng và Unity về Edit Mode, Hierarchy chỉ có MainCharacter.
- Source review tiếp phát hiện BattleTurnUIController ghi lại ba thuộc tính CanvasGroup cho hand và end-turn trong mọi LateUpdate. Đã đổi setter chỉ ghi các thuộc tính thực sự đổi; đây là giảm native/UI property writes, không phải tối ưu GC. Unity Tundra ExitCode 0 và Mono reload xong; xác minh trực quan chuyển trạng thái hand/end-turn qua nhiều lượt còn mở.

## 2026-12-11 — Allocation call-stack follow-up

- Thu capture ngắn trong LV1 Play Mode với allocation call-stack capture bật. Frame 8.746: CPU Editor 19,72 ms; `EditorLoop` 16,64 ms; `PlayerLoop` khoảng 1,51 ms trong frame được chọn; phần RenderLoop riêng khoảng 16,71 ms. Frame còn cho thấy `UpdateScene` ~1,3 KB GC nhưng capture chưa dẫn tới method C#.
- Sample được chọn nhầm trong Timeline là `Profiler.FlushMemoryCounters` (0,223 ms), nên không coi đó là nguyên nhân cấp phát. Không đưa ra kết luận hiệu năng runtime từ Editor capture này.
- Thêm công cụ Editor để bật/tắt allocation call stacks và đặt tự tắt ở assembly reload để tránh giữ profiler overhead. Unity Asset Refresh hoàn tất Tundra ExitCode 0, Mono reload thành công; hook không có log tắt vì trạng thái đã OFF lúc reload. Unity đã trở về Edit Mode, Hierarchy chỉ có `MainCharacter`; Console sau refresh sạch. Không build EXE.
- Rà Update/LateUpdate tiếp theo thấy `IslandInfoPanel.Update()` luôn nội suy và ghi position/scale/alpha dù bảng đã mở/đóng xong. Đã giới hạn Update vào thời gian morph; set vị trí đóng về zero để giữ hành vi ban đầu vốn tự ghi zero từ frame đầu. Unity 6.3 Tundra compile ExitCode 0, Mono reload thành công; chưa benchmark delta hoặc re-test animation tương tác.
- Tối ưu map idle tiếp: `IslandHoverEffect` dừng cập nhật transform/outline khi hover đã về 0 nhưng vẫn giữ nhịp glow trong lúc hover và ghi chính xác frame fade cuối; `IslandHover` dừng scale/color writes khi hoverAmount ổn định, vẫn kiểm tra chuột mỗi frame. Unity Tundra compile và Mono reload pass; không benchmark hoặc chạy Play Mode hover test.

## 2026-12-12 — Settings UI cleanup

- Đơn giản hóa hàng hành động cuối trang thành đúng ba nút có nhãn rõ: `SAVE ALL`, `SIGN OUT`, `RESET SETTINGS`; bỏ chức năng Apply trùng lặp. Ba nút dùng cùng một nền fantasy không chữ, nhãn TMP tự co và dịch theo ngôn ngữ.
- Save All lưu toàn bộ tùy chọn Audio/Graphics. Reset vẫn đặt mặc định và lưu ngay. Sign Out lưu setting, gọi `LocalPlayerAccount.SignOut()` để ghi hồ sơ trước khi đổi tài khoản, rồi quay về `MENU_GAME`; nút tự khóa khi đang chơi Guest.
- Đổi bảng tiêu đề sang khung chung `SETTINGS`, sửa ngôn ngữ toggle tạo vào Canvas nếu thiếu parent, bổ sung bản dịch các nhãn cài đặt.
- Đã loại khóa `SIGN OUT` trùng trong localization sau khi Console báo exception khởi tạo; kiểm tra lại toàn bộ key đều duy nhất. `Assembly-CSharp.csproj` biên dịch mã nguồn hiện tại thành công, 0 lỗi và một cảnh báo `CS0649` có sẵn ở `RoundManager.rewardRollForEditorQa`. Unity Tundra compile trước đó cũng kết thúc `ExitCode: 0` cho thay đổi Settings cốt lõi.
- Chưa xác nhận trực tiếp bố cục Settings/luồng click trong Play Mode vì thao tác CUA lên Unity bị timeout; dòng duplicate-key còn hiện là entry lịch sử trong Console. Cần kiểm tra lại ở phiên Play mới.

## 2026-12-11 — Combat status HUD và Break

- Thay status strip chữ nhỏ dưới HP bằng hàng badge màu có icon sprite theo nhóm trạng thái, nhãn/bộ đếm và tooltip giải thích từng hiệu ứng. Icon lấy từ sprite sheet UI sẵn có qua `StatusBadgeIconCatalog` trong Resources. Gắn riêng theo HP bar của Player và Enemy, tạo badge theo state thật từ CardEffectManager/PlayerStatusController; không nhân bản trạng thái gameplay.
- Bổ sung Break đang bị thiếu khỏi Enemy HUD. Hiệu ứng phá shield khi áp dụng, tăng 25% sát thương thẻ trực tiếp trong thời hạn, giảm số lượt ở cuối hành động địch; DoT không nhận multiplier. HUD tooltip và bộ đếm dùng đơn vị lượt cho Break. Xóa hàm consume hit cũ không còn khớp với thời hạn.
- Gắn Break 1 lượt vào Earth Curse, giữ 18 HP sát thương trực tiếp và giới hạn damage Boss; cập nhật mô tả trong Generator lẫn `CardData_earth_curse.asset`. Build validator xác nhận scene, stage, catalog 20 thẻ pass. Unity Assets Refresh/compile xong; Console 0 error/0 warning.
- Isolated Campaign QA đi qua map, Gacha x10 gallery, Quest Journal, card drop/thông báo, độ khó và replay reward, sau đó tự thoát Play Mode về Lobby. Ca QA được mở rộng và pass bằng state thật trong ICE1: Earth Curse trừ đúng 18 HP, phá 20 Shield, đặt Break 1; Flame Slash 12 HP gây 15 khi Break, icon sprite của badge được load/đặt vào hàng HUD, và Break về 0 ở cuối hành động địch. Console 0 error/0 warning. Chưa rà vị trí/kích thước badge trực tiếp ở nhiều độ phân giải hoặc tooltip bằng chuột. Không build EXE.

## 2026-12-11 — Card draw feedback

- Reviewed combat audio flow: both player-card hits and enemy damage already route through `BattlePauseView.Impact`; did not add a duplicate hit sound.
- Added Kenney RPG Audio book-flip variants for actual card draws in `DeckManager.DrawCard()`. Playback is quiet, randomized, avoids repeating the same variant consecutively, and attaches to the existing SFX channel so the user's SFX setting governs it. Opening hand setup stays silent.
- Copied only three short clips (39,718 bytes total) plus Kenney's included CC0 license into `Assets/Resources/Audio/KenneyRpgAudio`; added `THIRD_PARTY_ASSETS.md` with source and scope. Remaining project-wide asset provenance is not yet verified.
- Unity import/compile and Campaign Play Mode route checks passed; direct listening and in-match SFX slider verification remain open. No EXE build.
- Unity đã import các OGG và `.meta` sinh tự động; Tundra compile hoàn tất thành công. Campaign QA trong Editor chạy qua các lượt thực chiến ở LV3, ICE1/ICE3 và LV1; log xác nhận rút bài qua `DeckManager.DrawCard`, kết quả thưởng/card drop, Gacha, Quest và Wallet đều pass; QA kết thúc ở Lobby/Edit Mode. Console runtime hiển thị 0 error và 0 warning. Đây xác nhận đường gọi rút bài không lỗi, nhưng chưa xác nhận bằng nghe trực tiếp hoặc thay slider SFX trong trận.
- Deep card/audio review found `CardData.audioClip` was never consumed and all 20 generated cards had a null audio clip. Routed assigned card clips through `BattlePauseView.PlayCardSound()` (SFX channel) at cinematic start, and assigned the existing CC0 sword-slash whoosh to Flame Slash and Duo Slash. `OfficialCardGenerator` now preserves this mapping when regenerating the 20-card catalog. License/source recorded in `THIRD_PARTY_ASSETS.md`.

## 2026-12-11 — Official card catalog validation

- Expanded `Validate Playable Build` to check the official card database and generated asset count, the five-element distribution (four cards per element), card IDs/metadata, mana bounds, artwork/VFX references, multi-hit/shield/heal/projectile/status semantics, and one-time Metal battle use.
- Ran `Chaos Card > Game Completion > Validate Playable Build` in the open Unity 6.3 Editor after script refresh. Result: `[LUNA] Build scene paths, stages and official card catalog passed validation.` Console showed 0 warnings and 0 errors. This is editor configuration validation only; no executable was built.
- Full card-by-card gameplay balance and cinematic review remain open.
- Tightened card validation again to reject the legacy unsupported effect and require positive effect durations/values for status, regeneration, health reduction and multi-hit cards. Re-ran the Unity menu validator successfully after refresh.
- Re-ran the isolated Campaign Play Mode QA after that change. It exercised LV3/ICE1 combat, LV1 reward/stars, difficulty scaling/map preview, Quest Journal, and economy replay; it automatically returned to Lobby/Edit Mode. Console: 0 warnings, 0 errors. No EXE build.

## 2026-12-12 — Account sign-out correction

- Corrected the playtest interpretation: the requested menu control is account sign-out, not application exit. Removed the added Exit Game button/method and added a top-right SIGN OUT control beside ACCOUNT. It appears only for a signed-in local account; clicking it signs out and returns to guest/menu state. The account dialog's existing Sign Out button remains available.
- Unity Tundra compile succeeded and a refreshed Windows x64 Development QA build completed: `Builds/Windows-QA/20261211-172957-814/LUNA.exe` (856,704,914 bytes including data). Standalone sign-in/sign-out UI was not manually exercised in this pass.

- Final account sign-out build output was refreshed to `Builds/Windows-QA/20261211-172957-814/LUNA.exe` after initializing the conditional button state at menu startup.

## 2026-12-18 — Build scene references and save schema audit

- Rà `EditorBuildSettings.asset`: tìm thấy 7 scene path cũ bị mất nhưng đều đang disabled. Đã gỡ đúng 7 entry, giữ lại 22 scene hợp lệ, 21 enabled; kiểm tra đường dẫn xác nhận không còn entry lỗi. `LunaBuildValidation` trước đó chỉ kiểm tra scene enabled nên báo pass sai khi còn disabled path hỏng; đã sửa validator để chặn mọi missing scene và thêm menu dọn entry lỗi mà không đổi enabled state scene còn dùng.
- Unity đang nhập thư viện VFX lớn khi kiểm tra menu Editor; chưa thể xác nhận validator mới đã được Unity reload hoặc chạy lại trong Editor. Không build EXE.
- Đọc ROM và canonical account save: `_SaveData` chưa có version/migration dù ROM yêu cầu. Thêm schema version 1, migration cho save cũ không version, normalize các list và giữ nguyên tiến trình/sao; sao được clamp 0–3. Save version tương lai bị chặn ghi để tránh làm mất dữ liệu mới. `dotnet build Assembly-CSharp.csproj --no-restore` pass 0 lỗi, 23 warning (22 từ JSON importer VFX mới thêm, 1 warning QA field hiện có); còn chờ Unity script reload và QA file migration/recovery.
- Theo ảnh Settings được gửi, trang Audio còn tạo thêm ô “Mute all” dù đã có Master slider và nút Music ON/OFF. Đã gỡ checkbox trùng; Master vẫn điều khiển mọi kênh, còn công tắc Music chỉ bật/tắt nhạc. Bổ sung nhãn Audio/Display/Music/Fullscreen/Back, màu phân biệt tab đang mở, dòng giải thích áp dụng tức thì, phản hồi “SAVED” sau Save All, và bản dịch cho nhãn mới. Giữ đúng ba hành động Save All, Sign Out, Reset Settings; reset vẫn lưu mặc định ngay. Runtime + Editor .NET compile pass; Unity đang nhập VFX nên còn chờ xem trực tiếp.
- Bổ sung vào account smoke QA các ca đọc save chưa version, giữ nguyên wallet/campaign khi migration, phục hồi `.bak` sau khi file chính hỏng, và từ chối ghi vào schema tương lai. Ca đã compile cùng runtime/editor assembly nhưng chưa được Unity chạy; các cảnh báo log cố ý của file hỏng và thao tác bảo vệ cần được đánh giá trong kết quả QA.
- Build Settings hiện có 21 scene bật, trong khi `PROJECT_OPTIMIZATION_AUDIT.md` vẫn ghi 20 scene/732 dependency từ lượt audit cũ. Đánh dấu báo cáo tối ưu là cần tạo lại sau khi Unity hoàn tất import, không dùng số liệu cũ làm trạng thái hiện tại.
- Tích hợp hai prefab CC0 từ PVFX Foundry 1.4 vào gameplay thay vì chỉ giữ trong thư mục: Stone Shield chuyển sang Emerald Shielded Orbit lặp đến khi shield vỡ; Minor Heal dùng Lotus Bloom nature animation 1.12s (thời lượng CardData 1.35s, scale 1.05, offset +0.9Y). Generator cập nhật hai card sau mỗi lần chạy và playable-build validator kiểm tra binding/lifetime. Bản `CardData` đã đồng bộ; C# compile pass. Play Mode/visual QA chưa chạy vì Unity import asset vẫn hoạt động.
- Nâng playable-build validator để kiểm tra SettingsScene preview: manager/controller và nav references, Audio hiện mặc định, Display không chồng lên, không còn Mute All, đúng một Save All/Sign Out/Reset và không có Apply. Đồng thời validator đòi hỏi Animator/SpriteRenderer và clip loop/lifetime phù hợp cho hai VFX hỗ trợ. Editor C# compile pass; chưa chạy validator Unity sau import.
- Kiểm tra process Unity 28428 hai lần trong khoảng chờ: process vẫn Responding, CPU time tăng từ 2876s lên 2909s trong 20s, memory ~951 MiB; `Editor.log` vẫn đứng ở 1:39:57 SA. Unity đang hoạt động nhưng backlog import chưa kết thúc, vì vậy chưa chạy menu Editor hoặc Play Mode QA.
- Quét `EnglishToVietnamese` sau khi thêm nhãn Settings phát hiện khóa AUDIO bị lặp. Đã bỏ bản trùng; quét lại toàn bộ dictionary còn 247 key, 0 duplicate; runtime compile 0 error (23 warning từ importer mới), Editor compile 0 warning.
- Kiểm tra serialized `SettingsScene.unity`: đúng 1 SAVE ALL, 1 SIGN OUT, 1 RESET SETTINGS; không còn nhãn APPLY hay MUTE ALL; SettingsController giữ reference tới ba action cùng Audio/Display/Music/Fullscreen/Back. Đây là bằng chứng YAML tĩnh; kiểm tra Play Mode/visual sau khi Unity reload còn mở.
- Bảo toàn preference cũ khi bỏ Mute All: nếu người chơi đã lưu `Mute=1`, migrate một lần sang Master=0 rồi xóa flag cũ. Như vậy cập nhật game không tự bật âm thanh lại cho người từng mute. Compile/QA còn chờ Unity.
- So sánh cả path và GUID cho 22 Build Settings scene entries với `.meta` hiện tại: 21 enabled, 0 missing/mismatch. `LunaBuildValidation` nay cũng kiểm tra scene GUID trùng asset path, tránh report pass nếu entry trỏ nhầm identity.
- Rà gameplay VFX thẻ tấn công tầm xa: Rock Throw trước đó dùng ảnh lá bài làm viên đạn rồi kết thúc bằng hiệu ứng sét. Đổi VFX trúng đích sang `VFX_Impacts_CraterImpact`, scale 1.35, giữ 1.3 giây; `OfficialCardGenerator` gán lại khi tái tạo card và validator bắt buộc prefab/target Enemy/clip đầy đủ. Đã cập nhật asset card hiện tại; Editor .NET build pass, `git diff --check` sạch. Chưa thấy trực tiếp trong Unity vì Editor còn backlog import.
- Tiếp tục rà 20 thẻ: Fireball vốn đã có projectile chuyên dụng nhưng hiệu ứng kết thúc lại là slash lửa cỡ 7x. Đổi sang `VFX_Fire_FireballImpact` scale 1.25/lifetime 1.1s; giữ projectile đang có, thêm gán generator và validator để xác nhận projectile/impact/clip/target Enemy. Runtime và Editor .NET build đều pass; Unity chưa reload/import xong để xác nhận visuals thực tế.
- Rà lại UX Settings sau khi đổi ba hành động: Sign Out gọi lưu thiết lập trước, đăng xuất tài khoản hiện tại và quay về MENU_GAME; nút tự khóa nếu chưa có tài khoản. Reset vẫn đặt mặc định và lưu ngay; Save All có phản hồi SAVED. Phát hiện title `SETTINGS` chưa đổi ngôn ngữ cùng các nhãn khác; đã đồng bộ title khi người chơi đổi English/Vietnamese. Runtime/Editor compile pass; cần chụp và kiểm tra layout thực tế sau khi Unity xong import.

## 2026-12-18 — Visual QA hiệu ứng hỗ trợ

- Chạy isolated Campaign QA trong Unity 6.3: đi qua battle/stars/rewards, ICE1–ICE3, Gacha x1/x10 và gallery, Quest Journal/claim, Wallet exchange và test storefront, Shop, card drop, difficulty replay; ca kết thúc tự động về ChaosCardLobbyScene/Edit Mode.
- Tạo checkpoint chỉ dành cho Editor QA để chụp hiệu ứng đang chạy. Xem trực tiếp Stone Shield: vòng Emerald xanh quanh MainCharacter, thông báo +35 SHIELD và hạt phép; xem Minor Heal: +10 cùng luồng sáng/aura xanh khi HP được hồi. Cả hai effect chạy cùng thao tác thẻ và phản hồi gameplay, không chỉ hiện prefab trong Inspector.
- Sau khi quan sát xong, gỡ checkpoint tạm để QA tự chạy liền mạch. `dotnet build Assembly-CSharp-Editor.csproj --no-restore` sau khi gỡ: 0 warning, 0 error; `git diff --check` sạch ngoài thông báo line-ending của các file hiện có.
- Unity Console ở cuối lượt isolated QA hiển thị 0 error/0 warning. Không build EXE. Còn mở: các test đã pass không thay thế playtest từng lá/độ phân giải, nghe audio, test sign-out với tài khoản đăng nhập, profiler và release QA hồ sơ sạch.

## 2026-12-18 — Validator và kiểm tra profile cô lập

- Chạy `Chaos Card > Game Completion > Validate Playable Build` trong Unity 6.3 sau các sửa đổi mới nhất. Kết quả: `[LUNA] Build scene paths, stages and official card catalog passed validation.` Console lúc này 0 lỗi/0 cảnh báo.
- Chạy `Test Local Account Saves`: pass profile Guest và 2 account tách biệt, đăng ký/đăng nhập/sai mật khẩu/trùng tên, difficulty/deck/progress/wallet riêng, claim một lần, exchange/test Gem và credential hash/salt. Cùng lượt test: migrate legacy save, phục hồi `.bak` sau JSON hỏng, chặn save schema 99 khỏi ghi đè schema 1.
- Smoke test dùng `Application.temporaryCachePath/luna-account-qa-*` và `finally` khôi phục account ID/name hiện tại, reload profile ban đầu, rồi xóa fixture. Unity Console ghi 4 warning có chủ đích do test JSON hỏng/recovery và schema mới; smoke test kết thúc bằng pass. Không có thao tác sign-in/out lên tài khoản cá nhân.
- Editor project compile 0 warning/0 error sau khi bỏ pause checkpoint VFX; không build EXE. UI sign-out với profile đã đăng nhập và cloud backend vẫn còn trong checklist.

- Rà lại SettingsScene trong Unity Play Mode ở 1920×1080: xác nhận tiêu đề SETTINGS được dựng đúng khi chạy, Save All / Sign Out / Reset nằm một hàng và Reset không còn xuống dòng. Loại nút Fullscreen shortcut trùng chức năng ở thanh bên; Fullscreen vẫn có trong tab Display. Cập nhật cả scene lẫn controller; `dotnet build Assembly-CSharp.csproj --no-restore` qua 0 lỗi/23 cảnh báo VFX importer và QA đã có, `git diff --check` sạch. Chưa bấm Reset để bảo toàn tùy chọn hiện có; Sign Out chưa thử vì phiên Guest.

- Audit click listener của nút X phát hiện component SceneTransition cũ trỏ TutorialScene (không tồn tại trong Build Settings) và chạy song song với `settings.Back()`. Đã gỡ component cùng persistent listener; Close chỉ còn điều khiển Back qua Settings controller. Mở rộng `Validate Playable Build` để chặn lại SceneTransition stale và shortcut Fullscreen trùng; sau refresh chạy validator trực tiếp trong Unity: `[LUNA] Build scene paths, stages and official card catalog passed validation.` Editor compile 0 warning/0 error. Quét scene/prefab xác nhận không còn reference SceneTransition serialized khác. Không bấm Close/Reset/Sign Out để tránh ghi thiết lập hoặc đổi phiên tài khoản.

## 2026-12-18 — Combat UI locale and campaign regression

- Status badge rows now refresh when the saved UI language changes; English IDs remain stable internally while abbreviations and tooltips redraw using the selected locale.
- HP shield readouts now localize the Shield label through the shared English/Vietnamese dictionary.
- Unity Assets Refresh/compile completed. Runtime dotnet build succeeded with 0 errors and 23 existing importer/QA-field warnings; Editor compilation succeeded with 0 warnings/0 errors.
- Re-ran Isolated Campaign QA in Unity. Console showed passes for the status-effect suite, Stone Shield/Minor Heal card clicks and VFX, Earth Curse Break, ICE3 campaign victory/reward, Gacha, starter inventory, real LV1 card clicks and unlock, difficulty scaling, Quest Journal, wallet/test Gem, card-drop notification and replay economy. The run returned to Lobby/Edit Mode with 0 Console warnings/errors. No executable build.
- Remaining localization QA: inspect combat popups/telegraphs in both languages and verify Vietnamese font/layout; current QA run used the saved English profile.

- Post-regression Validate Playable Build passed in Unity 6.3: build scene paths, stages and official card catalog. Console remained at 0 warnings/0 errors; no EXE build.

## 2026-12-18 — Complete Weak status support from ROM

- ROM audit found StatusEffectType.Weak was declared but had no runtime behavior or HUD representation.
- Implemented configurable 25% enemy attack damage reduction while Weak is active; authored status duration refreshes, counts down once per enemy action, and resets when the enemy changes or dies.
- Added Weak to the enemy status badge row, status icon catalog, English/Vietnamese label and bilingual tooltip.
- Extended isolated Campaign QA with checks for reduced incoming attack damage, two-action duration, expiry back to baseline damage, and a visible icon badge.
- First QA pass exposed a duplicate case-insensitive WEAK translation key; removed the duplicate and reran. Final Campaign QA passed and returned to Lobby/Edit Mode with 0 warnings/0 errors. Validate Playable Build also passed for build scenes, stages and official cards. Runtime/editor .NET builds succeeded (runtime 0 errors/23 existing warnings, Editor 0 errors/0 warnings). No EXE build.


## 2026-12-18 — Official card effect coverage

- Bổ sung Campaign QA bằng `CardData` chính thức cho Rock Throw (damage), Burning Magic (damage + Burn), Greater Heal, Regeneration theo lượt, Immortality lethal protection, Lisa revive, Kuriana skill lock và cả ba hit của Nala.
- Unity Editor log xác nhận `[LUNA Campaign QA] Passed Rock Throw, Burning Magic, Greater Heal, Regeneration, Immortality, Lisa, Kuriana and all three Nala hits through their official CardData effects.`
- Chạy lại `Validate Playable Build`: log xác nhận build scene paths, six stages và official card catalog passed. Unity Console không có error/warning sau campaign QA. Không build EXE.
- Giới hạn còn lại: suite thực thi API/card effect; chưa click-test toàn bộ 20 lá qua HUD và chưa chơi đủ sáu đảo bằng thao tác thủ công.


## 2026-12-18 — Duo Slash click-path damage assertion

- Thay kiểm tra yếu “có gây damage” bằng assertion yêu cầu đúng hai hit authored (16 × 2), đủ 32 damage trên Slime 35 HP, trả bài vào discard. Bài test đi qua UI click thực tế và vẫn xác nhận mana/VFX ở cùng luồng.
- Chạy lại Isolated Campaign QA trên Unity: toàn bộ hành trình campaign, LV3 victory/reward, shop, Gacha, quest, wallet, card drop, replay reward hoàn tất và tự quay về Lobby. Console 0 warning/0 error. `dotnet build Assembly-CSharp-Editor.csproj --no-restore` pass 0 warning/0 error. Không build EXE.
- Coverage được nâng lên cho một lá nữa qua click UI; chưa bao phủ end-to-end toàn bộ 20 lá.


## 2026-12-18 — Earth Binding Root duration QA

- Thêm `EnemyRootTurns` read-only cho controller và assert trên FrostMedusa: Earth Binding vừa gây damage authored, vừa áp Root đúng thời lượng từ CardData, Root về 0 sau một enemy action.
- Editor Runtime/Editor C# build thành công (Runtime 0 error, 23 warning CS0649 importer/QA fixture; Editor 0 error). Unity Assets Refresh và compile hoàn tất; Isolated Campaign QA chạy lại, vượt qua kiểm tra trạng thái/thẻ chính thức, tiếp tục ICE3 reward, Gacha, quest, wallet và replay, tự quay về Lobby. Console 0 warning/0 error. Không build EXE.


## 2026-12-18 — One-shot Stun Cleanse window

- ROM turn-rule audit exposed an indefinite grace edge case: when Stun Cleanse was held, End Turn repeatedly bypassed Stun consumption even if the player never clicked Cleanse. Added a one-shot grace flag when Stun is first applied. A held Cleanse permits exactly one player turn; using Cleanse clears Stun and grace, while leaving it unused consumes Stun on the following skipped turn. Freeze still skips normally, including when Freeze and Stun are combined.
- Extended Campaign QA to assert the grace appears once, cannot be consumed twice, and the unused Stun is consumed as a skipped turn; the same campaign case already clicks the actual Stun Cleanse card while Stunned. Unity Isolated Campaign QA ran through the status check, ICE1, shop/Gacha, LV1 replay, difficulty, quests and wallet, returned to Lobby/Edit Mode, and showed 0 Console warnings/errors. `dotnet build Assembly-CSharp-Editor.csproj --no-restore` passed; a parallel runtime build first hit a temporary DLL file lock, then sequential `dotnet build Assembly-CSharp.csproj --no-restore` passed with 0 warnings/errors. No EXE build.

## 2026-12-18 — Time Stop card-click regression

- Extended Isolated Campaign QA to use the real Time Stop card through the card UI flow, then verify one enemy action was skipped by unchanged player HP, Mana was paid once, the card remained in the deck cycle, and the fresh player turn unlocked its action. This exposed the reported lost-turn bug: Time Stop immediately completed the enemy turn before `OneCardTurnController` had entered `EnemyTurn`, leaving its one-action limit set and emitting a false warning. The controller now recognizes the immediate PlayerTurn return and resets the action limit; Campaign QA waits for and asserts the fresh action is available. Full Unity Campaign QA passed through Gacha, victory/rewards, quests, wallet, LV1 replay and returned to Lobby/Edit Mode. Latest Console counters: 0 errors, 0 warnings. Runtime C# build: 0 errors, 23 existing CS0649 importer/QA fixture warnings; Editor C# build: 0 errors, 0 warnings. No EXE build.


## 2026-12-18 — Settings visual review and editor restore

- Mở SettingsScene trong Play Mode, kiểm tra Audio/Display ở 1920×1080 và các tỉ lệ 1280×720, 16:10. Nhãn và các nút chính không bị cắt/chồng lấn; thử đổi English/Vietnamese rồi trả ngôn ngữ ban đầu. Không bấm Reset hoặc Sign Out, không đổi cấu hình màn hình.
- Dừng Play Mode và trả Unity về `ChaosCardLobbyScene`; `git diff --check` sạch (chỉ còn thông báo chuẩn hóa LF/CRLF ở ba file đã sửa từ trước).

## 2026-12-18 — Reset settings and local account smoke test

- In SettingsScene Play Mode, clicked Reset and verified Master 100%, Music/SFX 80%, Music ON, PC quality, 60 FPS, 1920×1080, windowed. Restored the exact pre-test PlayerPrefs values (Master 84%, Music/SFX 100%, Music OFF, Mobile quality, 60 FPS, 1920×1080, windowed) after leaving Play Mode, then reopened ChaosCardLobbyScene in Edit Mode.
- Ran `Chaos Card > Game Completion > Test Local Account Saves` (Ctrl+Shift+F8). Unity Console: `[LUNA] Local account smoke test passed: isolated wallet exchanges, test Gem purchases, quest claims and account authentication.` The actual Settings Sign Out UI flow was verified in the follow-up below.

## 2026-12-18 — Settings Sign Out UI verification

- Opened the lobby Settings from Unity Play Mode while signed into a temporary local QA profile, clicked the real `SIGN OUT` button, and observed the scene transition to `MENU_GAME` with the profile chooser open. This closes the previous UI verification gap; Settings controls confirmed are `SAVE ALL`, `SIGN OUT`, and `RESET`.
- The temporary account JSON remains under LocalLow: the host rejected the cleanup command. Its account-specific save file existed before this UI test and was preserved to avoid deleting player data. The game session is signed out.
- The first Play Mode sign-out exposed `Cannot play a disabled audio source` from `ButtonClickSound`. Added an `AudioSource.isActiveAndEnabled` guard in `Assets/Scripts/ButtonClickSound.cs`; runtime project build passes (0 errors, 23 existing importer/QA warnings). After Unity Refresh and a fresh Play Mode domain, closed the same profile UI; Console showed 0 warnings and 0 errors (only the known H.264 timestamp info). One missing-script warning appeared during the intermediate Refresh but did not recur in the fresh session; no scene/prefab was changed based on that transient log.

## 2026-12-18 — Build-scene missing-script validation

- Extended `Validate Playable Build` to inspect every enabled Build Settings scene for missing `MonoBehaviour` components and report the scene and full GameObject hierarchy. This addresses the ROM's explicit Editor-tool requirement and provides actionable output rather than guessing from raw Unity GUIDs.
- `dotnet build Assembly-CSharp-Editor.csproj --no-restore` passed with 0 warnings/errors. Ran `Chaos Card > Game Completion > Validate Playable Build` in Unity 6.3; Console reported `[LUNA] Build scene paths, stages and official card catalog passed validation.` The new check covers build scenes only; independent prefab assets remain unscanned.

## 2026-12-18 — Settings navigation cleanup
- Rà SettingsScene ở Edit Mode và Play Mode, thử chuyển Audio ↔ Display. Ba thao tác chính vẫn là Save All, Sign Out và Reset; Reset defaults tiếp tục giữ nguyên hành vi đã kiểm chứng trước đó.
- Phát hiện một nút X vẫn hiện cạnh rail dù controller đã ẩn shortcut Fullscreen khác: scene có hai GameObject tên `Fullscreen`, và reference cũ trỏ nhầm object đã tắt. Bỏ reference shortcut khỏi controller, tắt shortcut đang hiện trong scene, đồng thời ẩn nút `Close` trùng chức năng với Back.
- Mở rộng `Validate Playable Build` để báo lỗi nếu shortcut Fullscreen hoặc Close trùng Back bật lại. Sau scene reload, Play Mode chỉ còn Display, Audio/Music và Back; tab Display hiện Resolution, Quality, Fullscreen và FPS. Unity validator pass: `[LUNA] Build scene paths, stages and official card catalog passed validation.`
- `dotnet build Assembly-CSharp.csproj --no-restore` pass 0 errors (23 CS0649 warnings có sẵn trong VFX importer/QA fixture); `Assembly-CSharp-Editor.csproj` pass 0 warnings/0 errors ở lượt tuần tự. Một lượt build runtime/editor đồng thời bị khóa output `Assembly-CSharp.dll`; chạy lại Editor build tuần tự đã pass.
- Đồng bộ text serialized của nút Reset thành `RESET` (không còn xuống dòng trong Edit Mode) và cập nhật validator để đòi đúng nhãn này. Unity reimport xong, `Validate Playable Build` pass lần cuối; Console: 0 error / 0 warning.

## 2026-12-18 — Healing card UI click regression

- Extended the real Unity card-click QA for Greater Heal and Regeneration. It now verifies Mana payment, discard, authored feedback/VFX, actual healing and Regeneration duration across an enemy action; Time Stop isolates the Greater Heal observation from enemy damage.
- Unity Editor log confirms: `[LUNA Campaign QA] Passed Greater Heal and Regeneration through real card clicks, Mana, discard, VFX, healing and duration.` The full isolated run continued through combat/status, ICE3 victory and rewards, shop/Gacha/quests/wallet, drop notification and economy replay, then returned to the Lobby. Unity Console ended at 0 errors and 0 warnings. `dotnet build Assembly-CSharp-Editor.csproj --no-restore -v:minimal` passed with 0 warnings/errors. Playable-build validator also reports scene paths, stages and official card catalog passed.
- Immortality remains covered by the official CardData effect/lethal-protection QA, but not by a real HUD card-click assertion; attempts were timing-sensitive around its automatic enemy turn. No EXE build.

## 2026-12-18 — Combat popup localization and Settings validator scope

- Routed combat popups through the EN/VI localization service, including dynamic block amounts and revive HP; QA checks now compare against the active locale and assert bidirectional translations for combat strings.
- A first Unity QA run exposed that the new `IMMORTAL` key collided case-insensitively with the existing `Immortal` badge key. Removed the duplicate and kept the existing translation. The subsequent Isolated Campaign QA completed through ICE1, Gacha, quests, wallet, reward drop and economy replay, returning to Lobby without warnings/errors.
- `Validate Playable Build` then exposed a validator false positive: `GameObject.Find("Close")` searched the open Lobby scene instead of the Settings preview scene. Scoped the check to objects belonging to SettingsScene. Reran the Unity validator; scene paths, stages and official card catalog passed. Editor C# build passed (0 errors; Runtime reports 23 existing CS0649 fields in VFX importer/QA fixture). No EXE build.
- Remaining localization work: review status badges, telegraph text and popup fit visually in both languages and across resolutions.

## 2026-12-18 — Battle hand layout and Pause QA

- Trực tiếp kiểm tra Game View LV1 ở Full HD và phát hiện nội dung lá bài bị cắt ở đáy. Thử các offset đã cho thấy `-600` làm thẻ lọt khỏi khung, `-530/-490` còn cụt mô tả; chốt `HandContainer` ở `y=-420` đồng nhất cho LV1–LV3 và ICE1–ICE3. Game View sau chỉnh xác nhận đủ tiêu đề, description và khung dưới trong vùng nhìn 1920×1080.
- Mở rộng `Validate Playable Build` để kiểm tra mỗi arena có đúng một `HandContainer` và offset nằm trong vùng bố cục đã nghiệm thu. Pause QA kiểm tra biên RectTransform các lá đang hoạt động; bỏ qua assertion biên khi chưa spawn lá trong khung QA để tránh false positive.
- `dotnet build Assembly-CSharp-Editor.csproj --no-restore -v:minimal`: 0 warning/0 error. Unity `Run Pause QA` hoàn tất và báo Passed all six arenas; `Validate Playable Build` báo scene paths, stages, official card catalog passed. Console tại kết quả cuối: 0 error/0 warning. Không build EXE.
- Settings hiện có duy nhất hàng thao tác Save All / Sign Out / Reset; giữ nguyên chức năng Reset. Play Mode đã xác minh Reset defaults và UI Sign Out với profile tạm ở các lượt trước. Chưa có dịch vụ cloud/backend để đồng bộ đa thiết bị.
- Còn mở trong toàn dự án: full click-playtest 20 card, trải nghiệm đủ sáu đảo nhiều lần, profile GPU/memory/runtime, review EN/VI ở nhiều độ phân giải, nghe âm thanh thực tế, backend đa thiết bị và release QA trên build sạch.

## 2026-12-18 — Earth Binding real click path

- Extended the isolated Campaign QA to click Earth Binding through the actual hand UI and assert authored damage (including active Break), Mana, discard, VFX, melee Root and the visible pull.
- The first click-path pass exposed two real cinematic issues: the melee attack moved the player into the target before the pull, and the attack branch never invoked `PullBoundEnemy`. Updated `PlayerCardCinematic` so Earth Binding preserves range, resolves its effect, then visibly pulls the target. Cleared leftover Poison/Burn only in the isolated QA fixture so turn-end DoT cannot contaminate the card-damage measurement.
- Unity Editor log now confirms: `Passed Earth Binding through the real hand click: exact effective damage, Mana, discard, pull, Root and VFX.` The same full Campaign QA continued through ICE3 awakening/victory rewards, Shop, Gacha, quests, Legendary Sale, card-drop notification, and economy replay. Runtime/editor C# compile has 0 errors; `dotnet build Assembly-CSharp-Editor.csproj --no-restore -v:q` reports 23 CS0649 warnings from existing VFX importer and QA fixture fields. No EXE build.
- Remaining top-level work is unchanged: extend real UI click coverage beyond the current subset of 20 cards; play through all six islands more extensively; review localized layouts/audio/resolutions; gather runtime GPU/memory/frame timings; and document a release pass.

## 2026-12-18 — Purification real card-click coverage

- Added a real battle-hand click regression for Purification. QA seeds both Player Poison and Burn, clicks the official card, and checks both statuses are removed, Mana is paid once, the card reaches discard, and its configured VFX appears.
- The first run exposed a QA timing race at the next player turn: the Editor tick observed PlayerTurn before `OneCardTurnController.Update()` reopened the action. The scenario now waits for `CanClickCardThisTurn()` before injecting its card click.
- Full isolated Campaign QA completed and restored the Editor to Lobby/Edit Mode. The Unity Console showed 0 errors and 0 warnings; Editor C# build passed with 0 warnings/errors. `Editor.log` confirms the Purification click assertion passed and the campaign/rewards/economy replay completed. No EXE build.
- Continue broadening click-path coverage for the remaining official cards; direct CardData effects are not equivalent to tests of card selection, animation routing, turn closure, HUD feedback and deck flow.

## 2026-12-18 — Immunity real click path and isolated deck fixture

- Added an actual battle-hand click regression for Immunity: it checks the authored duration after a completed enemy action, blocks Poison and Stun, and verifies Mana, discard and VFX. Reordered the click sequence before Purification/Earth Curse and restores player HP in the fixture so ICE Freeze Breath/RNG cannot prevent the click.
- Fixed two QA-only timing/deck issues exposed by the real click: wait for the next PlayerTurn before asserting duration expiry, and verify Mana/discard at the start of EnemyTurn before the small test deck can reshuffle that card. `SetSupportCardInHand` now removes any injected duplicate from the live piles before placing it in hand.
- Unity `Editor.log` confirms pass markers for Immunity, Purification, Earth Curse and Earth Binding through hand clicks; the same refreshed full Campaign QA continued through ICE3 victory/rewards, Quest Journal, Legendary Sale, Wallet and the 52-Coin/0-Gem replay, returning to Lobby/Edit Mode. `dotnet build Assembly-CSharp-Editor.csproj --no-restore -v:q` passed with 0 warnings/errors. No EXE build.
- Remaining project-wide work: click-test the other official cards, play all six islands end to end under varied decks/difficulties, finish multi-resolution EN/VI and audio review, measure runtime GPU/memory/frame time, and complete clean-profile release QA.

## 2026-12-18 — Immortality real card-click protection

- Extended Campaign Play Mode QA to click the official Immortality card through the hand UI, confirm its duration and configured VFX, check Mana/discard at EnemyTurn start, then apply a lethal incoming hit and assert the player remains alive at 1 HP with the IMMORTAL popup.
- Unity 6.3 script refresh compiled the updated QA before execution. Refreshed full Isolated Campaign QA logged `Passed Immortality through real card click, Mana, discard, VFX and lethal-hit prevention.` The run continued through remaining combat/status/card, ICE3 victory rewards, Gacha, Quest Journal, Shop/Wallet and economy replay, then returned to ChaosCardLobbyScene in Edit Mode. Final Console counters showed 0 errors and 0 warnings. Editor C# build passed with 0 warnings/errors; no EXE was built.
- Remaining: real click-path coverage for the other official cards, longer campaign playthroughs across all six islands, localization/audio/resolution review, runtime GPU/memory profiling and clean-profile release QA.

## 2026-12-18 — Summon Lisa one-time revive click path

- Extended the same real-hand QA to Summon Lisa. The first assertion correctly exposed a test expectation mistake: `oneTimeUse` cards are put into `exhaustedCards`, not the normal discard pile. The game implementation was correct; QA now asserts Mana charge and Exhausted disposition separately.
- Unity 6.3 refreshed the Editor script and the updated full Campaign QA logged `Passed Immortality through real card click...` and `Passed Summon Lisa through real card click, Mana, discard, VFX and one-time revive.` The latter verifies the lethal hit revives at the authored 35% Max HP and consumes the one-time revive. Full suite continued to Quest Journal/Wallet/economy replay and returned to Lobby/Edit Mode. Latest Console: 0 errors, 0 warnings; Editor C# build: 0 warnings/errors. Historical failed QA entries remain in Editor.log from earlier attempts; the final refreshed run logged both pass markers. No EXE build.
- Remaining card click paths and release-quality work remain open; see the sections above.

## 2026-12-18 — Summon Mephiles real battle click regression

- Added and ran a real hand-click Campaign QA flow for Summon Mephiles. Verified its Mana payment, one-time Exhausted disposition, authored VFX, and one physical hit being blocked with a GUARD response.
- Unity Editor log confirms the Mephiles marker and the complete isolated campaign suite: six-island flow/ICE3 awakening and rewards, starter battle, difficulty, card effects, quests, sale, wallet, drop notification and economy replay. Unity returned to Lobby/Edit Mode; the current Console showed 0 errors and 0 warnings. Editor C# compile is checked below; no EXE was built.
- Follow-up: ran `Chaos Card > Game Completion > Validate Playable Build` in Unity 6.3. Console confirmed build scene paths, stages and official card catalog passed validation; counters remained 0 errors / 0 warnings. Unity remained in Lobby/Edit Mode.

## 2026-12-18 — Rock Throw and Burning Magic click-path QA

- Extended Campaign QA from direct CardData execution to real hand clicks for Rock Throw and Burning Magic. Assertions cover authored damage, one Mana charge, discard disposition, configured VFX and Burn duration.
- The first attempt found two fixture problems, not runtime game failures: a click was attempted before the one-card action gate reset, and the long prior combat left the player at lethal HP while the enemy kept taking actions. The fixture now waits for `CanClickCardThisTurn()`, restores HP and grants a long test-only Immortality window before these two isolated card checks.
- Refreshed Unity 6.3 and ran the complete Isolated Campaign QA. Latest log marker: `Passed Rock Throw and Burning Magic through real hand clicks: damage, Mana, discard, VFX and Burn duration.` The same final run completed campaign/ICE3, shop/Gacha, LV1 battle, difficulty, quests, wallet, card-drop and economy-replay markers and returned to Lobby/Edit Mode. Editor compile passed 0 warnings/0 errors. No EXE built.

## 2026-12-18 — Metal summon real hand-click QA

- Extended Campaign QA to select Summon Kuriana and Summon Nala through the actual battle hand UI. Kuriana asserts one-time Exhausted disposition, Mana charge, configured VFX and that its skill lock persists through the enemy action. Nala asserts all three hits are absorbed by the target shield, HP remains unchanged, Mana is paid, the one-time card is Exhausted and its VFX appears.
- Unity Editor.log confirms `Passed Summon Kuriana and Summon Nala through real hand clicks: skill lock, three hits, Mana, Exhausted disposition and VFX.` The refreshed full suite continued through status/card regressions, ICE3 campaign victory and rewards, Shop, Gacha, quests, wallet, card-drop and economy replay, returning to ChaosCardLobbyScene. The current Console showed 0 warnings and 0 errors. The terminal log contains earlier failed QA attempts from prior runs; the final rerun's markers pass. No EXE build.
- Together with the earlier click markers, all 20 official card IDs now have at least one real battle-hand click path in Campaign QA; specialized assertions cover damage, Mana, disposition, status/heal/guard, VFX and cinematic behavior where relevant. This is not a substitute for longer balance playthroughs across every deck and difficulty.
- Next: full-length campaign runs on each island/difficulty, deck archetype balance, visual/localization/audio review, and runtime profiling.

## 2026-12-18 — Reachable prefab validation

- Extended `Validate Playable Build` to inspect all Prefab assets in the recursive dependency graph of enabled Build Settings scenes, including nested prefab children. This fills the previous gap where Missing MonoBehaviour checks covered scenes only.
- Editor C# compile passed with 0 warnings and 0 errors. Ran `Chaos Card > Game Completion > Validate Playable Build` in Unity 6.3; Console logged `Build scene paths, stages and official card catalog passed validation.` The reachable prefab scan reported no missing scripts or load errors. Console counters showed 0 warnings and 0 errors. No standalone EXE build.
- This validator covers prefabs reachable from enabled build scenes; unused/archived standalone prefab assets are intentionally outside the gameplay dependency scan.

## 2026-12-18 — Complete official card-use SFX coverage

- Asset audit found 18 of 20 official CardData assets had no assigned audio clip; Flame Slash and Duo Slash shared the only card-use sound. Added five original short elemental cues (Fire, Water, Wood/Heal, Earth and Metal/Summon), synthesized in-project without third-party samples. The two sword cards retain the existing CC0 swing clip.
- Assigned clips to all 20 official cards. Updated the idempotent official-card generator to reassign by element and updated the playable-build validator to reject a missing official card SFX clip. Documented provenance in `THIRD_PARTY_ASSETS.md`.
- Editor C# compilation: 0 warnings / 0 errors. Static asset inspection: 20/20 generated CardData have non-empty audioClip. Unity 6.3 `Validate Playable Build` passed after import; full Campaign QA then completed actual card-click flows, ICE3 rewards, shop/gacha, quest, wallet, drop and economy replay back to Lobby. The suite intentionally exercises a Defeat route on ICE1 to verify player death/locked progression before continuing. Console ended at 0 warnings / 0 errors. No EXE build.
- Verification limit: loopback recording is unavailable because the active model lacks audio input. Clip import, assignments, routing through `BattlePauseView.PlayCardSound` and the existing SFX channel are verified; subjective loudness/timbre still needs listening on this machine.
- Remaining ROM audio coverage: heal/status, victory/defeat/reward/gacha/shop feedback and differentiated lobby/map/battle/boss music; preserve the existing SFX slider behavior. Enemy attack, normal hit, critical and shield cues are now assigned.

## 2026-12-18 — Combat impact audio and campaign rerun
- Added three selected Kenney Impact Sounds clips (CC0) for normal impact, critical hit and shield block; retained only the selected clips and license. Added scene bindings to LV1–LV3, ICE1–ICE3 and Chaos Rift, routed the shared enemy attack action through the existing swing cue, and play shield/critical cues through the existing SFX source.
- Extended `Validate Playable Build` to require all six battle audio bindings on each of the seven battle scenes.
- Verification: `dotnet build Assembly-CSharp-Editor.csproj --no-restore -v:q` passed with 0 warnings/errors; `git diff --check` passed (only expected LF/CRLF notices). Unity validator passed. Full Campaign QA ran in Unity 6.3 through card combat/status, player defeat, ICE3 victory/rewards, Gacha x10, quest journal, shop/wallet, saved difficulty stars and economy replay, and returned to Lobby/Edit Mode. Unity Console showed 0 warnings/errors.
- Audio playback could not be judged by listening in this session; clip import, scene bindings and event routes were verified. Remaining cues include healing/status/result/shop and differentiated music; no EXE build was made.

## 2026-12-18 — Region music routing
- Added four free CC0 tracks from OpenGameArt: “Biolumina” as world-map ambience, “Attack!” as the LV1–LV2 loop, “Through the Snow” for ICE1–ICE2, and “Massive Battle” for LV3/ICE3/Chaos Rift. The general lobby/menu continues using the project’s existing music. Imported tracks as streaming audio; WAV sources use Vorbis compression.
- Updated the scene-loaded router so it uses the map ambience resource and leaves battle music selection to each scene’s RoundManager. Assigned the scene clips, then extended `Validate Playable Build` to enforce all seven scene-to-track mappings and the map resource.
- Verification: Editor C# build completed with 0 errors; 23 existing `CS0649` warnings remain in importer/QA fixture DTO fields. Unity 6.3 `Validate Playable Build` passed after import, checking map resource and all seven battle music bindings along with other scene/catalog checks. Console showed 0 warnings/errors. Track playback was not auditioned in this session; no EXE build.

## 2026-12-18 — Healing and status audio feedback
- Added two original short gameplay audio cues and routed healing plus successful Poison/Burn/Stun/Freeze application through the existing SFX channel. Cues are loaded once by resource path and cached; failed/missing clips safely remain silent.
- Extended the playable-build validator to require both gameplay cue resources after import. `dotnet build Assembly-CSharp-Editor.csproj --no-restore -v:q` passed with 0 errors and 23 existing `CS0649` warnings from importer/QA fixture fields; `git diff --check` passed. Unity imported both clips and the final validator passed. Full Isolated Campaign QA then completed its combat/status, ICE3 rewards, Shop/Gacha, quest, wallet, drops and economy-replay flows and returned to Lobby/Edit Mode; Console 0 warnings/0 errors. Direct listening review remains open; no EXE build.

## 2026-12-18 — Battle result audio
- Confirmed Shop routes open/close, hover, purchase and rejection sounds through its SFX source. Added distinct original procedural Victory/Defeat cues when the result panel appears and validator checks both resources.
- Unity imported all four gameplay cue resources and `Validate Playable Build` passed at 09:32 with Console 0 warnings/0 errors. Re-ran full Isolated Campaign QA after the result hook; it traversed campaign/reward, Shop/Gacha, quest, wallet and card-drop/economy replay, then returned to Lobby/Edit Mode. Final Console counters: 0 warnings/0 errors. The suite exercises Victory/Defeat outcomes but does not listen-assert the cue; subjective playback remains open. No new EXE build.

- Import follow-up: enabled preload for the five tiny generated one-shot clips to avoid first-play disk/decode latency during a card cinematic. Re-ran Unity's validator after the importer metadata refresh; scene, stage, card catalog and reachable prefab checks passed with Console 0 warnings/0 errors.

## 2026-12-18 — Lobby responsive layout review
- Ran the Lobby in Unity Game View at 16:10, 16:9 and 1280×720. The nine radial buttons stayed within the game image at all three tested sizes; 110×110 icons remained legible and the portal/profile art stayed visible.
- Found the serialized scene preview had all radial children anchored top-left in a vertical column, even though `RadialLayout.Arrange()` recenters and lays them out in a ring at runtime. Updated the nine child anchors/positions in `ChaosCardLobbyScene` to match the runtime radius 200/start angle 90 while retaining the smaller 110×110 button size. This makes the editor scene preview agree with actual runtime layout.
- Re-read the saved scene YAML and validated all nine radial RectTransforms contain center anchors, x/y coordinates and 110×110 dimensions. Used Unity Assets → Refresh, accepted the external-scene reload prompt, and confirmed the editor preview now shows the ring. Re-entered Play Mode at 1280×720 and confirmed the menu opens as a ring; exited Play Mode again. `git diff --check` passed.
- Unity's status bar reports an H.264 timestamp warning for `Assets/AssetGame/UI_N/UI_Update/menu.mp4`; it did not present as a Console warning/error during this visual pass. The clip is 5.84 MB and `ffmpeg` is not installed, so it was not re-encoded in this pass. Media validation and broader localization/resolution review remain open. No EXE build.

## 2026-12-18 — Gacha audio and bilingual feedback
- Added successful-pull and per-card reveal cues to the runtime-generated Gacha UI. Both original procedural clips are assigned in `Gacha.unity` and route through the shared SFX channel.
- Localized the Gacha title, instructions, odds labels, summon buttons, card element/rarity/level/Mana details, duplicate conversion note, insufficient-Gem/catalog errors, and reveal totals. Official card names and descriptions continue using the existing bilingual card copy.
- Extended `Validate Playable Build` to require exactly one Gacha controller and valid summon/reveal AudioClip references. Extended isolated Campaign QA to assert a funded x1 pull starts an AudioSource in the Gacha scene.
- Verification: Unity `Validate Playable Build` passed with the Gacha audio bindings present. Full isolated Campaign QA completed the official-card click paths, ICE3 victory/rewards, Gacha x1/x10 and gallery, quests, sale, wallet, drop notification, difficulty stars, replay economy and lobby return; final log markers passed. Editor C# build passed with 0 errors and 23 existing CS0649 warnings from importer/QA fixture fields; `git diff --check` passed. Visual QA rechecked Victory and Defeat at Game View scale: all five stat labels fit and victory Coin/EXP/Gem values are visible. A subsequent Quest Journal-only run exposed a timing race in the test fixture immediately after switching to Side Quests; the fixture now waits for the list rebuild, and Quest Journal QA passed claim, navigation, shop and economy replay back to Lobby with 0 Console warnings/errors. No EXE build.

## 2026-12-18 — Result clarity and account QA follow-up
- Audited the defeat result after the missing reward presentation report. Victory amounts already rendered, while defeat tiles were hidden and looked unfinished. Updated `ResultRewardUI` to keep Coin/EXP/Gem tiles present with `0` on defeat; Unity regression now asserts the earned amount or zero for each outcome.
- Re-ran full Isolated Campaign QA in Unity 6.3 after the edit. It reached Lobby/Edit Mode and passed card/status, defeat, victory reward, campaign progression, quest, Gacha, sale schedule, wallet, card drop and economy replay. Console showed 0 warnings/0 errors at completion.
- `Validate Playable Build` passed scene paths, stages and official card catalog. Local-account isolated smoke test passed account separation, auth, wallet/Gem simulation, quest claims, legacy migration, corrupt-main backup recovery and future-schema protection. Its four warnings are expected test stimuli (corrupt-file recovery and refusal to overwrite schema 99) inside its unique temporary cache directory; `finally` removes that test directory and restores the active profile ID.
- `dotnet build Assembly-CSharp-Editor.csproj -v:q` succeeded after the edits with existing CS0649 serialization-field warnings from importer/QA fixture fields. `git diff --check` passed. No EXE/standalone build was made.
- Open work remains: long-play balance across every island, runtime GPU/memory profiling, audio listening pass, localization and UI layout at multiple resolutions, and the full release checklist.
- Follow-up visual polish: reward values now use bold 34 pt centered text with zeroed margins (long fallback strings keep a smaller font). Expanded the campaign assertion to require this readable text style. Full Unity Campaign QA passed again; the Victory Game View shows aligned Coin/EXP/Gem values. Unity returned to Lobby/Edit Mode with 0 warnings/0 errors. Latest `dotnet build Assembly-CSharp-Editor.csproj -v:q` passed with 0 errors and 23 existing CS0649 serialization-field warnings; `git diff --check` passed.

## 2026-12-18 — Settings UX
- SettingsScene hiện có một hàng hành động thống nhất: Sign Out, Save All, Reset. Save All ghi cấu hình; Reset khôi phục mặc định; Sign Out dùng luồng tài khoản hiện có.
- Thu gọn Audio/Display, bỏ công tắc nhạc trùng thanh Music, bố trí FPS riêng có nhãn, và tối ưu nhãn để EN/VI không chồng nhau. Unity nạp lại SettingsScene; Game View xác nhận hàng nút nằm gọn trong khung. Editor C# build: 0 lỗi, 23 cảnh báo CS0649 đã có ở importer VFX/QA fixtures; git diff --check pass.

## 2026-12-18 — Recheck playable build and campaign
- Unity 6.3 Validate Playable Build passed scene paths, stages and official card catalog after Settings changes.
- Ran the full Isolated Campaign QA from Unity. It returned to ChaosCardLobbyScene/Edit Mode with final marker Passed economy replay: 52 Coin, no Gem, and matching map preview. Output contains passing markers for victory/defeat, ICE3, actual card click paths, Gacha x1/x10, quests, wallet, difficulty and scheduled sale. No campaign assertion/exception failure found in the run. No EXE build.

## 2026-12-18 — Settings runtime visual follow-up
- Reopened SettingsScene in Unity Play Mode at 1920×1080 and inspected EN/VI Audio and Display. Found navigation captions overlapped the icon frame; moved captions below the frame and kept them children of the clickable buttons. Vietnamese now has visible spacing; resolution, quality, fullscreen and FPS controls all fit.
- Restored English and stopped Play Mode. dotnet build Assembly-CSharp-Editor.csproj --no-restore -v:q: 0 errors, 23 existing CS0649 serialization/importer/QA warnings; git diff --check passes. Full campaign QA and playable validator also passed earlier in this turn.

## 2026-12-18 — Settings 1280×720 regression
- Ran SettingsScene in Unity Play Mode using the 1280×720 Game View preset and visually inspected both pages in EN and VI. The panel, three bottom actions, language switch and all audio/display controls remain in bounds; Vietnamese captions are readable and no label overlaps were seen.
- Restored EN and Full HD Game View, stopped Play Mode. No EXE build.

## 2026-12-18 — Runtime profiler tool and first sample
- Implemented and imported `PlayModeProfilerCapture` for short Unity Editor Play Mode captures. It saves scene, resolution, frame time and available memory/thread counters to `ProfilerAudits/playmode-profiler.csv` and automatically discards counters with no samples (all zero).
- Verified 300 frames in SettingsScene at 1920×1080: frame median 6.948 ms, p95 7.258 ms; main thread median 4.247 ms, p95 4.802 ms; render thread median 1.071 ms, p95 1.303 ms; median GC allocation 9,469 bytes/frame; gfx memory ~296 MB; texture memory ~269 MB. GPU timing did not report on this graphics/API setup. Editor overhead is included, so this is a tool smoke-check/baseline only, not a commercial runtime performance claim.
- Unity Editor C# build: 0 warnings / 0 errors. Returned to Edit Mode. Open profiling work remains for the six battle scenes and a standalone/player configuration; no EXE was built.

## 2026-12-18 — Battle guide in Pause
- Added a four-page, bilingual guide to the existing BattlePause scene. It explains one-card turns, Mana cost/recovery, reading the enemy intent banner, shielding/healing, and status effects. Navigation supports Previous/Next/Back. An Escape handler is implemented to close the guide while preserving the paused state. The guide builds at runtime and does not add a new scene dependency.
- Found and fixed a binding defect during Play Mode QA: the guide buttons initially called the battle-host instance, while their UI state belonged to the additive Pause-scene instance. Guide controls now call the owning view; Escape handling is coordinated so it cannot accidentally continue the battle.
- Unity Play Mode visual check showed the panel, page title/body, page count and disabled Next state aligned inside the pause frame. Extended Pause QA to assert all four page contents and forward/back navigation; full Pause QA passed Settings, Continue, cancel and Exit across LV1, LV2, LV3, ICE1, ICE2 and ICE3. No EXE build.
- `dotnet build Assembly-CSharp-Editor.csproj --no-restore -v:q`: 0 errors, 23 existing CS0649 warnings from VFX importer/QA fixture serialization fields. A `git diff --check` pass is still pending because an existing modified SettingsScene has a serialized blank `m_Name` line that Git reports as trailing whitespace; unrelated scene whitespace was not rewritten.

## 2026-12-18 — Localization of ICE intent banners
- Connected ICE telegraph titles and bullet-separated damage/hit/freeze details to LunaLocalization; enabled text auto-sizing for longer translated lines. Existing enemy/status badges and combat popups were audited and already use localized strings/tooltip descriptions.
- Extended Pause QA to temporarily switch to Vietnamese in ICE1 and assert the live intent title and damage line translate, then restore the player's original locale before continuing.
- Unity compile and full Pause QA passed all six arenas after the change. The open localization task remains active for the rest of the combat labels/popups and multi-resolution visual review.

## 2026-12-18 — Remaining combat popup localization
- Found two visible English-only battle feedback strings: the Frozen card restriction and `CRIT -N`. Added Vietnamese text and bidirectional number-preserving translation rules.
- Extended Campaign QA to assert English↔Vietnamese critical popup translations and execute a real blocked card click with Vietnamese active. The assertion confirms the translated Freeze popup appears, no Mana is charged, and the card remains in hand; the player's prior language is restored in `finally`.
- `dotnet build Assembly-CSharp-Editor.csproj --no-restore -v:q` passed with 0 errors and 23 existing CS0649 importer/QA-fixture warnings. Refreshed Unity 6.3 and ran the full Isolated Campaign QA through card/status interactions, ICE3 Elsa and rewards, quests, Gacha, shop, wallet, card drop, difficulty and Lobby return with no new assertion failure. No EXE build.

## 2026-12-18 — Local asset license inventory
- Reviewed license/readme/notice files bundled under Assets. Added `ASSET_LICENSE_AUDIT.md` with local evidence and limitations for Kenney CC0 audio, CC0 sword slash and scoped PVFX assets, attribution-required Buff FX, commercial-use UI/character packs, Frostwindz agreements, skill VFX, TMP example fonts, and user-provided Arena/UI source notes.
- Flagged Elemental Magic VFX Lite as missing a separate license in the local scan, and the Pixel Game font's bundled EULA as personal-use-only; static reference scan found no Pixel Game usages outside TMP Examples & Extras, but this does not certify final Player inclusion. Recorded attribution and provenance follow-ups instead of claiming commercial clearance.
- Updated `MASTER_TASK_LIST.md`: the inventory artifact is complete, while runtime reachability and missing license/provenance checks remain open. No assets were removed or altered. No EXE build.

## 2026-12-18 — Six-island Editor performance baseline
- Ran the existing Unity Editor Play Mode profiler in each campaign scene (LV1–LV3 and ICE1–ICE3), with 30 warmup frames and 300 measured frames per scene at 1920×1080. Every capture wrote 10 available counter series to `ProfilerAudits/playmode-profiler.csv`; Play Mode was stopped and Unity returned to Edit Mode on ICE3.
- Added `ProfilerAudits/campaign-editor-baseline-2026-12-18.md` with frame time, GC, graphics and texture counters. Frame median was 6.821–6.941 ms and p95 7.393–9.294 ms; median GC allocation was 10.62–11.80 KB/frame. LV2/LV3 had the largest texture counter (~731–732 MiB).
- GPU frame-time recording produced only zeros on this Editor/DX12 setup. Treat all values as Editor-only; they are not Player performance, build-size or target-device claims. No asset import quality was changed and no EXE was built.
- Prioritized GC call-stack capture as the next optimization task because the steady per-frame allocation is real but the counter cannot name its source. Need a Unity Profiler allocation sample with a readable C# stack before changing code; previous short call-stack capture did not identify a script method.
- Extended the asset-license audit: the Pixel Game font GUID is absent from scanned Unity scene/prefab/asset/material/controller references; runtime inclusion remains unproven. Noted the PVFX README/third-party notice version mismatch (1.4 vs 1.0.0) for verification.

## 2026-12-18 — GC allocation call-stack follow-up
- Opened the Unity Profiler on ICE3 Play Mode and enabled the `GC.Alloc` call-stack option for a short capture. The selected frame showed `PlayerLoop/UpdateScene` at about 1.93 ms, while `EditorLoop`/`RenderLoop` accounted for roughly 76 ms in that frame; this was not a usable project-code allocation stack. No code was changed based on this noisy frame.
- The six-scene 10.62–11.80 KB/frame Editor counter still cannot identify the allocating method. Exact attribution remains open; a cleaner CPU Hierarchy/GC.Alloc sample is needed before targeted changes.
- `dotnet build Assembly-CSharp-Editor.csproj --no-restore -v:q` succeeded with 0 warnings and 0 errors. Unity may still be in ICE3 Play Mode because the automated Editor control did not reliably toggle it off; the scene was not saved or modified by this capture. No EXE build.

## 2026-12-18 — Battle defense/healing visual regression and lobby startup fallback
- Re-ran the full Isolated Campaign QA in Unity 6.3 from the current worktree. Editor.log markers show real hand-click passes for Stone Shield/Minor Heal, Greater Heal/Regeneration, Immortality, Summon Lisa/Mephiles, Earth Binding, Immunity, Purification and Earth Curse, then campaign/ICE3 victory-reward, Gacha, quest, wallet, difficulty, card-drop and economy replay. Final marker: `Passed economy replay: 52 Coin, no Gem, and matching map preview.`
- Inspected live battle captures: healing showed a green aura and updated HP; ICE1 blocking showed `BLOCK 12` with freeze/impact VFX and shield represented beside the HP bar. Actual gameplay effects and their visible feedback align for the checked heal/shield cases.
- The Lobby video was initially black during first-frame decode, and Unity logged the known H.264 timestamp correction warning. Added a static portal Texture2D fallback to the existing LobbyVideo RawImage; the VideoPlayer now prepares explicitly and swaps to its RenderTexture only after a valid first frame, retaining fallback art on decode error. Unity imported/reloaded the scene and script; lobby opened with the full animated seasonal portal backdrop and the radial menu. The video plays; its timestamp warning remains for later media re-encode/review.
- Runtime C# `dotnet build Assembly-CSharp.csproj --no-restore -v:q` passed with 0 errors and 23 existing CS0649 importer-data warnings. Unity Editor.log shows assembly reload after importing `LobbyVideoLoop.cs`; no new C# error followed. Unity is back in Edit Mode on `ChaosCardLobbyScene`. No EXE build.

## 2026-12-18 — Playable build validation after lobby fallback
- Ran `Chaos Card > Game Completion > Validate Playable Build` in Unity 6.3 after the Lobby fallback scene/script reload. Editor.log confirms: `[LUNA] Build scene paths, stages and official card catalog passed validation.` The validator completed after loading the configured gameplay, map and Settings scenes; no missing-script or compile error was reported in the validation output.
- Left the Editor in Edit Mode on `ChaosCardLobbyScene`. No standalone/EXE build was produced.
- Remaining high-priority work is still tracked in `MASTER_TASK_LIST.md`: runtime/target-device profiling, full localization and resolution review, long campaign/deck balance, direct SFX listening, and release-profile verification. Editor-only performance measurements are not Player performance guarantees.

## 2026-12-18 — Enemy skill variety and full campaign regression
- Code review found that `EnemyAttack.RandomAction()` could choose the same special skill in consecutive skill turns even when the enemy had another authored ability. Added a no-repeat preference for the last selected skill; normal attacks reset the preference, and a one-skill enemy retains its current behavior. Selection still respects the authored skill chance, and the existing intent preview continues to show the selected skill.
- Extended isolated Campaign QA at the ICE3 Elsa encounter. It temporarily forces the skill branch, seeds the prior skill, asserts that an alternate authored skill is selected, and restores all temporary runtime fields in `finally`.
- Unity 6.3 imported both scripts and compiled; full Isolated Campaign QA passed the new marker `Passed enemy intent variety` and continued to the final marker `Passed economy replay: 52 Coin, no Gem, and matching map preview.` The run returned Unity to Edit Mode. Editor C# build passed with 0 warnings/0 errors; runtime compile reported 0 errors and the existing 23 CS0649 importer/QA fixture warnings. No EXE build.
- Re-ran Unity `Validate Playable Build` after the AI update; the configured build scene paths, stage data and official card catalog passed. Runtime C# build then passed with 0 warnings/0 errors on the incremental build; `git diff --check` only reports the pre-existing empty serialized `m_Name:` line in SettingsScene.
- The longer six-island balance playthrough and manual review of every enemy attack remain open; the new regression verifies skill selection, not a complete commercial-release balance pass.

## 2026-12-18 — Corrected VFX license evidence and runtime use
- Re-read the bundled `Elemental_Magic_VFX_LITE/README.txt`; it explicitly grants commercial and non-commercial game use, allows edits, makes credit optional, and prohibits standalone redistribution. The prior audit's statement that license evidence was incomplete was too strong because it overlooked the README's license section; corrected `ASSET_LICENSE_AUDIT.md` and `MASTER_TASK_LIST.md`.
- Compared the package's 186 local metadata GUIDs against serialized Unity references. The eight HD `fire_projectile` frames are referenced by `Assets/AssetGame/GeneratedVFX/FireballProjectile/FireballProjectile.anim` (and the resulting effect is bound through its prefab); the asset is runtime reachable. No files were moved or removed.
- Remaining release work is to confirm original source/download provenance and verify the other open license/credits records. This check establishes only the terms stated by the bundled README.

## 2026-12-18 — Quest and Wallet localization follow-up
- Completed the EN/VI gaps found in Quest Journal and Wallet: claim/readiness feedback, quest summary counts, and remaining wallet labels now translate through the shared runtime localization map, including dynamic “N ready” and test-purchase receipts. Added both-direction translation assertions to Campaign QA.
- Checked the case-insensitive translation keys for duplicates and removed repeated entries before the final compile. Runtime project build succeeded with 0 errors and the existing 23 CS0649 importer/QA fixture warnings; Editor project build succeeded with 0 warnings/errors.
- Ran the isolated Campaign QA in Unity 6.3. The log passed the Quest Journal and Wallet account/economy checks and ended on the economy replay marker; the Editor returned to `ChaosCardLobbyScene` Edit Mode. No new QA assertion exception was reported.
- Remaining localization work is visual review of long text, battle badges/telegraphs and screen layouts across resolutions/aspect ratios. No EXE build.

## 2026-12-18 — Campaign HUD and card-drop localization
- Fixed the mixed-language stage-selection HUD by making its source copy consistently English (`Stars`) and adding a reversible EN/VI pattern for level, EXP, Coin and star totals. Added the missing energy label and bilingual card-drop heading/collection message.
- Expanded Campaign QA assertions to round-trip the dynamic HUD, energy meter and card-drop notification text. Runtime build passed with 0 errors and 23 existing CS0649 serialized importer/QA warnings; Editor build passed with 0 warnings/errors. Translation key duplicate scan was clean.
- Re-ran Isolated Campaign QA against this version. The new translation assertions passed before battle checks; complete run passed through enemy skill variety, ICE3 victory/reward, Gacha, both quest categories, wallet and final economy replay, and returned Unity to Lobby/Edit Mode. No EXE build.
- Full visual copy/layout review across resolution and aspect ratio remains open.

## 2026-12-18 — Shop SFX runtime regression
- Added a focused Shop audio check to the isolated Campaign QA. It verifies the six Shop one-shot clips (open, close, hover, purchase, rejection and interaction) are assigned, the interaction AudioSource is active and routed through the shared SFX channel, and a real card-hover call starts playback.
- Refreshed Unity scripts before QA and confirmed the Editor assembly timestamp is newer than the changed QA source. The full Campaign QA passed the Shop SFX marker, purchase/equip/reload, Gacha, Quest, Wallet, rewards and final economy replay; Unity returned to Lobby/Edit Mode. Runtime/Editor builds passed.
- Direct human listening remains unverified because this computer-use session does not expose audio input. This is only a manual review limitation; the runtime assignment and playback path are verified. No EXE build.

## 2026-12-18 — Wardrobe/MainCharacter localization
- Found the shipped Wardrobe scene used English-only literals even though its UI was created at runtime and the language system auto-translates TMP after scene load. Added EN/VI entries for all profile copy: title, same-hero statement, champion/6-island callouts, full multiline explanation and Back button.
- Added Campaign QA that changes the active locale in the real Wardrobe scene, checks the rendered English and Vietnamese text, and restores the account's original language. It also preserves the existing fixed-art/no-skin-controls checks.
- Unity assembly refresh confirmed Editor DLL newer than the source; runtime build passed with 0 errors and 23 existing CS0649 warnings, Editor build passed 0/0. Full Campaign QA passed `MainCharacter profile EN/VI live localization`, then the complete card/combat/ICE3/Shop/Gacha/Quest/Wallet/economy suite and returned to Lobby/Edit Mode. No EXE build.

## 2026-12-18 — Dynamic island difficulty localization
- Fixed the map panel's dynamic `Difficulty: N / N` field so it translates as `Độ khó: N / N`, and back to English without changing the stage rating.
- Added a Campaign QA round-trip assertion for both directions. Runtime build passed with 0 errors (23 existing serialized importer/QA fixture warnings); Editor build passed with 0 warnings/errors. Case-insensitive localization-key scan was clean.
- Refreshed scripts in Unity 6.3 and reran full Isolated Campaign QA. Existing defensive/healing card interaction checks, campaign and ICE3, Shop audio routing, Gacha, starter profile, Mana and card spending, difficulty scaling, quests, sale schedule, wallet, card drop, reward and map preview checks passed; the run returned to `ChaosCardLobbyScene` Edit Mode. No EXE build.

## 2026-12-18 — Main-menu account sign-out regression
- Added a live Campaign QA flow on the actual Lobby profile popup: open the account form as Guest, register an isolated local profile, verify the button changes to `SIGN OUT`, sign out back to Guest without leaving the lobby, then sign in again and verify the same profile ID and action label return. The flow signs out at the end; the Campaign QA scratch directory is cleaned on exit.
- Unity Editor C# build succeeded with 0 warnings and 0 errors. Refreshed scripts and ran the full Isolated Campaign QA; the new menu account flow passed, followed by the card/combat/ICE3, Shop, Gacha, Quest, Wallet, card drop, reward and economy checks. Unity returned to `ChaosCardLobbyScene` Edit Mode. No EXE build.

## 2026-12-18 — Combat status tooltip and QA cleanup fix
- Investigated a failing live Stun tooltip assertion. The badge tooltip existed, but `ShowTooltip` searched for a Canvas even when `BuildTooltip` had intentionally parented it in a fallback RectTransform; it therefore returned without displaying any text. Positioning now uses the tooltip's actual parent RectTransform and its Canvas camera when available, with safe clamping for narrow parents.
- Added live pointer-enter QA for Stun: the tooltip must become visible and show the remaining turn plus lost-turn behavior in English and Vietnamese. The first probe failed with an empty, hidden tooltip; after the fix both language checks passed.
- Fixed Campaign QA scratch cleanup to delete only the generated `luna-campaign-*` directory after resolving and verifying it is inside Unity's temporary cache. This now also removes the nested isolated local-account fixture created by the menu sign-out QA.
- Runtime build: 0 errors, 23 existing serialized importer/QA fixture warnings. Editor build: 0 warnings/errors. Full Isolated Campaign QA passed the new Stun tooltip marker, menu account flow, combat/card checks, ICE3, Shop, Gacha, quests, wallet, reward/drop and economy replay; it returned to Lobby Edit Mode with no new cleanup exception. No EXE build.

## 2026-12-18 — Replay EXP anti-farming balance
- Repeated wins on the same stage and difficulty now award 35% EXP, matching the replay Coin multiplier. A first clear at each difficulty still awards full EXP; already-cleared Normal does not reduce first-time Easy or Hard EXP.
- Updated both island map panels to preview the replay EXP based on that difficulty's star record. The campaign QA validates replay Coin/EXP preview, zero replay Gems, and the exact saved replay XP delta (52 Coin and 26 EXP for Stage 1 Normal).
- Unity Campaign QA initially exposed a brittle hard-mode EXP rounding expectation in the new test; changed the assertion to compare against Unity's computed multiplier result. The subsequent full suite passed, including map preview, replay victory, saved balances and XP total. Runtime and Editor `dotnet build` both passed with 0 warnings/errors. No EXE was built.
- Remaining scope is unchanged: long-form balance/play-through across all six islands and runtime performance/release QA remain open.

## 2026-12-18 — Locked island guidance and preview
- Selecting a locked island on the campaign map now opens the existing stage panel as a read-only preview. It explains whether the prior island must be cleared or the player must reach a required level, displays the encounter/reward preview, disables difficulty/start controls, and restores map input after close. The unlock line is concise and TMP auto-sizing is bounded to keep the title/requirement inside their existing fields.
- The requirement and title update when the player changes EN/VI. Fixed the StageSelectManager validation warning to report the actual stage/node counts instead of a stale hard-coded five.
- Extended live Campaign QA for LV1 → locked LV3: it waits until the island-unlock animation releases map input, selects the actual locked island, verifies the previous-stage requirement and title fit in both locales, confirms all difficulty/Start Battle controls are disabled, and confirms closing restores input. Full campaign QA passed the new marker and continued through Easy/Hard, Quest, Wallet, Card Drop and economy replay. Runtime build passed with 0 errors and 23 existing serialized importer warnings; Editor C# build passed with 0 warnings/errors. No EXE build.
- Still open: full six-island long-play balance, runtime performance evidence, audio listening review and wider UI-resolution review.

## 2026-12-18 — Combat status tooltip and QA cleanup fix
- Investigated a failing live Stun tooltip assertion. The badge tooltip existed, but `ShowTooltip` searched for a Canvas even when `BuildTooltip` had intentionally parented it in a fallback RectTransform; it therefore returned without displaying any text. Positioning now uses the tooltip's actual parent RectTransform and its Canvas camera when available, with safe clamping for narrow parents.
- Added live pointer-enter QA for Stun: the tooltip must become visible and show the remaining turn plus lost-turn behavior in English and Vietnamese. The first probe failed with an empty, hidden tooltip; after the fix both language checks passed.
- Fixed Campaign QA scratch cleanup to delete only the generated `luna-campaign-*` directory after resolving and verifying it is inside Unity's temporary cache. This now also removes the nested isolated local-account fixture created by the menu sign-out QA.
- Runtime build: 0 errors, 23 existing serialized importer/QA fixture warnings. Editor build: 0 warnings/errors. Full Isolated Campaign QA passed the new Stun tooltip marker, menu account flow, combat/card checks, ICE3, Shop, Gacha, quests, wallet, reward/drop and economy replay; it returned to Lobby Edit Mode with no new cleanup exception. No EXE build.

## 2026-12-18 — Multi-round star-score balance probe
- Normalized victory score by average damage received per encounter, rather than applying the one-stage damage allowance to a multi-round stage. A 50-damage average still gives 450/600 and three stars; one-round and two-round stages use the same per-encounter standard. Added regression cases for one/two-round scores and the 2-star boundary.
- Runtime C# build completed with 0 errors and 23 existing CS0649 importer/Editor-QA warnings. Editor C# build completed with 0 warnings/errors. Full Isolated Campaign QA passed through result/card-drop and the final replay economy marker.
- The live probe found the four-card starter deck cleared LV2 Normal but stalled at LV3. GreenGoblem is referenced only by LV3; its current tuning is 48 HP, 10 normal-hit damage and 4 base Critical Strike damage while retaining the two-hit skill animation. Fresh live runs now clear LV1–LV3 Normal with three LV3 stars (36 damage in the latest run), unlocking Hard. Long-play balance across all six islands and difficulties remains open; no EXE build.

## 2026-12-18 — Wallet purchase regression and ICE3 balance follow-up
- Routed Shop Coin/Gem deductions through `CurrencyManager.SpendMoney/SpendGem`, so Shop card purchases use the same wallet validation and save path as the rest of the game. Campaign QA initially exposed its own invalid balance fixture: it seeded Coin without setting `hasWallet`, causing the first wallet access to grant the starting balance. Fixed the isolated fixture and explicitly assert that its baseline matches the wallet before purchases.
- Unity Campaign QA now confirms three 500-Coin card purchases reduce the scratch account from 1,800 to 300 Coin, and reload preserves the balance, inventory, and equipped cards. No real account data is read or written by this probe.
- A fresh campaign simulation cleared LV1–LV3 Normal, ICE1 and ICE2 and then defeated Elsa on ICE3 Normal. To make the two-phase final encounter survivable in Normal, Elsa's base/awakened HP is now 55/65, awakened attack is 9, base attack is 7, and Critical Strike base damage is 6; the two-phase awakening, attacks, telegraphs, freeze and VFX remain.
- Latest automated ICE3 clear earned 1 star after 173 damage received. This shows the current scripted play style can finish the campaign but does not yet confirm a reliable three-star Normal route; keep that balance task open and tune from real defensive deck play rather than weakening the score thresholds blindly. The standard full Campaign QA continued through the final economy replay marker. Runtime and Editor C# builds passed with 0 warnings/errors. No EXE build.
## 2026-12-18 — Settings clarity follow-up
- Renamed the overall audio slider to `Master` and the effects channel to `SFX`; shortened the hint to `LIVE PREVIEW • SAVE TO KEEP` with an EN/VI translation. Kept the existing single Save All, Sign Out and Reset actions and the Audio/Display pages.
- Reviewed SettingsScene in Unity at 1920×1080 and confirmed the updated channel labels and runtime hint. Runtime and Editor .NET builds both succeeded with 0 errors and 23 existing CS0649 serialization/QA-fixture warnings each. No EXE build.
- Existing Settings QA records cover Save All/Reset, authenticated Sign Out, EN/VI and 1280×720 layout. The separate Display tab click was not re-established by this quick visual pass; retain the prior QA result and verify again during the next full Settings interaction pass.

## 2026-12-18 — Campaign QA harness reliability
- Fixed `CampaignPlayModeQA` step deadlines so every successful state transition receives a fresh timeout unless a step explicitly sets a longer deadline. `Abort()` now unsubscribes the editor update callback, preventing repeated timeout logs after a failure.
- Re-ran the full isolated Campaign QA successfully through the final economy replay marker. Coverage included shield/heal/regeneration/immortality, status and cleansing, enemy intents and ICE3 Elsa, shop/deck persistence, gacha, quests, difficulty locks/rewards, wallet and card drops. The replay confirmed 52 Coin, no Gem, and the matching map preview.
- Runtime and Editor .NET builds passed with 0 warnings/errors. No executable was built. The campaign QA is now green; the separate three-star ICE balance and broader release QA tasks remain open.


## 2026-12-20 — Gacha odds layout and campaign QA follow-up
- Split the Gacha drop odds into two deliberately authored lines, raised the bounded minimum odds font size, and shortened duplicate compensation copy to a single line. Added English/Vietnamese translation and Play Mode layout checks for two odds lines, one duplicate line, and no overflow at the 1280×720 QA canvas. Visual review in Unity showed the gallery, odds and summon controls remain visible together.
- The first full isolated QA run exposed a bad fixture assumption: `earth_stone_shield` is a Gem purchase, although the progression probe required a Coin-only 500 Coin card. Replaced it with catalog-verified Coin cards (`earth_curse`, `water_time_stop`, `wood_greater_heal`).
- Editor project build passed with 0 warnings and 0 errors. The rerun passed the complete Campaign QA through `Passed economy replay: 52 Coin, no Gem, and matching map preview`. It also verified the three scratch-account purchases (1,800 → 300 Coin) and persisted inventory/equipped deck; no real account data changed.
- The progression probe cleared LV1–LV3 and ICE1–ICE2 Normal, with three stars recorded through ICE2. It still failed to clear ICE3 Normal after 170 damage (0 stars) with the upgraded deck. Keep ICE3 balance and a reliable three-star route open. No EXE build.

## 2026-12-21 — Skills, responsive UI, audio, economy and release audit

- Unity 6000.3.18f1 validator passed build scene paths, stages, official card catalog and reachable scene/prefab script/audio checks. Refreshed `PROJECT_OPTIMIZATION_AUDIT.md`: 21 enabled scenes, 828 static dependencies, 262.95 MiB raw scene dependencies, 19.53 MiB in Resources, no exact large-file duplicate groups. No assets were deleted.
- Enemy review confirmed one prepared/consumed intent, guarded attack coroutines, authored hit counts and first-hit status riders. Dragon/Medusa Animator references were corrected. Full runtime coverage of every enemy and boss skill remains partial.
- Manual layout checks passed at 1024×768 for Quests, Wallet, Gacha and Wardrobe; 1280×720 Pause QA passed all six battle scenes. Full HD was restored to 1920×1080. Full scene/language coverage remains open.
- Production Gacha QA sampled 200,000 pulls; configured percentages 36.538/29.231/18.269/10.962/5.000% sampled 36.735/29.034/18.121/11.052/5.059%, all within tolerance. No currency was spent or odds/prices changed.
- Audio/Display audit kept the current channel bridge. Existing routing and Settings QA passed; direct listening and standalone resolution switching remain untested.
- Performance method attribution is blocked: no source method named `UpdateScene` and no clean GC.Alloc stack. Aggregate Editor baseline remains 10.62–11.80 KB/frame; no code was changed based on guesses.
- Fresh Windows x64 Development QA build `Builds/Windows-QA/20261221-073043-284/LUNA.exe` launched and opened the Local Profile UI. Confirmed Exit Game caused UnityPlayer.dll exceptions `0xc0000005`/`0xc000041d` at offset `0xc2e1a9` on both D3D12 and D3D11. A deferred-quit experiment did not fix it and was reverted. Release status remains blocked.
- Detailed matrix: `IMPLEMENTATION_REPORT.md`; audio and allocation notes: `AUDIO_DISPLAY_QA.md` and `ProfilerAudits/performance-method-trace-2026-12-21.md`.
