// using UnityEngine;
// using System.Collections.Generic;

// public class BossControll : MonoBehaviour
// {
//    // --- 1. THUỘC TÍNH CƠ BẢN (Stats & Target) ---
//     // Nên dùng float cho Health
//     public string BossName { get; private set; } = "Great Destroyer"; 
//     public float Health { get; private set; }
//     public float MaxHealth { get; private set; } = 50f; 
    
//     // Lớp đại diện cho player (cần được tìm hoặc gán từ Inspector)
//     [SerializeField] private ITarget _initialTarget; 
//     public ITarget CurrentTarget { get; private set; }

//     // --- 2. CÁC HỆ THỐNG LIÊN KẾT ---
//     public BossAI AI { get; private set; } // Sửa lỗi cú pháp, đặt tên biến là 'AI'
//     private readonly List<ISkillBoss> _allSkills = new List<ISkillBoss>(); // Đổi tên thành _allSkills
    
//     // Skill hiện tại đang thi triển
//     public ISkillBoss CurrentActiveSkill { get; set; }

    
//     // -----------------------------------------------------
//     // KHỞI TẠO (Thay thế Constructor bằng Awake/Start)
//     // -----------------------------------------------------
    
//     private void Awake()
//     {
//         // Khởi tạo các giá trị ban đầu
//         Health = MaxHealth;
//         // Gán mục tiêu ban đầu
//         CurrentTarget = _initialTarget; 
        
//         // Khởi tạo hệ thống con
//         // Phải đảm bảo lớp BossAI được định nghĩa
//         // Sử dụng 'this' để truyền tham chiếu đến BossControll này
//         AI = new BossAI(this); 
        
//         // Nạp skill và khởi tạo skill
//         LoadAndInitializeSkills();
//     }

//     private void LoadAndInitializeSkills()
//     {
//         // Khởi tạo các Skill cụ thể và thêm vào danh sách
//         var fireBullet = new FireBulletBoss();
//         // Cần đảm bảo rằng FireBreathSkill có hàm Initialize
//         fireBullet.Initialize(this, CurrentTarget);
//         _allSkills.Add(fireBullet); // Dùng tên biến đã sửa là _allSkills
        
//         // Đưa danh sách Skill này cho AI để quản lý
//         AI.SetAvailableSkills(_allSkills);
//     }
    
//     // -----------------------------------------------------
//     // HÀM UPDATE CỦA UNITY
//     // -----------------------------------------------------

//     private void Update()
//     {
//         // Dùng Time.deltaTime thay vì truyền tham số trong hàm Update của MonoBehaviour
//         float deltaTime = Time.deltaTime; 
        
//         // 1. Cập nhật Skill đang hoạt động (nếu có)
//         if (CurrentActiveSkill != null)
//         {
//             CurrentActiveSkill.UpdateSkill(deltaTime);
//         }
//         else
//         {
//             // 2. Nếu Boss không thi triển Skill, để AI quyết định hành động tiếp theo
//             AI.DecideNextAction();
//         }
//     }
    
//     // --- 3. PHƯƠNG THỨC XỬ LÝ GAMEPLAY ---

//     public void TakeDamage(float amount) // Đã đổi kiểu dữ liệu đầu vào thành float
//     {
//         if (amount <= 0) return;

//         Health -= amount;
        
//         if (Health <= 0)
//         {
//             Die();
//         }
//     }
    
//     public void DealDamage(ITarget target, float amount)
//     {
//         // Logic gây sát thương: Gọi hàm nhận sát thương của Mục tiêu
//         target.TakeDamage(amount); 
//     }

//     private void Die()
//     {
//         Console.WriteLine($"{BossName} đã bị tiêu diệt!"); // Đã đổi tên thuộc tính thành BossName
//         // Hủy đối tượng game sau khi chết
//         Destroy(gameObject); 
//     }
// }
