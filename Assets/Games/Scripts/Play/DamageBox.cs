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
    [SerializeField] bool m_destroyOnHit = false;//衝突時に消えるか
    [SerializeField] LayerMask m_targetLayers;//当たるもの

    //持続時間計測用
    float m_lifeTimer;
    //当たり判定
    List<Collider2D> m_hitColliders = new List<Collider2D>();

    //プロパティ
    public Character Attacker { get { return m_attacker; } set { m_attacker = value; } }
    public int Damage { get { return m_damage; }set { m_damage = value; } }
    public float LifeTime { get { return m_lifeTime; }set { m_lifeTime = value; } }
    public bool DestroyOnHit { get { return m_destroyOnHit; } set {  m_destroyOnHit = value; } }

    /// <summary>
    /// 初期化 攻撃対象をCharacterに設定
    /// </summary>
    public virtual void Initialize()
    {
        m_targetLayers += 1 << LayerMask.NameToLayer("Character");
        m_targetLayers += 1 << LayerMask.NameToLayer("Ground");
    }

    /// <summary>
    /// ライフタイム計算
    /// </summary>
    public void UpdateLifeTime()
    {
        //持続時間を計測
        m_lifeTimer += Time.deltaTime;
        if (m_lifeTimer > m_lifeTime)
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// 衝突処理
    /// </summary>
    /// <param name="collision"></param>
    protected void OnTriggerEnter2D(Collider2D collision)
    {

        // 対象レイヤーでなければ無視
        if (((1 << collision.gameObject.layer) & m_targetLayers) == 0) return;
        //すでに当たっているなら無視
        if (m_hitColliders.Contains(collision)) return;
        //hitColliderに追加
        m_hitColliders.Add(collision);


        

        // 相手がキャラクターならダメージを与える
        Character targetCharacter = collision.GetComponent<Character>();
        if (targetCharacter != null && targetCharacter != m_attacker)
        {
            targetCharacter.Damage(this);
            if (m_destroyOnHit) Destroy(gameObject);
        }
        else if(collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            if (m_destroyOnHit) Destroy(gameObject);
        }
        
    }
}

//飛び道具用インターフェース
public interface IProjectileAttack
{ 
    public Vector2 Direction {  get; set; }
}

