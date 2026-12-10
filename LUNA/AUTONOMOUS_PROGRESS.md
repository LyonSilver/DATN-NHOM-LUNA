# LUNA — Autonomous progress

## Phiên hiện tại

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
- Kiểm tra UI nhập liệu Auth trong Play Mode. Tiếp tục skin, luồng thưởng thẻ và ma trận test chiến đấu.
