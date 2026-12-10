# LUNA — Master task list

Nguồn nghiệm thu là master prompt ban đầu, mục 1–38. Một tính năng chỉ được đánh dấu hoàn thành sau khi chạy qua luồng thực tế. Dữ liệu chi tiết theo lượt nằm trong AUTONOMOUS_PROGRESS.md và IMPLEMENTATION_PROGRESS.md.

Pause trong trận đã chạy Play Mode trên cả sáu đảo ở 16:9 và 16:10. Continue, Settings, Exit và hai kênh Music/SFX đã kiểm thử. Sát thương ở LV1 xác nhận bật/tắt Camera Shake và khôi phục camera. Mức âm lượng cảm nhận còn cần nghe trực tiếp.

Quest Journal hiện có 6 nhiệm vụ chính theo sáu đảo và 7 nhiệm vụ phụ. Play Mode kiểm tra mở từ Btn_Quests, tab chính/phụ, khóa chương, nhận thưởng và đi tới Wardrobe. Kiểm thử hồ sơ xác nhận Guest và hai tài khoản giữ tiến độ và phần thưởng riêng.

| Mục | Trạng thái | Công việc còn lại |
| --- | --- | --- |
| 1–3, 34–35. Audit, kiến trúc, Editor tools | Có generator và đã dọn tám tham chiếu script cũ trong các scene build. Pause QA mở lại đủ sáu đảo | Bổ sung kiểm tra tự động cho prefab, tham chiếu asset, Animator, build profile và save |
| 4–7. CardData, 20 lá, Kim, trọng số | Đủ 20 asset có cấu hình VFX. QA thắng LV1 Normal bằng bộ bài khởi đầu qua sự kiện bấm thẻ và xác nhận đạn Fireball. Shop mua, trang bị và nạp lại thẻ đã thử | Test hiệu ứng và gameplay đủ 20 lá, cân bằng nhiều chiến thuật và độ khó, kiểm tra tỷ lệ và exhaustion |
| 8–10. Battle, trạng thái, HUD | Sáu đảo dùng Mana 10. Campaign Play Mode QA pass click Stun Cleanse, click từ chối Stun/Freeze, combined skip-turn, Immunity chặn debuff, Mephiles chặn đúng một hit vật lý/không chặn phép, Shield/Heal, Immortality/Revive/Regen, Purification, DoT và Time Stop | Tiếp tục kiểm tra status, VFX và UX combat: icon từng buff/debuff, cộng dồn, âm thanh, cinematic, tooltip; QA đã chạy nhưng cần thêm kiểm thử tay ở độ phân giải khác |
| 11–19. Enemy và boss | Enemy cue báo action/damage/hit/freeze. ICE1–ICE3 Pause QA đã xác nhận đòn ICE bay tới và gây HP loss; Freeze Breath và Mecha Frost Cannon được chạy. Elsa có hai phase và HUD đổi phase. IceWolf có Glacier Pounce riêng | Chơi trọn trận Elsa bằng thẻ; kiểm thử từng kỹ năng, VFX nhiều hit, animation/telegraph của từng địch và NPC summon |
| 20–22. Chiến dịch sáu đảo, cân bằng, reward | Unity validator xác nhận sáu scene; Pause QA pass LV1–LV3/ICE1–ICE3. Đã sửa đội hình ICE1 thành FrostMedusa → IceWolf, ICE2 thành FrostMedusa → MechaFrost để khớp StageData | Chơi đủ từng đảo bằng thao tác thẻ; hoàn thiện chiến thuật, thưởng và đánh giá VFX riêng |
| 23–26. Shop, Inventory, Deck, Gacha, tiền tệ | Gacha có scene riêng, x1/x10 và xem chi tiết. Treasury đổi Gem sang Coin và mô phỏng mua Gem theo hồ sơ. Đã giảm các nguồn Coin/Gem lặp lại, đồng bộ giá thẻ với generator và giữ số dư hiện có | Kiểm tra lọc inventory, tỷ lệ Gacha qua nhiều lượt, bố cục ở nhiều độ phân giải và cân bằng dài hạn qua số liệu chơi thực tế. Thanh toán Gem thật chờ backend và cấu hình cổng thanh toán |
| 27–30. Profile, Skin, Auth, Save | Menu → Lobby cho khách đã thử. Auth/save cách ly qua smoke test Edit Mode. Play Mode đã kiểm tra Pyromancer và Warrior từ Wardrobe tới sprite trong Battle, cùng animation Death của Warrior | Kiểm tra lại click từ sảnh, bố cục Wardrobe, animation còn lại và các skin. Mở rộng roster, kiểm thử nhập liệu local, migration và manual save |
| 31–33. Settings, Audio, Fantasy UI/UX | Đã cải thiện HUD và Shop; code mute/FPS đã có | Gắn control Settings, mixer và SFX/BGM, đồng bộ Lobby/Map/Shop/Inventory/Gacha/Settings/Battle/Result, test nhiều độ phân giải |
| 36–38. QA, Windows build, báo cáo | Unity isolated campaign QA gần đây chạy hết chuỗi chiến dịch, người chơi, kinh tế và phần thưởng; runtime/editor C# compile thành công. Windows x64 Development build có từ trước | Smoke test lại executable sau các thay đổi hiện tại, kiểm tra ma trận release, build phát hành và IMPLEMENTATION_REPORT.md |

Điểm nghiệm thu: đóng từng tính năng sau khi hoàn thiện UI/UX, kiểm thử hành vi chính và lỗi thường gặp trong Unity, và ghi bằng chứng. Bản phát hành Windows chỉ xuất sau khi chuỗi sáu đảo và các hệ thống người chơi đã nghiệm thu.

## Chất lượng phát hành

- [ ] Roster: mỗi nhân vật có preview, mở khóa, gameplay nhận diện được, animation và kiểm thử từ Lobby đến Battle.
- [ ] Sáu đảo: nhiệm vụ và đội hình đặc trưng, nhịp chiến đấu tăng dần, có cảnh báo đòn và VFX đọc được trong đòn nhiều hit.
- [ ] UI/UX: đồng bộ font, màu, panel, điều hướng bàn phím/chuột, trạng thái tương tác và lỗi; rà ở nhiều độ phân giải.
- [ ] Tài nguyên: lập danh mục nguồn/quyền sử dụng của hình, font, video, nhạc và nhân vật; thay thế tài nguyên chưa xác minh trước phát hành.
- [ ] Release QA: kiểm tra hồ sơ mới, tải lại, thắng/thua/replay từng đảo, hiệu suất, lỗi Console, và chạy bản Windows trên hồ sơ sạch.
