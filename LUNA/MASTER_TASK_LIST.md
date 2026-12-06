# LUNA — Master task list

Nguồn nghiệm thu là master prompt ban đầu, mục 1–38. Một tính năng chỉ được đánh dấu hoàn thành sau khi chạy qua luồng thực tế. Dữ liệu chi tiết theo lượt nằm trong AUTONOMOUS_PROGRESS.md và IMPLEMENTATION_PROGRESS.md.

| Mục | Trạng thái | Công việc còn lại |
| --- | --- | --- |
| 1–3, 34–35. Audit, kiến trúc, Editor tools | Đã audit ban đầu, có generator | Tự động rà missing script/reference, Animator, build profile, save và sinh báo cáo |
| 4–7. CardData, 20 lá, Kim, trọng số | Unity đã xác nhận 20 asset, logic deck đã tích hợp | Test đủ 20 lá, kiểm tra starter deck và quyền sở hữu, kiểm tra tỷ lệ và exhaustion |
| 8–10. Battle, trạng thái, HUD | Chạy thử luồng map → battle → lượt tiếp theo | Test lock lượt, freeze, stun cleanse, Time Stop, shield, revive, DoT; hoàn thiện icon, Weak, stack rule, audio/cinematic và tooltip |
| 11–19. Enemy và boss | Đã cấu hình Slime, BlackWolf, FrostMedusa, Qua, MechaFrost, IceBlizard và GreenGoblem | Làm VFX/animation riêng, kiểm thử damage/hit/status; nối NPC summon và Elsa vào battle |
| 20–22. Map, cân bằng, reward | Sáu StageData có scene; Coin/EXP/Gem và sao đã nối save | Hai màn cho mỗi đảo, điều kiện mở đảo, card reward, kiểm thử thắng/thua/replay, độ khó và giới hạn camera |
| 23–26. Shop, Inventory, Deck, Gacha, tiền tệ | Shop và panel Gacha đã mở trong Play Mode; lưu giao dịch đã tích hợp | Test mua/quay/equip/reload, kiểm tra lọc inventory, giao diện mô phỏng nạp và số dư xuyên scene |
| 27–30. Profile, Skin, Auth, Save | Menu → Lobby cho khách đã thử. Auth/save cách ly đã qua smoke test Edit Mode | Kiểm thử thao tác nhập liệu local trong Play Mode, skin runtime, phiên bản/migration, manual save và các hệ PlayerPrefs cũ |
| 31–33. Settings, Audio, Fantasy UI/UX | Đã cải thiện HUD và Shop; code mute/FPS đã có | Gắn control Settings, mixer và SFX/BGM, đồng bộ Lobby/Map/Shop/Inventory/Gacha/Settings/Battle/Result, test nhiều độ phân giải |
| 36–38. QA, Windows build, báo cáo | Compile C# và một số smoke test Unity đã qua | Chạy toàn bộ ca mục 36, tạo EditMode/PlayMode test và Windows build, lập IMPLEMENTATION_REPORT.md |

Ưu tiên kế tiếp: đảm bảo scene có thể tải trong build; sau đó nối và kiểm thử trọn luồng người chơi, tiếp theo là hoàn thiện battle/enemy và UI/UX, rồi chạy hồi quy và xuất bản build.
