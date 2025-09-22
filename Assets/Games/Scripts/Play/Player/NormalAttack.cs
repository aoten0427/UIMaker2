using UnityEngine;

/// <summary>
/// プレイヤー基本攻撃
/// </summary>
public class NormalAttack : DamageBox
{
    private void Awake()
    {
        base.Initialize();
        LifeTime = 0.5f;
        DestroyOnHit = false;
    }

    private void Update()
    {
        UpdateLifeTime();
    }
}
