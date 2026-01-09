using System;
using UnityEngine ;

[Serializable] // Giúp Unity Editor hiển thị trong Inspector (nếu cần)
public class SkillConfig
{
    public float CoolDownDuration;
    public float Duration;
    public int DamagePerTick;
    public float Range;
}