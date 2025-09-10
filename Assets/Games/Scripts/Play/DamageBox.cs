using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ダメージの範囲
/// </summary>
public class DamageBox : MonoBehaviour
{
    //攻撃者
    Character m_attacker;

    [Header("ダメージ設定")]
    [SerializeField] int m_damage = 10;

    [Header("ダメージボックス設定")]
    [SerializeField] float m_lifeTime = 0.2f;//持続時間
    [SerializeField] float m_interval = 1.0f;//間隔
    [SerializeField] bool m_destroyOnHit = false;//衝突時に消えるか
    [SerializeField] LayerMask m_targetLayers;//当たるもの

    //持続時間計測用
    float m_lifeTimer;
    //当たり判定
    List<Collider2D> hitColliders = new List<Collider2D>();

    protected virtual void Start()
    {
        //キャラクターをターゲットに設定
        m_targetLayers += 1 << LayerMask.NameToLayer("Character");
    }

    protected virtual void Update()
    {
        //持続時間を計測
        m_lifeTimer += Time.deltaTime;
        if (m_lifeTimer > m_lifeTime)
        {
            Destroy(gameObject);
        }
    }


}
