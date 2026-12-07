# LUNA — Master task list

Nguồn nghiệm thu là master prompt ban đầu, mục 1–38. Một tính năng chỉ được đánh dấu hoàn thành sau khi chạy qua luồng thực tế. Dữ liệu chi tiết theo lượt nằm trong AUTONOMOUS_PROGRESS.md và IMPLEMENTATION_PROGRESS.md.

Pause trong trận đã chạy Play Mode trên cả sáu đảo ở 16:9 và 16:10. Continue, Settings, Exit và hai kênh Music/SFX đã kiểm thử. Sát thương ở LV1 xác nhận bật/tắt Camera Shake và khôi phục camera. Mức âm lượng cảm nhận còn cần nghe trực tiếp.

| Mục | Trạng thái | Công việc còn lại |
| --- | --- | --- |
| 1–3, 34–35. Audit, kiến trúc, Editor tools | Có generator và đã dọn tám tham chiếu script cũ trong các scene build. Pause QA mở lại đủ sáu đảo | Bổ sung kiểm tra tự động cho prefab, tham chiếu asset, Animator, build profile và save |
| 4–7. CardData, 20 lá, Kim, trọng số | Đủ 20 asset có cấu hình VFX. QA thắng LV1 Normal bằng bộ bài khởi đầu qua sự kiện bấm thẻ và xác nhận đạn Fireball. Shop mua, trang bị và nạp lại thẻ đã thử | Test hiệu ứng và gameplay đủ 20 lá, cân bằng nhiều chiến thuật và độ khó, kiểm tra tỷ lệ và exhaustion |
| 8–10. Battle, trạng thái, HUD | Chạy thử luồng map → battle → lượt tiếp theo. QA Play Mode xác nhận Stone Shield hấp thụ sát thương và tắt VFX khi vỡ, Minor Heal hồi HP và tạo VFX | Kiểm tra hai thẻ qua thao tác bấm, test lock lượt, freeze, stun cleanse, Time Stop, revive, DoT; hoàn thiện icon, Weak, stack rule, audio/cinematic và tooltip |
| 11–19. Enemy và boss | Đã cấu hình Slime, BlackWolf, FrostMedusa, Qua, MechaFrost, IceBlizard và GreenGoblem. Elsa đã chạy hai dạng ở ICE3, có mô tả và chỉ số Phase riêng | Kiểm tra HUD mới trong Game View, chơi trọn trận Elsa bằng thẻ và kiểm thử từng kỹ năng, VFX và NPC summon |
| 20–22. Chiến dịch sáu đảo, cân bằng, reward | Unity validator xác nhận sáu scene, hai vòng mỗi đảo và ba đảo tiên quyết mở vùng băng. QA Play Mode xác nhận Flame Slash qua sự kiện bấm, chi phí Mana, sát thương, chuyển lượt, vòng 2 LV3, lưu thắng, mở vùng băng và nút Next/Again/Home. Panel Chaos Gate đã thử Normal/Hard | Chơi đủ từng đảo bằng thẻ, kiểm tra thắng/thua và căn chỉnh Gem trên Game View. Hoàn thiện chiến thuật và VFX riêng |
| 23–26. Shop, Inventory, Deck, Gacha, tiền tệ | Unity Play Mode xác nhận mua, trang bị, tải lại và quay Gacha x1/x10 qua nút Shop, gồm thiếu Gem, khóa trong lúc mở thẻ, mở lại kết quả và bù 50 Coin khi đã đạt giới hạn thẻ | Kiểm tra lọc inventory, tỷ lệ bằng nhiều lượt, giao diện mô phỏng nạp, số dư xuyên scene và bố cục ở nhiều độ phân giải |
| 27–30. Profile, Skin, Auth, Save | Menu → Lobby cho khách đã thử. Auth/save cách ly qua smoke test Edit Mode. Play Mode đã kiểm tra Pyromancer và Warrior từ Wardrobe tới sprite trong Battle, cùng animation Death của Warrior | Kiểm tra lại click từ sảnh, bố cục Wardrobe, animation còn lại và các skin. Mở rộng roster, kiểm thử nhập liệu local, migration và manual save |
| 31–33. Settings, Audio, Fantasy UI/UX | Đã cải thiện HUD và Shop; code mute/FPS đã có | Gắn control Settings, mixer và SFX/BGM, đồng bộ Lobby/Map/Shop/Inventory/Gacha/Settings/Battle/Result, test nhiều độ phân giải |
| 36–38. QA, Windows build, báo cáo | Compile C#, một số smoke test Unity và Windows x64 Development build đã qua | Chạy toàn bộ ca mục 36, smoke test trên executable, build phát hành và IMPLEMENTATION_REPORT.md |

Điểm nghiệm thu: đóng từng tính năng sau khi hoàn thiện UI/UX, kiểm thử hành vi chính và lỗi thường gặp trong Unity, và ghi bằng chứng. Bản phát hành Windows chỉ xuất sau khi chuỗi sáu đảo và các hệ thống người chơi đã nghiệm thu.

## Chất lượng phát hành

- [ ] Roster: mỗi nhân vật có preview, mở khóa, gameplay nhận diện được, animation và kiểm thử từ Lobby đến Battle.
- [ ] Sáu đảo: nhiệm vụ và đội hình đặc trưng, nhịp chiến đấu tăng dần, có cảnh báo đòn và VFX đọc được trong đòn nhiều hit.
- [ ] UI/UX: đồng bộ font, màu, panel, điều hướng bàn phím/chuột, trạng thái tương tác và lỗi; rà ở nhiều độ phân giải.
- [ ] Tài nguyên: lập danh mục nguồn/quyền sử dụng của hình, font, video, nhạc và nhân vật; thay thế tài nguyên chưa xác minh trước phát hành.
- [ ] Release QA: kiểm tra hồ sơ mới, tải lại, thắng/thua/replay từng đảo, hiệu suất, lỗi Console, và chạy bản Windows trên hồ sơ sạch.
