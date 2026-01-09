// using UnityEngine;


// public abstract class BaseSkillBoss : ISkillBoss
// {

//     protected BossControll Owner; // tham chieu den boss so huu skill
//     protected ITarget currentTarget; //tham chieu den player
//     private float coolDownTime; //thoi gian hoi chieu

//     public abstract SkillConfig config{get;} 
//     public bool IsReady => coolDownTime <= 0;

//     public void Initialize(BossControll boss , ITarget target)
//     {
//         Owner = boss;
//         currentTarget = target;

//     }   

//     public void UpdateSkill(float deltaTime)
//     {
//         if(coolDownTime > 0)
//         {
//             coolDownTime -= deltaTime ; // dem nguoc thoi gian hoi chieu
//         }
//         OnSkillUpdate(deltaTime); //phuong thuc cap nhat thoi gian hoi chieu cua tung chieu
//     }

//     public void EndSkill()
//     {
//         coolDownTime = config.CoolDownDuration;
//         OnSkillEnd(); // phuong thuc ket thuc skill
//     }

//     public abstract void StartSkill(); // phuong thuc truu tuong bat buoc skill phai trien khai logic rieng

//     protected virtual void OnSkillUpdate(float deltaTime){}// 2 phuong thuc de skill tuy chinh
//     protected virtual void OnSkillEnd(){}
// }
