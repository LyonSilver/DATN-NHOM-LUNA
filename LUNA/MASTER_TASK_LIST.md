# LUNA — Master task list

Nguồn nghiệm thu là master prompt ban đầu, mục 1–38. Một tính năng chỉ được đánh dấu hoàn thành sau khi chạy qua luồng thực tế. Dữ liệu chi tiết theo lượt nằm trong AUTONOMOUS_PROGRESS.md và IMPLEMENTATION_PROGRESS.md.

| Mục | Trạng thái | Công việc còn lại |
| --- | --- | --- |
| 1–3, 34–35. Audit, kiến trúc, Editor tools | Đã audit ban đầu, có generator | Tự động rà missing script/reference, Animator, build profile, save và sinh báo cáo |
| 4–7. CardData, 20 lá, Kim, trọng số | Đủ 20 asset có cấu hình VFX. QA Play Mode xác nhận Flame Slash tạo VFX trong lượt đánh. Logic deck đã tích hợp | Test hiệu ứng và gameplay đủ 20 lá, kiểm tra starter deck và quyền sở hữu, kiểm tra tỷ lệ và exhaustion |
| 8–10. Battle, trạng thái, HUD | Chạy thử luồng map → battle → lượt tiếp theo. QA Play Mode xác nhận Stone Shield hấp thụ sát thương và tắt VFX khi vỡ, Minor Heal hồi HP và tạo VFX | Kiểm tra hai thẻ qua thao tác bấm, test lock lượt, freeze, stun cleanse, Time Stop, revive, DoT; hoàn thiện icon, Weak, stack rule, audio/cinematic và tooltip |
| 11–19. Enemy và boss | Đã cấu hình Slime, BlackWolf, FrostMedusa, Qua, MechaFrost, IceBlizard và GreenGoblem | Làm VFX/animation riêng, kiểm thử damage/hit/status; nối NPC summon và Elsa vào battle |
| 20–22. Chiến dịch sáu đảo, cân bằng, reward | Unity validator xác nhận sáu scene, hai vòng mỗi đảo và ba đảo tiên quyết mở vùng băng. QA Play Mode xác nhận Flame Slash qua sự kiện bấm, chi phí Mana, sát thương, chuyển lượt, vòng 2 LV3, lưu thắng, mở vùng băng và nút Next/Again/Home. Panel Chaos Gate đã thử Normal/Hard | Chơi đủ từng đảo bằng thẻ, kiểm tra thắng/thua và căn chỉnh Gem trên Game View. Hoàn thiện chiến thuật và VFX riêng |
| 23–26. Shop, Inventory, Deck, Gacha, tiền tệ | Shop và panel Gacha đã mở trong Play Mode; lưu giao dịch đã tích hợp | Test mua/quay/equip/reload, kiểm tra lọc inventory, giao diện mô phỏng nạp và số dư xuyên scene |
| 27–30. Profile, Skin, Auth, Save | Menu → Lobby cho khách đã thử. Auth/save cách ly đã qua smoke test Edit Mode. Wardrobe đã nối Lobby và Battle | Kiểm thử nhập liệu local, bố cục Wardrobe và skin trong Battle; phiên bản/migration, manual save và các hệ PlayerPrefs cũ |
| 31–33. Settings, Audio, Fantasy UI/UX | Đã cải thiện HUD và Shop; code mute/FPS đã có | Gắn control Settings, mixer và SFX/BGM, đồng bộ Lobby/Map/Shop/Inventory/Gacha/Settings/Battle/Result, test nhiều độ phân giải |
| 36–38. QA, Windows build, báo cáo | Compile C#, một số smoke test Unity và Windows x64 Development build đã qua | Chạy toàn bộ ca mục 36, smoke test trên executable, build phát hành và IMPLEMENTATION_REPORT.md |

Điểm nghiệm thu: đóng từng tính năng sau khi hoàn thiện UI/UX, kiểm thử hành vi chính và lỗi thường gặp trong Unity, và ghi bằng chứng. Bản phát hành Windows chỉ xuất sau khi chuỗi sáu đảo và các hệ thống người chơi đã nghiệm thu.

## Chất lượng phát hành

- [ ] Roster: mỗi nhân vật có preview, mở khóa, gameplay nhận diện được, animation và kiểm thử từ Lobby đến Battle.
- [ ] Sáu đảo: nhiệm vụ và đội hình đặc trưng, nhịp chiến đấu tăng dần, có cảnh báo đòn và VFX đọc được trong đòn nhiều hit.
- [ ] UI/UX: đồng bộ font, màu, panel, điều hướng bàn phím/chuột, trạng thái tương tác và lỗi; rà ở nhiều độ phân giải.
- [ ] Tài nguyên: lập danh mục nguồn/quyền sử dụng của hình, font, video, nhạc và nhân vật; thay thế tài nguyên chưa xác minh trước phát hành.
- [ ] Release QA: kiểm tra hồ sơ mới, tải lại, thắng/thua/replay từng đảo, hiệu suất, lỗi Console, và chạy bản Windows trên hồ sơ sạch.
