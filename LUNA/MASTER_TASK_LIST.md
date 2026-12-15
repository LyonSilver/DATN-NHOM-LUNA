# LUNA — Master task list

Nguồn nghiệm thu là master prompt ban đầu, mục 1–38. Một tính năng chỉ được đánh dấu hoàn thành sau khi chạy qua luồng thực tế. Dữ liệu chi tiết theo lượt nằm trong AUTONOMOUS_PROGRESS.md và IMPLEMENTATION_PROGRESS.md.

## Tối ưu hóa hiện trạng

- [x] Tạo audit Editor cho serialized scene dependency, asset nặng, texture/video settings và exact duplicate; kết quả mới nhất: 20 scene, 732 dependencies, 241.76 MiB raw reachable, 2.35 KiB Resources, 0 exact duplicate lớn. Chi tiết: PROJECT_OPTIMIZATION_AUDIT.md.
- [x] Lưu bản trùng không được dùng ra ProjectArchive/UnusedUnityAssetDuplicates/ kèm metadata phục hồi; giữ asset Background được AUTOSAVE tham chiếu.
- [x] Thu baseline CPU trong Profiler Editor tại LV1. Frame được chọn: CPU 53.89 ms, trong đó EditorLoop 51.4 ms; PlayerLoop 2.05 ms, UpdateScene 0.66 ms, GC allocation tại UpdateScene 1.8 KB. Không coi EditorLoop là hiệu năng runtime và không suy ra FPS/build performance từ số này.
- [ ] Quy allocation `UpdateScene` (các capture LV1: 1.8 KB và 1.3 KB) tới method C# cụ thể. Capture ngắn có allocation call-stack vẫn chưa cung cấp stack C# đọc được; sample đang chọn là `Profiler.FlushMemoryCounters` (0.223 ms), không phải thủ phạm GC. Khác điều kiện capture nên không kết luận mức giảm do code.
- [x] Loại allocation mảng Keyframe lặp lại trong `CurvedTMPText.ComputeSignature()` bằng indexer `AnimationCurve[index]`; Unity 6.3 compile pass sau khi sửa API. Đây là điểm nóng tìm thấy từ rà soát mã, chưa thể khẳng định nó tạo ra toàn bộ 1.8 KB capture.
- [x] Bỏ `GetComponentsInChildren<SpriteRenderer>()` lặp mỗi frame khỏi banner telegraph trong `ArenaEffects`; cache renderer đã chọn khi tạo cue và xóa cache khi cue kết thúc. Unity compile pass; mức giảm GC chưa đo riêng.
- [x] Bỏ quét renderer mỗi frame trong `IslandDistanceEffect`; các renderer đảo tĩnh được cache lúc `Awake`. Unity 6.3 Tundra compile pass; hiệu năng runtime vẫn cần profile scene có hiệu ứng này.
- [x] Giảm cập nhật đồng hồ sale trong Shop từ 4 lần/giây xuống 1 lần/giây, chỉ gán TMP text khi chuỗi hiển thị đổi. Unity 6.3 Tundra compile pass; kiểm tra trực quan countdown trong Play Mode còn mở.
- [x] Hạn chế các lần ghi `CanvasGroup` lặp mỗi frame trong BattleTurnUIController bằng so sánh state trước khi set. Unity Tundra compile pass; xác minh chuyển trạng thái hand/end-turn qua nhiều lượt còn mở.
- [x] `IslandInfoPanel` dừng tính morph và ghi RectTransform/CanvasGroup khi bảng đã ổn định; mở/đóng vẫn dùng cùng lerp, vị trí đóng được khởi tạo nhất quán. Unity 6.3 Tundra compile và Mono reload pass; chưa đo CPU delta hoặc kiểm tra lại animation hover bằng tay.
- [x] Các map hover chỉ cập nhật transform màu khi chuyển trạng thái; `IslandHoverEffect` vẫn giữ pulse khi đang hover và ghi frame fade cuối về alpha 0. Unity Tundra compile pass; không có benchmark hoặc Play Mode hover QA trong lượt này.
- [ ] Dùng Profiler đo GPU/memory/frame time theo scene và cấu hình chuẩn trước khi sửa chất lượng texture, video hoặc VFX.
- [x] Thêm công cụ Editor bật/tắt GC allocation call stacks cho capture ngắn; tự tắt sau assembly reload nhằm không để lại overhead chẩn đoán. Tundra compile ExitCode 0, Mono reload thành công; hook không log thông báo tắt vì trạng thái đã OFF lúc reload.
- [x] Tránh gọi lại `Screen.SetResolution` và áp dụng quality/FPS khi Settings thay đổi control không liên quan hoặc giá trị đã đúng.
- [x] Rà tải động cho các asset lớn: hai `Resources.Load` hợp lệ đều trỏ tới CardDatabase/LevelWeights; không thấy Addressables/runtime AssetBundle/path loader. Lưu trữ sáu ảnh không có serialized GUID reference ra ngoài `Assets`, giữ `.meta` và hướng dẫn khôi phục; giữ các scene/video recovery cùng Background và Lobby art có tham chiếu.
- [x] Windows x64 Development QA build được tạo theo yêu cầu mới nhất tại `Builds/Windows-QA/20261211-021450-088/`; kiểm tra `Editor.log` báo `Build Finished, Result: Success` và EXE tồn tại. Đây là QA build, chưa phải Release build.

Pause trong trận đã chạy Play Mode trên cả sáu đảo ở 16:9 và 16:10. Continue, Settings, Exit và hai kênh Music/SFX đã kiểm thử. Sát thương ở LV1 xác nhận bật/tắt Camera Shake và khôi phục camera. SettingsScene mặc định chỉ hiện Audio. Chuyển Audio → Graphics → Audio chạy ở 16:9 và 16:10; mức âm lượng cảm nhận và độ phân giải nhỏ còn mở.

Quest Journal hiện có 6 nhiệm vụ chính theo sáu đảo và 7 nhiệm vụ phụ. Play Mode kiểm tra mở từ Btn_Quests, tab chính/phụ, khóa chương, nhận thưởng và đi tới Wardrobe. Kiểm thử hồ sơ xác nhận Guest và hai tài khoản giữ tiến độ và phần thưởng riêng.

| Mục | Trạng thái | Công việc còn lại |
| --- | --- | --- |
| 1–3, 34–35. Audit, kiến trúc, Editor tools | Có generator và đã dọn tám tham chiếu script cũ trong các scene build. Pause QA mở lại đủ sáu đảo | Bổ sung kiểm tra tự động cho prefab, tham chiếu asset, Animator, build profile và save |
| 4–7. CardData, 20 lá, Kim, trọng số | Đủ 20 asset có cấu hình VFX. QA thắng LV1 Normal bằng bộ bài khởi đầu qua sự kiện bấm thẻ và xác nhận đạn Fireball. Shop mua, trang bị và nạp lại thẻ đã thử | Test hiệu ứng và gameplay đủ 20 lá, cân bằng nhiều chiến thuật và độ khó, kiểm tra tỷ lệ và exhaustion |
| 8–10. Battle, trạng thái, HUD | Sáu đảo dùng Mana 10. Campaign QA trước đó pass Stun Cleanse, skip-turn, Immunity, Mephiles Guard, Shield/Heal, Immortality/Revive/Regen, Purification, DoT và Time Stop. Status HUD có badge màu, icon sprite theo nhóm trạng thái, bộ đếm và tooltip. Earth Curse gây 18 HP trực tiếp, phá khiên và Break 1 lượt (+25% sát thương thẻ trực tiếp); generator và asset đồng bộ. Unity compile/validator pass. QA xác nhận phá 20 Shield, damage kế tiếp 12→15, sprite badge được tải/hiển thị ở UI hierarchy, và Break hết sau hành động địch. | Chưa rà vị trí/kích thước badge trực tiếp qua nhiều độ phân giải, cộng dồn, VFX/âm thanh/cinematic |
| 11–19. Enemy và boss | Enemy cue báo action/damage/hit/freeze. ICE1 Play Mode bắt lỗi nhãn ATTACK nổi; chuyển telegraph sang banner ý định có khung, đặt góc đối diện actor tránh ROUND/PHASE. Pause QA sau compile xác nhận banner/action VFX và Settings trên LV1–LV3, ICE1–ICE3; Passed all six arenas. Console runtime 0 error / 0 warning, compile warning CS0108 đã sửa. ICE1–ICE3 Play Mode xác nhận banner action: ICE1 đòn thường + Freeze Breath, ICE2 Freeze Breath, ICE3 Elsa Ice Strike + Freeze Breath. Banner có khung được đặt ở dải trên sân để tránh che boss. Đòn ICE bay tới, Freeze Breath VFX và HP loss đều xuất hiện. Elsa có hai phase và HUD đổi phase. IceWolf có Glacier Pounce riêng | Chơi trọn trận Elsa bằng thẻ; kiểm thử từng kỹ năng, VFX nhiều hit, animation/telegraph của từng địch và NPC summon |
| 20–22. Chiến dịch sáu đảo, cân bằng, reward | Unity validator xác nhận sáu scene; Pause QA pass LV1–LV3/ICE1–ICE3. Đã sửa đội hình ICE1 thành FrostMedusa → IceWolf, ICE2 thành FrostMedusa → MechaFrost để khớp StageData | Chơi đủ từng đảo bằng thao tác thẻ; hoàn thiện chiến thuật, thưởng và đánh giá VFX riêng |
| 23–26. Shop, Inventory, Deck, Gacha, tiền tệ | Gacha có scene riêng, x1/x10 và xem chi tiết. Treasury đổi Gem sang Coin và mô phỏng mua Gem theo hồ sơ. Đã giảm các nguồn Coin/Gem lặp lại, đồng bộ giá thẻ với generator và giữ số dư hiện có | Kiểm tra lọc inventory, tỷ lệ Gacha qua nhiều lượt, bố cục ở nhiều độ phân giải và cân bằng dài hạn qua số liệu chơi thực tế. Thanh toán Gem thật chờ backend và cấu hình cổng thanh toán |
| 27–30. Profile, MainCharacter, Auth, Save | Player battle cố định `MainCharacter`; skin Player và override controller đã gỡ khỏi runtime, asset skin cũ chuyển khỏi `Resources`. Save cũ vẫn đọc được nhưng skin không còn áp dụng. Scene chọn Hero bị ẩn khỏi Build Settings; Wardrobe/Btn_Collection là hồ sơ MainCharacter, không có mua/đổi skin. Unity compile pass. Isolated Campaign QA pass profile/portrait, route Back, sprite/controller trong battle và dữ liệu legacy; Play Mode xem trực tiếp hồ sơ không tràn chữ/nút. | Rà tiếp Auth/save qua hồ sơ khách và tài khoản, kiểm tra bố cục trên tỷ lệ nhỏ; không còn luồng skin Player |
| 31–33. Settings, Audio, Fantasy UI/UX | Audio channel bridge cho Music/SFX; Master, slider từng kênh và Music ON/OFF hoạt động. Pause QA pass đủ sáu đảo. SettingsScene mặc định chỉ hiện Audio; chuyển Audio → Graphics → Audio đã xác nhận ở 16:9 và 16:10. Sửa raycast chặn tab; chỉnh Music/SFX để bỏ artwork ngọc bị kéo thành vạch dọc, đồng bộ tay kéo với Master. Play Mode xác nhận hai slider thay đổi đúng phần trăm. Thêm phản hồi lật sách khi rút bài, clip nhỏ CC0 Kenney chạy qua SFX channel và tránh lặp cùng clip liên tiếp. | Nghe cân bằng âm lượng; rà shop/lobby/map và Settings ở độ phân giải nhỏ. Chưa có AudioMixer asset, hiện dùng AudioSource channel bridge |
| 36–38. QA, Windows build, báo cáo | Isolated Campaign Play Mode QA pass chuỗi chiến dịch, người chơi, kinh tế và phần thưởng; Unity compile thành công. Không build hoặc chạy EXE mới theo chỉ đạo hiện tại | Hoàn thiện ma trận release, kiểm tra hồ sơ sạch và tạo IMPLEMENTATION_REPORT.md; chưa thực hiện executable smoke test/build |

Điểm nghiệm thu: đóng từng tính năng sau khi hoàn thiện UI/UX, kiểm thử hành vi chính và lỗi thường gặp trong Unity, và ghi bằng chứng. Bản phát hành Windows chỉ xuất sau khi chuỗi sáu đảo và các hệ thống người chơi đã nghiệm thu.

## Chất lượng phát hành

- [x] Player roster: sáu battle scene dùng cùng prefab MainCharacter; hồ sơ preview đúng sprite, legacy skin bị bỏ qua, Battle QA xác nhận controller/sprite cố định.
- [ ] Sáu đảo: Pause QA xác nhận cảnh báo đòn/VFX multi-hit trên cả sáu scene; còn phải hoàn thiện nhịp/chiến thuật theo từng đảo và đánh giá thủ công từng encounter.
- [ ] UI/UX: đồng bộ font, màu, panel, điều hướng bàn phím/chuột, trạng thái tương tác và lỗi; rà ở nhiều độ phân giải.
- [ ] Tài nguyên: lập danh mục nguồn/quyền sử dụng của hình, font, video, nhạc và nhân vật; thay thế tài nguyên chưa xác minh trước phát hành.
- [ ] Release QA: kiểm tra hồ sơ mới, tải lại, thắng/thua/replay từng đảo, hiệu suất, lỗi Console, và chạy bản Windows trên hồ sơ sạch.

- [x] Chặn cập nhật RectTransform idle của CardAnimator sau khi đạt đích; thao tác card bật lại follow. Hiệu năng thực tế chưa đo bằng Profiler.
- [x] Bỏ refresh StageManager khỏi IslandUnlockSequence.OnDisable để tránh truy cập dữ liệu khi scene teardown; luồng Finish giữ refresh bình thường.
- [x] Dash Enemy không còn cảnh báo lặp khi prefab thiếu rig/target; dash được bỏ qua như hiệu ứng tùy chọn.
- [x] Isolated Campaign QA sau khi refresh/compile pass campaign/player/economy/card/status/quest/shop. Pause QA pass Settings, intent, VFX và Continue/Exit trên sáu arena; Lobby/Edit Mode restored; runtime 0 error / 0 warning. Không build EXE.
- [ ] Audio rút bài: đã tích hợp 3 clip lật sách Kenney vào `DeckManager.DrawCard()` với âm lượng SFX thấp và tránh lặp clip liền nhau. Unity import/compile thành công; Campaign QA chạy qua luồng rút bài ở LV1 và hoàn tất về Lobby, Console 0 error/0 warning. Campaign QA chạy qua draw và Flame Slash cinematic sau khi tích hợp audio. Cần xác nhận nghe trực tiếp, slider SFX trong trận và bổ sung âm thanh phù hợp cho các nhóm kỹ năng còn lại.
- [x] Mở rộng `Validate Playable Build` để bắt lỗi catalog thẻ: đủ 20 asset/thẻ ID chính thức, 4 thẻ mỗi hệ, nội dung, cost Mana, artwork/VFX, dữ liệu theo effect, shield lifetime/target và Metal one-use. Đã chạy trực tiếp trong Unity 6.3; validator pass, Console 0 warning/0 error, không build EXE.
- [x] Card catalog validator rejects legacy unsupported effects and missing positive effect duration/damage/healing data. Validator and post-change Campaign QA pass in Unity; Console 0 warnings/0 errors; no EXE build.
- [x] Settings action row reduced to one Save All, one Sign Out and the retained Reset; generalized the header and localized action/settings labels. Sign Out saves local profile and returns to the menu. Current `Assembly-CSharp.csproj` compile passed with 0 errors.
- [ ] Open SettingsScene in a fresh Play Mode, visually inspect Audio/Graphics layout and verify Save/Reset/Sign Out with both English and Vietnamese. Previous in-session click attempts timed out; the older localization exception is recorded in that Play session's Console.

## Windows playtest regression pass — 2026-12-12

- [x] Fix Stun consumption timing and cover with a Campaign QA assertion.
- [x] Make Earth Binding deal 12 HP damage, run attack animation, then pull/root melee enemies; cover authored damage in Campaign QA.
- [x] Add live SFX slider preview, Shop click SFX/punch feedback, name validation/display limit, HP/status clarity, card-frame element tint, and main-menu sign-out.
- [x] Add a saved English/Vietnamese toggle and shared action-label map; remaining game-authored descriptions and long-form copy still need a full localization content pass.
- [x] Validate playable build; Campaign QA and Pause QA passed all six arenas; export updated Windows x64 Development QA build.
- [ ] Manually listen to SFX preview/shop audio, visually review both language layouts at multiple resolutions, and exercise menu Exit in the standalone build.

- [x] Clarify menu exit: add signed-in-only account SIGN OUT action, remove mistaken Exit Game control. Unity compile/build pass; standalone account-state interaction remains for visual/manual confirmation.
