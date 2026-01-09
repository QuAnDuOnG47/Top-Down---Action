// using UnityEngine;

// public class FireBulletBoss : BaseSkillBoss
// {
//     // du lieu cau hinh cho skill duoc doc tu file config
//     public override SkillConfig config => new SkillConfig
//     {
//         CoolDownDuration =10f,
//         Duration = 3f,
//         DamagePerTick = 10,
//         Range = 15f
//     };

//     private float activeTimer = 0 ;
//     public override void StartSkill()
//     {
//         Owner.AI.EnterState(BossState.CastingSkill); // boss chuyen sang trang thai sd skill
//         VisualsManager.PlayerEffect("FireBulletBoss" , Owner.MouthPosition); // kich hoat hieu ung hinh anh

//         _activeTimer = config.Duration; // dem nguoc thoi gian thi trien
//         Console.WriteLine($"{Owner.Name}");
//     }

//     protected override void OnSkillUpdate(float deltaTime)
//     {
//         // chi chay logic khi skill dang duoc phat trien 
//         if(activeTimer > 0)
//         {
//             activeTimer -= deltaTime;

//             if (CheckDamageTick(deltaTime)) // logic gay st lien tuc
//             {
//                 Owner.DealDamage(currentTarget,config.DamagePerTick); // ham gay st lien tuc
//             }
//             if(activeTimer <= 0)
//             {
//                 EndSkill();
//             }
//         }
//     }

//     protected override void OnSkillEnd()
//     {
//         VisualManager.StopEffect("FireBulletBoss"); // tat hieu ung hinh anh
//         Owner.Ai.EnterState(BossState.Idle);

//         Console.WriteLine("Ket thuc skill");
//     }

//     private bool CheckDamageTick(float deltaTime){return true;}
// }
