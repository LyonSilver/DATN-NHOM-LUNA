using System.Collections;
using System.Collections.Generic;
using System;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Small persisted English/Vietnamese UI layer for shared action labels.</summary>
public sealed class LunaLocalization : MonoBehaviour
{
    private const string LanguageKey = "FantasySettings.Language";
    private static LunaLocalization instance;
    private readonly HashSet<TMP_Text> pendingLabels = new();
    private readonly Dictionary<int, (string Source, string Rendered)> textOrigins = new();
    private static readonly HashSet<TMP_Text> personalLabels = new();
    public static event Action LanguageChanged;

    private static readonly Dictionary<string, string> EnglishToVietnamese = new(StringComparer.OrdinalIgnoreCase)
    {
        { "PLAY", "CHƠI" }, { "PLAY GAME", "VÀO GAME" }, { "ACCOUNT", "TÀI KHOẢN" },
        { "CONTINUE", "TIẾP TỤC" }, { "PLAY AS GUEST", "CHƠI KHÁCH" },
        { "SIGN IN", "ĐĂNG NHẬP" }, { "REGISTER", "ĐĂNG KÝ" }, { "SIGN OUT", "ĐĂNG XUẤT" },
        { "BACK TO PROFILE", "VỀ HỒ SƠ" },
        { "Info", "Thông tin" }, { "Avatar", "Ảnh đại diện" }, { "Frame", "Khung" },
        { "Local account keeps its own progress on this device.", "Tài khoản cục bộ lưu tiến trình riêng trên thiết bị này." },
        { "Creating account...", "Đang tạo tài khoản..." },
        { "Signing in...", "Đang đăng nhập..." },
        { "Signed in successfully.", "Đăng nhập thành công." },
        { "CLOSE", "ĐÓNG" }, { "BACK", "QUAY LẠI" }, { "HOME", "SẢNH" },
        { "EXIT GAME", "THOÁT GAME" }, { "EXIT GAME?", "THOÁT GAME?" }, { "CANCEL", "HỦY" },
        { "COULD NOT SAVE. TRY AGAIN.", "KHÔNG LƯU ĐƯỢC. HÃY THỬ LẠI." },
        { "LOCAL PROFILE", "HỒ SƠ CỤC BỘ" }, { "MAX", "TỐI ĐA" }, { "CLOSED", "ĐÃ ĐÓNG" }, { "Owned", "Sở hữu" },
        { "Poison", "Trúng độc" }, { "Burn", "Thiêu đốt" }, { "Stun", "Choáng" }, { "Weak", "Suy yếu" },
        { "Freeze", "Đóng băng" }, { "Immune", "Miễn nhiễm" }, { "Regen", "Hồi phục" },
        { "Immortal", "Bất tử" }, { "Guard", "Đỡ đòn" }, { "Revive", "Hồi sinh" },
        { "Root", "Trói chân" }, { "Stopped", "Mất lượt" }, { "Skill Lock", "Khóa kỹ năng" }, { "Break", "Phá khiên" },
        { "START BATTLE", "BẮT ĐẦU" }, { "END TURN", "KẾT THÚC LƯỢT" }, { "NEXT", "TIẾP" },
        { "RETRY", "CHƠI LẠI" }, { "SETTINGS", "CÀI ĐẶT" }, { "AUDIO", "ÂM THANH" },
        { "GRAPHICS", "HÌNH ẢNH" }, { "SHOP", "CỬA HÀNG" }, { "BUY", "MUA" },
        { "SUMMON CARDS", "QUAY THẺ" }, { "QUESTS", "NHIỆM VỤ" }, { "INVENTORY", "TÚI ĐỒ" },
        { "NORMAL", "THƯỜNG" }, { "EASY", "DỄ" }, { "HARD", "KHÓ" },
        { "PLAYER PROFILE", "HỒ SƠ NGƯỜI CHƠI" }, { "SAVE", "LƯU" },
        { "YOUR MAIN CHARACTER", "NHÂN VẬT CHÍNH CỦA BẠN" },
        { "The same hero travels with you across every island.", "Cùng một anh hùng đồng hành với bạn qua mọi hòn đảo." },
        { "LUNA'S CHAMPION", "CHIẾN BINH CỦA LUNA" },
        { "ONE HERO  ·  SIX ISLANDS", "MỘT ANH HÙNG  ·  SÁU HÒN ĐẢO" },
        { "Your MainCharacter is the fixed player in every battle.", "MainCharacter là nhân vật cố định trong mọi trận chiến." },
        { "No purchases or appearance changes are required.", "Không cần mua hoặc thay đổi ngoại hình nhân vật." },
        { "Build your strategy with cards, skills and upgrades.", "Xây dựng chiến thuật bằng thẻ bài, kỹ năng và nâng cấp." },
        { "Matches", "Trận đấu" }, { "Wins", "Thắng" }, { "Stages cleared", "Màn đã qua" },
        { "Coin", "Xu" }, { "Gem", "Ngọc" },
        { "SAVE ALL", "LƯU TOÀN BỘ" }, { "SAVED", "ĐÃ LƯU" }, { "RESET SETTINGS", "ĐẶT LẠI" },
        { "RESET", "ĐẶT LẠI" },
        { "MASTER", "TỔNG" },
        { "VOLUME", "ÂM LƯỢNG" }, { "EFFECTS", "HIỆU ỨNG" },
        { "MUSIC", "NHẠC" }, { "SFX", "HIỆU ỨNG" }, { "MUTE ALL", "TẮT TOÀN BỘ ÂM THANH" },
        { "FULLSCREEN", "TOÀN MÀN HÌNH" }, { "RESOLUTION", "ĐỘ PHÂN GIẢI" },
        { "QUALITY", "CHẤT LƯỢNG" }, { "FPS LIMIT", "GIỚI HẠN FPS" },
        { "MUSIC ON", "BẬT NHẠC" }, { "MUSIC OFF", "TẮT NHẠC" },
        { "LANGUAGE: ENGLISH", "NGÔN NGỮ: TIẾNG VIỆT" },
        { "LANGUAGE: EN", "NGÔN NGỮ: VI" },
        { "DISPLAY", "MÀN HÌNH" },
        { "MUSIC: ON", "NHẠC: BẬT" }, { "MUSIC: OFF", "NHẠC: TẮT" },
        { "CHANGES APPLY NOW • SAVE ALL TO KEEP", "ĐIỀU CHỈNH ÁP DỤNG NGAY • NHẤN LƯU ĐỂ GIỮ" },
        { "LIVE PREVIEW • SAVE TO KEEP", "ĐANG XEM THỬ • NHẤN LƯU ĐỂ GIỮ" },
        { "APPLIES NOW • SAVE ALL", "ÁP DỤNG NGAY • LƯU TOÀN BỘ" },
        { "PAUSED", "TẠM DỪNG" }, { "LEAVE BATTLE?", "RỜI TRẬN?" },
        { "Battle guide", "Hướng dẫn chiến đấu" },
        { "Previous", "Trước" },
        { "Your turn", "Lượt của bạn" }, { "Mana and cards", "Mana và thẻ bài" },
        { "Read enemy intent", "Đọc ý đồ kẻ địch" }, { "Defend and recover", "Phòng thủ và hồi phục" },
        { "Play one card on your turn. Once its action resolves, the enemy takes its turn automatically. End Turn can pass without playing a card.", "Mỗi lượt của bạn được dùng một thẻ. Khi hành động hoàn tất, kẻ địch sẽ tự động ra lượt. Bạn có thể nhấn Kết thúc lượt để bỏ qua mà không dùng thẻ." },
        { "The bar shows your Mana. Each card lists its cost; cards you cannot afford are disabled. Start a battle with 10 Mana and recover 4 at the start of each player turn, up to 10.", "Thanh Mana hiển thị năng lượng hiện có. Mỗi thẻ ghi rõ lượng Mana cần dùng; thẻ không đủ năng lượng sẽ bị khóa. Trận bắt đầu với 10 Mana và hồi 4 Mana khi lượt người chơi bắt đầu, tối đa 10." },
        { "Watch the enemy intent banner before ending your turn. It previews an attack or skill so you can choose a shield, heal, or control card first.", "Hãy xem biểu ngữ ý đồ của địch trước khi kết thúc lượt. Biểu ngữ báo trước đòn đánh hoặc kỹ năng để bạn chọn thẻ tạo khiên, hồi máu hoặc khống chế phù hợp." },
        { "Shield absorbs incoming damage. Burn and Poison deal damage over time; Stun and Freeze can make you lose a turn. Stun Cleanse removes Stun, Purification removes Burn and Poison, and Immunity blocks harmful effects.", "Khiên hấp thụ sát thương nhận vào. Thiêu đốt và Trúng độc gây sát thương theo thời gian; Choáng và Đóng băng có thể khiến bạn mất lượt. Thẻ Giải Choáng loại bỏ Choáng, Thanh Tẩy loại bỏ Thiêu đốt và Trúng độc, còn Miễn Nhiễm chặn hiệu ứng bất lợi." },
        { "Exit", "Thoát" }, { "Back to pause", "Về menu tạm dừng" },
        { "Stay in battle", "Ở lại trận" }, { "Exit to map", "Về bản đồ" },
        { "Esc  ·  Continue", "Esc  ·  Tiếp tục" },
        { "Return to the map?\nProgress in this battle will be lost.", "Quay về bản đồ?\nTiến độ trong trận hiện tại sẽ mất." },
        { "Camera shake   ·   ON", "Rung camera   ·   BẬT" }, { "Camera shake   ·   OFF", "Rung camera   ·   TẮT" },
        { "VICTORY", "CHIẾN THẮNG" }, { "DEFEAT", "THẤT BẠI" }, { "REWARDS", "PHẦN THƯỞNG" },
        { "Difficulty", "Độ khó" }, { "SELECT MAP", "CHỌN BẢN ĐỒ" }, { "SELECT STAGE", "CHỌN MÀN" },
        { "DECK", "BỘ BÀI" }, { "EQUIP", "TRANG BỊ" }, { "UNEQUIP", "GỠ TRANG BỊ" },
        { "SKIP", "BỎ QUA" }, { "CONFIRM", "XÁC NHẬN" }, { "Guest", "Khách" },
        { "Username", "Tên đăng nhập" }, { "Password", "Mật khẩu" },
        { "Choose a local profile or play as guest.", "Chọn hồ sơ cục bộ hoặc chơi với tư cách khách." },
        { "Username or password does not match.", "Tên đăng nhập hoặc mật khẩu không đúng." },
        { "That local username already exists.", "Tên đăng nhập này đã tồn tại." },
        { "Cannot read or write this local account.", "Không thể đọc hoặc lưu tài khoản cục bộ này." },
        { "Use 3–24 letters, numbers, underscores or hyphens.", "Dùng 3–24 chữ cái, chữ số, dấu gạch dưới hoặc dấu gạch ngang." },
        { "Use a password with 8–128 characters.", "Dùng mật khẩu từ 8 đến 128 ký tự." },
        { "TREASURY", "KHO BẠC" }, { "EXCHANGE", "ĐỔI TIỀN" }, { "BUY GEMS", "NẠP NGỌC" },
        { "Small Exchange", "Gói đổi nhỏ" }, { "Medium Exchange", "Gói đổi vừa" }, { "Large Exchange", "Gói đổi lớn" },
        { "Gem Pouch", "Túi ngọc" }, { "Gem Cache", "Hòm ngọc" }, { "Gem Chest", "Rương ngọc" },
        { "Unavailable", "Không khả dụng" }, { "Simulate Purchase", "Nạp thử" }, { "Confirm Exchange", "Xác nhận đổi tiền" },
        { "Select an offer", "Chọn một gói" }, { "Select a valid offer.", "Hãy chọn một gói hợp lệ." },
        { "Cost  —", "Chi phí  —" }, { "Receive  —", "Nhận  —" }, { "Price unavailable", "Chưa có giá" },
        { "No wallet transactions yet.", "Chưa có giao dịch." },
        { "Back to Lobby", "Quay về sảnh" }, { "Quest Journal", "Nhật ký nhiệm vụ" },
        { "Objective progress", "Tiến độ mục tiêu" },
        { "Claim Reward", "Nhận thưởng" }, { "Reward Claimed", "Đã nhận thưởng" },
        { "Objective Incomplete", "Chưa hoàn thành mục tiêu" },
        { "Ready to claim", "Sẵn sàng nhận" },
        { "This reward is already in your wallet.", "Phần thưởng này đã có trong ví của bạn." },
        { "Objective complete. Your reward is ready.", "Đã hoàn thành mục tiêu. Phần thưởng đang chờ bạn." },
        { "TEST", "THỬ" },
        { "Gem purchases are currently unavailable.", "Hiện chưa thể nạp ngọc." },
        { "Payments are unavailable in this build.", "Bản game này chưa hỗ trợ thanh toán." },
        { "TEST MODE   ·   No real money will be charged.", "CHẾ ĐỘ THỬ   ·   Không thu tiền thật." },
        { "Simulation only. No card or payment details are collected.", "Chỉ mô phỏng. Không thu thập thông tin thanh toán." },
        { "Review the cost and amount before confirming.", "Kiểm tra chi phí và số lượng trước khi xác nhận." },
        { "Sign in at the main menu to test a purchase.", "Đăng nhập ở menu chính để thử nạp ngọc." },
        { "Your Gem balance is full.", "Số dư ngọc đã đạt giới hạn." },
        { "Your Coin balance is full.", "Số dư xu đã đạt giới hạn." },
        { "Your profile changed. Review the offer again.", "Hồ sơ đã đổi. Hãy kiểm tra lại gói giao dịch." },
        { "Could not save the wallet. Try again.", "Không thể lưu ví. Hãy thử lại." },
        { "Purple Mist Forest", "Rừng Sương Tím" }, { "Graveyard Card", "Nghĩa Địa Thẻ Bài" },
        { "Chaos Gate", "Cổng Hỗn Mang" }, { "Frostbound Crossing", "Lối Qua Băng Giá" },
        { "Frostworks", "Xưởng Băng" }, { "Blizzard Spire", "Tháp Bão Tuyết" }, { "Chaos Rift", "Khe Nứt Hỗn Mang" },
        { "Attack", "Tấn công" }, { "Defense", "Phòng thủ" }, { "Heal", "Hồi máu" },
        { "Focus", "Tập trung" }, { "Chaos", "Hỗn mang" }, { "Support", "Hỗ trợ" }, { "Effect", "Hiệu ứng thẻ" },
        { "Fire", "Hỏa" }, { "Water", "Thủy" }, { "Earth", "Thổ" }, { "Wood", "Mộc" }, { "Metal", "Kim" },
        { "Common", "Thường gặp" }, { "Rare", "Hiếm" }, { "Epic", "Sử thi" }, { "Legendary", "Huyền thoại" },
        { "Normal Attack", "Đánh thường" }, { "Critical Strike", "Đòn chí mạng" },
        { "Arrow Rain", "Mưa tên" }, { "Freeze Breath", "Hơi thở băng" },
        { "Glacier Pounce", "Vồ băng" }, { "Frost Cannon", "Pháo băng" },
        { "ICE SPECIAL", "KỸ NĂNG BĂNG" }, { "ICE STRIKE", "ĐÒN BĂNG" },
        { "Back to Shop", "Về cửa hàng" }, { "Exchange Coins", "Đổi xu" },
        { "Order summary", "Tóm tắt giao dịch" }, { "Clear selection", "Bỏ chọn" },
        { "Recent activity", "Giao dịch gần đây" }, { "Hard locked: earn 3 stars on Normal", "Độ khó Khó mở khi đạt 3 sao ở độ Thường" },
        { "[Enter] Play  [Esc] Close  [1][2][3] Difficulty", "[Enter] Chơi  [Esc] Đóng  [1][2][3] Độ khó" },
        { "Ice", "Băng giá" }, { "Awakened", "Thức tỉnh" },
        { "ROUND:", "VÒNG:" }, { "PHASE:", "DẠNG:" },
        { "Damage", "Sát thương" }, { "Shield", "Khiên" }, { "Status", "Trạng thái" }, { "Duration", "Thời lượng" },
        { "EQUIPPED", "ĐÃ TRANG BỊ" }, { "COLLECTION", "BỘ SƯU TẬP" }, { "WARDROBE", "TỦ ĐỒ" },
        { "REWARD", "PHẦN THƯỞNG TRẬN" }, { "SCORE", "ĐIỂM" }, { "DECK FULL", "BỘ BÀI ĐÃ ĐẦY" },
        { "STUNNED - USE CLEANSE", "ĐANG CHOÁNG - DÙNG THẺ GIẢI CHOÁNG" },
        { "FROZEN - CANNOT PLAY", "ĐANG ĐÓNG BĂNG - KHÔNG THỂ DÙNG THẺ" },
        { "NOT ENOUGH MANA", "KHÔNG ĐỦ NĂNG LƯỢNG" }, { "FROZEN", "ĐANG ĐÓNG BĂNG" },
        { "CRITICAL", "CHÍ MẠNG" }, { "BLOCKED", "ĐÃ CHẶN" },
        { "Again", "Chơi lại trận" }, { "Reset card", "Đặt lại bài" }, { "Option", "Tùy chọn" },
        { "ALL", "TẤT CẢ" }, { "HIGH", "CAO" }, { "EXTREME", "CỰC CAO" }, { "DROP", "RƠI THẺ" },
        { "Metal Summon", "Triệu hồi hệ Kim" }, { "Featured cards", "Thẻ nổi bật" }, { "Drop rates", "Tỷ lệ rơi" },
        { "Choose a card to see its skill. Use Gems to summon.", "Chọn thẻ để xem kỹ năng. Dùng ngọc để triệu hồi." },
        { "Summon ×1", "Triệu hồi ×1" }, { "Summon ×10", "Triệu hồi ×10" },
        { "Summoning is unavailable.", "Triệu hồi hiện không khả dụng." }, { "The summon catalog is unavailable.", "Danh sách thẻ triệu hồi hiện không khả dụng." },
        { "Could not save the summon. No Gems were spent; try again.", "Không lưu được lượt triệu hồi. Ngọc chưa bị trừ; hãy thử lại." },
        { "Could not save the purchase. No currency was spent; try again.", "Không lưu được giao dịch. Tiền chưa bị trừ; hãy thử lại." },
        { "Not enough Coins.", "Không đủ Coin." }, { "Not enough Gems.", "Không đủ Gem." },
        { "Card inventory is full.", "Kho thẻ đã đầy." }, { "This sale has ended.", "Đợt bán này đã kết thúc." },
        { "Purchase unavailable.", "Giao dịch hiện không khả dụng." },
        { "1 card revealed", "Đã lật 1 thẻ" },
        { "SUMMONING…", "ĐANG TRIỆU HỒI…" }, { "Select any revealed card to inspect it.", "Chọn một thẻ đã lật để xem chi tiết." },
        { "BATTLE", "CHIẾN ĐẤU" }, { "PLAYER TURN", "LƯỢT CỦA BẠN" }, { "ENEMY TURN", "LƯỢT CỦA ĐỊCH" },
        { "NEW GAME", "TRÒ CHƠI MỚI" }, { "LOBBY", "SẢNH CHÍNH" }, { "LEVEL SELECT", "CHỌN CẤP ĐỘ" },
        { "DAMAGE DEALT", "SÁT THƯƠNG GÂY RA" }, { "DAMAGE TAKEN", "SÁT THƯƠNG ĐÃ NHẬN" },
        { "ENEMIES DEFEATED", "KẺ ĐỊCH ĐÃ HẠ" }, { "CLAIM", "NHẬN THƯỞNG" }, { "Claimed", "Đã nhận" },
        { "STAGE CLEAR", "HOÀN THÀNH MÀN" }, { "BATTLE RESULTS", "KẾT QUẢ TRẬN ĐẤU" },
        { "CARD RECEIVED", "ĐÃ NHẬN THẺ" }, { "Added to Collection", "Đã thêm vào Bộ sưu tập" },
        { "SAVE GAME", "LƯU TRÒ CHƠI" }, { "LOAD GAME", "TẢI TRÒ CHƠI" },
        { "CONFIRM PURCHASE", "XÁC NHẬN MUA" }, { "Insufficient funds", "Không đủ tiền" },
        { "Stun Cleanse", "Giải Choáng" }, { "Skill", "Kỹ năng" },
        { "Main Quests", "Các nhiệm vụ chính" }, { "Side Quests", "Các nhiệm vụ phụ" },
        { "MAIN QUEST", "NHIỆM VỤ CHÍNH" }, { "SIDE QUEST", "NHIỆM VỤ PHỤ" },
        { "Locked", "Đang khóa" }, { "In progress", "Đang thực hiện" }, { "Ready", "Sẵn sàng nhận" },
        { "Open map", "Mở bản đồ" }, { "Open ice map", "Mở bản đồ băng" },
        { "Open shop", "Mở cửa hàng" }, { "Open summons", "Mở triệu hồi" },
        { "No quests available", "Chưa có nhiệm vụ" },
        { "Reward already claimed.", "Bạn đã nhận phần thưởng này." },
        { "Complete the objective first.", "Hãy hoàn thành mục tiêu trước." },
        { "First Summon", "Lần đầu triệu hồi" }, { "Summoner's Circle", "Vòng tròn triệu hồi" },
        { "Growing Collection", "Mở rộng bộ sưu tập" }, { "Proven in Battle", "Thử sức chiến đấu" },
        { "Road of Stars", "Con đường sao" }, { "Frozen Frontier", "Biên giới băng giá" }, { "On the Rise", "Ngày một mạnh hơn" },
        { "Summon one card from the Metal Summon event.", "Triệu hồi một thẻ trong sự kiện triệu hồi hệ Kim." },
        { "Summon ten cards in total. Both summon buttons count.", "Triệu hồi tổng cộng mười thẻ. Cả hai nút triệu hồi đều được tính." },
        { "Own eight different cards. Extra copies do not count.", "Sở hữu tám thẻ khác nhau. Bản sao không được tính." },
        { "Win five battles. Replaying cleared islands counts.", "Thắng năm trận. Chơi lại đảo đã vượt qua vẫn được tính." },
        { "Earn twelve stars across the islands. Only your best result per island counts.", "Kiếm mười hai sao từ các đảo. Mỗi đảo chỉ tính thành tích tốt nhất." },
        { "Clear all three islands in the Ice region.", "Vượt qua cả ba đảo ở vùng Băng Giá." },
        { "Reach player level five by winning battles.", "Thắng các trận đánh để đạt cấp năm." },
        { "FROST SHOT", "PHÁT BẮN BĂNG" }, { "FROST ARROW RAIN", "MƯA TÊN BĂNG" },
        { "FROST CRITICAL", "CHÍ MẠNG BĂNG" }, { "ENEMY ACTION", "HÀNH ĐỘNG CỦA ĐỊCH" },
        { "GUARDED", "ĐÃ ĐỠ ĐÒN" }, { "HP FULL", "ĐẦY HP" },
        { "SHOW ALL CARDS", "HIỆN TẤT CẢ THẺ" }, { "LEGENDARY SALE", "ĐỢT BÁN THẺ HUYỀN THOẠI" },
        { "Enti and Florence", "Enti và Florence" }
    };

    public static bool IsVietnamese => PlayerPrefs.GetInt(LanguageKey, 0) == 1;

    private static readonly Dictionary<string, (string Name, string Description)> CardCopy = new()
    {
        ["earth_binding"] = ("Trói Đất", "Deal 12 damage, pull and root a melee enemy for 1 turn."),
        ["earth_curse"] = ("Lời Nguyền Đất", "Remove 18 HP; break Shield. Target takes +25% card damage for 1 turn."),
        ["earth_rock_throw"] = ("Ném Đá", "Throw a rock that deals 26 damage on impact."),
        ["earth_stone_shield"] = ("Khiên Đá", "Gain a shield that absorbs 35 damage."),
        ["fire_burning_magic"] = ("Hỏa Thuật", "Deal 20 damage and burn for 4 damage per turn for 3 turns."),
        ["fire_duo_slash"] = ("Song Trảm", "Strike twice for 16 damage per hit."),
        ["fire_fireball"] = ("Cầu Lửa", "Launch a fireball that deals 18 damage on impact."),
        ["fire_flame_slash"] = ("Hỏa Trảm", "Dash forward and strike for 12 damage."),
        ["metal_summon_kuriana"] = ("Triệu Hồi Kuriana", "Disable enemy skills for 2 turns. The enemy can still attack normally."),
        ["metal_summon_lisa"] = ("Triệu Hồi Lisa", "Lisa revives the player with 35% max HP before defeat."),
        ["metal_summon_mephiles"] = ("Triệu Hồi Mephiles", "Mephiles blocks one physical attack."),
        ["metal_summon_nala"] = ("Triệu Hồi Nala", "Nala fires three arrows, then leaves the battle."),
        ["water_immunity"] = ("Miễn Nhiễm", "Become immune to harmful effects for 2 turns."),
        ["water_purification"] = ("Thanh Tẩy", "Remove Burn and Poison from the player."),
        ["water_stun_cleanse"] = ("Giải Choáng", "Remove Stun. This card can be played while stunned."),
        ["water_time_stop"] = ("Ngưng Đọng Thời Gian", "The enemy skips 1 action."),
        ["wood_greater_heal"] = ("Đại Hồi Phục", "Restore 20% max HP."),
        ["wood_immortality"] = ("Bất Tử", "Your HP cannot fall below 1 for 1 turn."),
        ["wood_minor_heal"] = ("Tiểu Hồi Phục", "Restore 10% max HP."),
        ["wood_regeneration"] = ("Tái Sinh", "Restore 8% max HP per turn for 3 turns.")
    };

    private static readonly Dictionary<string, string> VietnameseCardDescriptions = new()
    {
        ["earth_binding"] = "Gây 12 sát thương, kéo và trói chân kẻ địch cận chiến trong 1 lượt.",
        ["earth_curse"] = "Trừ 18 HP, phá Khiên. Địch nhận thêm 25% sát thương thẻ trong 1 lượt.",
        ["earth_rock_throw"] = "Ném đá, gây 26 sát thương khi trúng.",
        ["earth_stone_shield"] = "Tạo khiên hấp thụ 35 sát thương.",
        ["fire_burning_magic"] = "Gây 20 sát thương và thiêu đốt 4 sát thương mỗi lượt trong 3 lượt.",
        ["fire_duo_slash"] = "Chém hai nhát liên tiếp, mỗi nhát gây 16 sát thương.",
        ["fire_fireball"] = "Phóng cầu lửa, gây 18 sát thương khi trúng.",
        ["fire_flame_slash"] = "Lao tới chém lửa, gây 12 sát thương.",
        ["metal_summon_kuriana"] = "Khóa kỹ năng của địch trong 2 lượt. Địch vẫn có thể đánh thường.",
        ["metal_summon_lisa"] = "Lisa hồi sinh người chơi với 35% HP tối đa trước khi thua trận.",
        ["metal_summon_mephiles"] = "Mephiles chặn một đòn đánh vật lý.",
        ["metal_summon_nala"] = "Nala bắn ba mũi tên rồi rời trận.",
        ["water_immunity"] = "Miễn nhiễm hiệu ứng bất lợi trong 2 lượt.",
        ["water_purification"] = "Giải thiêu đốt và trúng độc cho người chơi.",
        ["water_stun_cleanse"] = "Giải choáng. Có thể dùng thẻ này khi đang bị choáng.",
        ["water_time_stop"] = "Kẻ địch mất 1 lượt hành động.",
        ["wood_greater_heal"] = "Hồi 20% HP tối đa.",
        ["wood_immortality"] = "HP của bạn không giảm dưới 1 trong 1 lượt.",
        ["wood_minor_heal"] = "Hồi 10% HP tối đa.",
        ["wood_regeneration"] = "Hồi 8% HP tối đa mỗi lượt trong 3 lượt."
    };

    public static string CardName(CardData card) =>
        IsVietnamese && !string.IsNullOrEmpty(card.cardID) && CardCopy.TryGetValue(card.cardID, out var copy)
            ? copy.Name : card.cardName;

    public static string CardDescription(CardData card, bool useAuthoredVietnamese = false)
    {
        if (string.IsNullOrEmpty(card.cardID)) return card.description;
        if (IsVietnamese)
            return !useAuthoredVietnamese && VietnameseCardDescriptions.TryGetValue(card.cardID, out string text)
                ? text : card.description;
        return CardCopy.TryGetValue(card.cardID, out var copy) ? copy.Description : card.description;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (instance != null) return;
        var root = new GameObject("Luna Localization");
        instance = root.AddComponent<LunaLocalization>();
        DontDestroyOnLoad(root);
    }

    private void Awake()
    {
        if (instance != null && instance != this) { Destroy(gameObject); return; }
        instance = this;
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
        TMPro_EventManager.TEXT_CHANGED_EVENT.Add(OnTmpTextChanged);
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
        TMPro_EventManager.TEXT_CHANGED_EVENT.Remove(OnTmpTextChanged);
        if (instance == this) instance = null;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode) => StartCoroutine(TranslateAfterUiBuild(scene));

    private void OnSceneUnloaded(Scene scene)
    {
        textOrigins.Clear();
        personalLabels.RemoveWhere(label => label == null);
    }

    private void OnTmpTextChanged(UnityEngine.Object changed)
    {
        // Defer writes until outside the TMP mesh rebuild callback.
        if (changed is TMP_Text label && CanTranslate(label) &&
            (!textOrigins.TryGetValue(label.GetInstanceID(), out var last) || label.text != last.Rendered))
            pendingLabels.Add(label);
    }

    private void LateUpdate()
    {
        foreach (TMP_Text label in pendingLabels)
            if (CanTranslate(label)) ApplyText(label);
        pendingLabels.Clear();
    }

    public static void SetPersonalText(TMP_Text label, string value)
    {
        if (label == null) return;
        personalLabels.Add(label);
        label.text = value;
    }

    private static bool CanTranslate(TMP_Text label)
    {
        if (label == null || personalLabels.Contains(label) || IsTutorial(label.transform)) return false;
        TMP_InputField input = label.GetComponentInParent<TMP_InputField>(true);
        return input == null || input.textComponent != label;
    }

    internal static bool IsTutorial(Transform node)
    {
        if (node.gameObject.scene.name.IndexOf("Tutorial", StringComparison.OrdinalIgnoreCase) >= 0) return true;
        for (; node != null; node = node.parent)
            if (node.name.IndexOf("Tutorial", StringComparison.OrdinalIgnoreCase) >= 0) return true;
        return false;
    }

    private IEnumerator TranslateAfterUiBuild(Scene scene)
    {
        yield return null;
        yield return new WaitForEndOfFrame();
        TranslateScene(scene);
    }

    public static void SetVietnamese(bool vietnamese)
    {
        PlayerPrefs.SetInt(LanguageKey, vietnamese ? 1 : 0);
        PlayerPrefs.Save();
        if (instance != null)
            for (int i = 0; i < SceneManager.sceneCount; i++)
                instance.TranslateScene(SceneManager.GetSceneAt(i));
        LanguageChanged?.Invoke();
    }

    public static string Translate(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return value;
        return Translate(value, IsVietnamese);
    }

    public static string Translate(string value, bool vietnamese)
    {
        if (string.IsNullOrWhiteSpace(value)) return value;
        if (vietnamese)
        {
            if (EnglishToVietnamese.TryGetValue(value, out string translated)) return MatchCase(value, translated);
        }
        else
            foreach (var pair in EnglishToVietnamese)
                if (string.Equals(pair.Value, value, StringComparison.OrdinalIgnoreCase)) return MatchCase(value, pair.Key);
        return TranslateDynamic(value, vietnamese);
    }

    private static string MatchCase(string source, string translation) =>
        source == source.ToUpperInvariant() ? translation.ToUpperInvariant() : translation;

    private static readonly (Regex English, string Vietnamese, Regex VietnamesePattern, string EnglishCopy)[] DynamicCopy =
    {
        Rule(@"Round (\d+): (.+)", "Vòng $1: $2", @"Vòng (\d+): (.+)", "Round $1: $2"),
        Rule(@"Enemy: (\d+)% HP · (\d+)% damage", "Địch: $1% HP · $2% sát thương", @"Địch: (\d+)% HP · (\d+)% sát thương", "Enemy: $1% HP · $2% damage"),
        Rule(@"Card drop: (\d+)% per win", "Rơi thẻ: $1% mỗi trận thắng", @"Rơi thẻ: (\d+)% mỗi trận thắng", "Card drop: $1% per win"),
        Rule(@"Easy (\d+)/3   •   Normal (\d+)/3   •   Hard (\d+)/3", "Dễ $1/3   •   Thường $2/3   •   Khó $3/3",
            @"Dễ (\d+)/3   •   Thường (\d+)/3   •   Khó (\d+)/3", "Easy $1/3   •   Normal $2/3   •   Hard $3/3"),
        Rule(@"Owned (\d+/\d+)", "Sở hữu $1", @"Sở hữu (\d+/\d+)", "Owned $1"),
        Rule(@"LEVEL (\d+)", "CẤP $1", @"CẤP (\d+)", "LEVEL $1"),
        Rule(@"Exchange rate   ·   1 Gem = (.+) Coin", "Tỷ giá   ·   1 ngọc = $1 xu", @"Tỷ giá   ·   1 ngọc = (.+) xu", "Exchange rate   ·   1 Gem = $1 Coin"),
        Rule(@"Test price  (.+)", "Giá thử  $1", @"Giá thử  (.+)", "Test price  $1"),
        Rule(@"Spend  (.+) Gems", "Dùng  $1 ngọc", @"Dùng  (.+) ngọc", "Spend  $1 Gems"),
        Rule(@"Receive  (.+) Coin", "Nhận  $1 xu", @"Nhận  (.+) xu", "Receive  $1 Coin"),
        Rule(@"Receive  (.+) test Gems", "Nhận  $1 ngọc thử", @"Nhận  (.+) ngọc thử", "Receive  $1 test Gems"),
        Rule(@"Receive  (.+) Gems", "Nhận  $1 ngọc", @"Nhận  (.+) ngọc", "Receive  $1 Gems"),
        Rule(@"Gem balance after  (.+)", "Số dư ngọc sau giao dịch  $1", @"Số dư ngọc sau giao dịch  (.+)", "Gem balance after  $1"),
        Rule(@"After exchange  (.+) Gems  /  (.+) Coin", "Sau khi đổi  $1 ngọc  /  $2 xu",
            @"Sau khi đổi  (.+) ngọc  /  (.+) xu", "After exchange  $1 Gems  /  $2 Coin"),
        Rule(@"Test purchase  ·  \+(.+) Gems  ·  No payment", "Nạp thử  ·  +$1 ngọc  ·  Không thu tiền",
            @"Nạp thử  ·  \+(.+) ngọc  ·  Không thu tiền", "Test purchase  ·  +$1 Gems  ·  No payment"),
        Rule(@"Gem exchange  ·  (.+) Gems  ·  \+(.+) Coin", "Đổi ngọc  ·  $1 ngọc  ·  +$2 xu",
            @"Đổi ngọc  ·  (.+) ngọc  ·  \+(.+) xu", "Gem exchange  ·  $1 Gems  ·  +$2 Coin"),
        Rule(@"You need (.+) more Gems\.", "Bạn cần thêm $1 ngọc.", @"Bạn cần thêm (.+) ngọc\.", "You need $1 more Gems."),
        Rule(@"\+(.+) test Gems added\. No payment was made\.", "Đã thêm $1 ngọc thử. Không thu tiền.",
            @"Đã thêm (.+) ngọc thử\. Không thu tiền\.", "+$1 test Gems added. No payment was made."),
        Rule(@"Exchange complete\. \+(.+) Coin\.", "Đổi thành công. +$1 xu.", @"Đổi thành công\. \+(.+) xu\.", "Exchange complete. +$1 Coin."),
        Rule(@"([\d,.]+) Gems", "$1 ngọc", @"([\d,.]+) ngọc", "$1 Gems"),
        Rule(@"([\d,.]+) Coin", "$1 xu", @"([\d,.]+) xu", "$1 Coin"),
        Rule(@"Signed in as (.+)\.", "Đã đăng nhập với tên $1.", @"Đã đăng nhập với tên (.+)\.", "Signed in as $1."),
        Rule(@"Ownership limit reached\. Converted to (\d+) Coin\.", "Đã đạt giới hạn sở hữu. Quy đổi thành $1 xu.",
            @"Đã đạt giới hạn sở hữu\. Quy đổi thành (\d+) xu\.", "Ownership limit reached. Converted to $1 Coin."),
        Rule(@"Cards at their ownership limit convert to (\d+) Coin\.", "Thẻ đã đạt giới hạn sở hữu sẽ đổi thành $1 xu.",
            @"Thẻ đã đạt giới hạn sở hữu sẽ đổi thành (\d+) xu\.", "Cards at their ownership limit convert to $1 Coin."),
        Rule(@"Duplicate cards convert to (\d+) Coin each\.", "Thẻ trùng đổi thành $1 xu mỗi thẻ.",
            @"Thẻ trùng đổi thành (\d+) xu mỗi thẻ\.", "Duplicate cards convert to $1 Coin each."),
        Rule(@"Not enough Gems · (\d+) required, ([\d,.]+) available\.", "Không đủ ngọc · cần $1, hiện có $2.",
            @"Không đủ ngọc · cần (\d+), hiện có ([\d,.]+)\.", "Not enough Gems · $1 required, $2 available."),
        Rule(@"(\d+) rewards   ·   \+(\d+) Coin", "$1 phần thưởng   ·   +$2 xu",
            @"(\d+) phần thưởng   ·   \+(\d+) xu", "$1 rewards   ·   +$2 Coin"),
        Rule(@"(\d+) ready", "$1 sẵn sàng", @"(\d+) sẵn sàng", "$1 ready"),
        Rule(@"ENERGY: (\d+) / (\d+)", "NĂNG LƯỢNG: $1 / $2", @"NĂNG LƯỢNG: (\d+) / (\d+)", "ENERGY: $1 / $2"),
        Rule(@"Lv\. (\d+)     EXP (\d+)/(\d+)     Coin (\d+)     Stars (\d+)/(\d+)",
            "CẤP $1     EXP $2/$3     XU $4     SAO $5/$6",
            @"CẤP (\d+)     EXP (\d+)/(\d+)     XU (\d+)     SAO (\d+)/(\d+)",
            "Lv. $1     EXP $2/$3     Coin $4     Stars $5/$6"),
        Rule(@"(\d+) cards revealed", "Đã lật $1 thẻ", @"Đã lật (\d+) thẻ", "$1 cards revealed"),
        Rule(@"CAPACITY (\d+/\d+)", "SỨC CHỨA $1", @"SỨC CHỨA (\d+/\d+)", "CAPACITY $1"),
        Rule(@"Reach player level (\d+)\.", "Đạt cấp $1.", @"Đạt cấp (\d+)\.", "Reach player level $1."),
        Rule(@"(\d+) DMG", "$1 SÁT THƯƠNG", @"(\d+) SÁT THƯƠNG", "$1 DMG"),
        Rule(@"(\d+) HITS", "$1 ĐÒN", @"(\d+) ĐÒN", "$1 HITS"),
        Rule(@"CRIT -(\d+)", "CHÍ MẠNG -$1", @"CHÍ MẠNG -(\d+)", "CRIT -$1"),
        Rule(@"UP TO (\d+) DMG", "TỐI ĐA $1 SÁT THƯƠNG", @"TỐI ĐA (\d+) SÁT THƯƠNG", "UP TO $1 DMG"),
        Rule(@"FREEZE (\d+)T", "BĂNG $1 LƯỢT", @"BĂNG (\d+) LƯỢT", "FREEZE $1T"),
        Rule(@"(\d+)% FREEZE", "$1% ĐÓNG BĂNG", @"(\d+)% ĐÓNG BĂNG", "$1% FREEZE"),
        Rule(@"BLOCK (\d+)", "CHẶN $1", @"CHẶN (\d+)", "BLOCK $1"),
        Rule(@"REVIVE \+(\d+) HP", "HỒI SINH +$1 HP", @"HỒI SINH \+(\d+) HP", "REVIVE +$1 HP"),
        Rule(@"\+(\d+) SHIELD", "+$1 KHIÊN", @"\+(\d+) KHIÊN", "+$1 SHIELD"),
        Rule(@"Closes in (\d+:\d+:\d+)", "Đóng sau $1", @"Đóng sau (\d+:\d+:\d+)", "Closes in $1"),
        Rule(@"Opens in (\d+:\d+:\d+)", "Mở sau $1", @"Mở sau (\d+:\d+:\d+)", "Opens in $1")
    };

    private static (Regex, string, Regex, string) Rule(string en, string vi, string viPattern, string enCopy) =>
        (new Regex(@"\A" + en + @"\z"), vi, new Regex(@"\A" + viPattern + @"\z"), enCopy);

    private static string TranslateDynamic(string value, bool vietnamese)
    {
        if (value.IndexOf('\n') >= 0)
        {
            string[] lines = value.Split('\n');
            for (int i = 0; i < lines.Length; i++) lines[i] = Translate(lines[i], vietnamese);
            return string.Join("\n", lines);
        }

        if (value.EndsWith("  [BOSS]", StringComparison.Ordinal) || value.EndsWith("  [TRÙM]", StringComparison.Ordinal))
            return Translate(value.Substring(0, value.Length - 8), vietnamese) + (vietnamese ? "  [TRÙM]" : "  [BOSS]");

        if (value.StartsWith("Phase ", StringComparison.Ordinal) || value.StartsWith("Dạng ", StringComparison.Ordinal))
        {
            int colon = value.IndexOf(": ", StringComparison.Ordinal);
            if (colon >= 0)
            {
                int start = value.IndexOf(' ') + 1;
                return (vietnamese ? "Dạng " : "Phase ") + value.Substring(start, colon - start)
                    + ": " + Translate(value.Substring(colon + 2), vietnamese);
            }
        }

        int fieldSeparator = value.IndexOf(": ", StringComparison.Ordinal);
        if (fieldSeparator >= 0)
        {
            string field = value.Substring(0, fieldSeparator);
            string fieldValue = value.Substring(fieldSeparator + 2);
            if (field is "Damage" or "Shield" or "Heal" or "Status" or "Duration" or "Owned" or "Difficulty" or "DIFFICULTY" or
                "Sát thương" or "Khiên" or "Hồi máu" or "Trạng thái" or "Thời lượng" or "Sở hữu" or "Độ khó" or "ĐỘ KHÓ")
                return Translate(field, vietnamese) + ": " + Translate(fieldValue, vietnamese);
        }

        foreach (var rule in DynamicCopy)
        {
            Regex pattern = vietnamese ? rule.English : rule.VietnamesePattern;
            if (pattern.IsMatch(value))
                return pattern.Replace(value, vietnamese ? rule.Vietnamese : rule.EnglishCopy);
        }
        foreach (string separator in CompoundSeparators)
            if (value.IndexOf(separator, StringComparison.Ordinal) >= 0)
                return string.Join(separator, Array.ConvertAll(value.Split(new[] { separator }, StringSplitOptions.None),
                    part => Translate(part, vietnamese)));
        return value;
    }

    private static readonly string[] CompoundSeparators = { "  ·  ", "  •  " };

    private void ApplyText(TMP_Text label)
    {
        int key = label.GetInstanceID();
        string current = label.text;
        string source = textOrigins.TryGetValue(key, out var last) && current == last.Rendered ? last.Source : current;
        string translated = Translate(source);
        if (source != translated || textOrigins.ContainsKey(key)) textOrigins[key] = (source, translated);
        if (translated != current) label.text = translated;
    }

    private void TranslateScene(Scene scene)
    {
        if (!scene.IsValid() || !scene.isLoaded) return;
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (TMP_Text label in root.GetComponentsInChildren<TMP_Text>(true))
                if (CanTranslate(label)) ApplyText(label);
            foreach (Text label in root.GetComponentsInChildren<Text>(true))
                if (!IsTutorial(label.transform) && label.GetComponentInParent<InputField>(true) == null)
                    label.text = Translate(label.text);
        }
    }
}
