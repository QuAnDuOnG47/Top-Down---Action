// using UnityEngine;
// using System.Collections.Generic;

// public class BossAI : MonoBehaviour
// {
//     private BossControll boss ;
//     private ISkillBoss[] availabelSkill ;

//     public void DecideNextAction()
//     {   
//         // uu tien trang thai phong thu
//         if(boss.Health < boss.MaxHealth * 0.25f)
//         {
//             UserDefensiverskill(); // hp thap uu tien skill phong thu
//             return;
//         }

//         // danh sach skill da san sang
//         var readySkill = availabelSkill.Where(s => s.IsReady).ToList();
//         if(readySkill.Count > 0)
//         {
//             ISkillBoss selectedSkill = ChooseSkillByPriority(readySkill); // chon skill dua tren cai gi

//             if(selectedSkill != null)
//             {
//                 // kich hoat skill
//                 boss.currentActiveSkill = selectedSkill ;
//                 selectedSkill.StartSkill(); // goi ham bat dau skill
//                 return;
//             }
//         }
//         boss.AI.EnterState(BossState.MoveToTarget);
//     }

//     private ISkillBoss ChooseSkillByPriority(List<ISkillBoss> skills) 
//     {
//         // Ví dụ: Ưu tiên Skill tầm xa nếu mục tiêu ở xa
//         if (_boss.TargetDistance > 10.0f)
//         {
//             return skills.FirstOrDefault(s => s is FireBreathSkill);
//         }
//         return skills.FirstOrDefault(); // Chọn Skill đầu tiên trong danh sách
//     }
//             public BossAI(BossControll bossController) 
//         {
//             _bossController = bossController;
        
//         }

    
//     }
