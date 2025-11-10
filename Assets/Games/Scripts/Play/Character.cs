using System.Collections;
using System.Data.Common;
using Unity.VisualScripting;
using UnityEngine;

public enum CharacterType
{ 
    Player,
    Enemy
}


/// <summary>
/// キャラクター基礎
/// </summary>
public class Character : MonoBehaviour
{
    public Rigidbody2D m_rigidbody { get; set; }
    public Vector2 m_direction { get; set; }

    // 状態関連
    public bool m_isDead { get; set; } = false;//死亡
    public bool m_isInvincible { get; set; } = false;//無敵
    public float m_invincibleTimer { get; set; } = 2.0f;//無敵時間

    //移動関連
    public bool m_isMove { get; set; }//移動可能か

    // 地面・着地関連
    public bool m_isGrounded { get; set; }
    public bool m_wasGrounded { get; set; }
    public bool m_justLanded { get; set; }
    public bool m_justLeftGround { get; set; }
    [Header("地面判定設定")]
    [SerializeField] protected LayerMask m_groundLayerMask;
    [SerializeField] protected float m_groundCheckRadius = 0.25f;    // 判定円の半径
    [SerializeField] protected Vector2 m_groundCheckOffset = new Vector2(0, -0.45f);

    // ジャンプ関連
    public bool m_canJumpAgain { get; set; }
    public int m_jumpCount { get; set; }
    public int m_maxJumpCount { get; set; }

    virtual public CharacterType GetCharacterType() { return CharacterType.Enemy; }

    /// <summary>
    /// 初期化
    /// </summary>
    public void Initialize()
    {
        m_rigidbody = GetComponent<Rigidbody2D>();
        m_direction = Vector2.right;
        m_isMove = true;

        m_groundLayerMask = 1 << LayerMask.NameToLayer("Ground");
        m_maxJumpCount = 1;
    }

    protected void UpdateInvincible()
    {

    }

    /// <summary>
    /// 地面状態の更新
    /// </summary>
    protected virtual void UpdateGroundState()
    {
        // 前フレームの状態を保存
        m_wasGrounded = m_isGrounded;

        // 地面判定を実行
        Vector2 checkPosition = (Vector2)transform.position + m_groundCheckOffset;
        Collider2D groundCollider = Physics2D.OverlapCircle(checkPosition, m_groundCheckRadius, m_groundLayerMask);

        // 現在の地面状態を更新
        m_isGrounded = groundCollider != null;

        // 着地・離地フラグの更新
        m_justLanded = !m_wasGrounded && m_isGrounded;
        m_justLeftGround = m_wasGrounded && !m_isGrounded;

        // 着地時の処理
        if (m_justLanded)
        {
            OnLanded();
        }

        // 離地時の処理
        if (m_justLeftGround)
        {
            OnLeftGround();
        }
    }

    /// <summary>
    /// 着地時の処理
    /// </summary>
    protected virtual void OnLanded()
    {
        // ジャンプ回数リセット
        m_jumpCount = 0;
        m_canJumpAgain = true;
    }

    /// <summary>
    /// 離地時の処理
    /// </summary>
    protected virtual void OnLeftGround() { }

    /// <summary>
    /// ダメージ処理
    /// </summary>
    /// <param name="damagebox"></param>
    public virtual void Damage(DamageBox damagebox) { }

    /// <summary>
    /// 無敵処理
    /// </summary>
    /// <returns></returns>
    protected IEnumerator InvincibleCoroutine()
    {
        m_isInvincible = true;
        BeginInvincible();
        float timer = 0f;
        while(timer < m_invincibleTimer)
        {
            timer += Time.deltaTime;
            yield return null;
        }
        EndInvincible();
        m_isInvincible = false;
    }

    /// <summary>
    /// 無敵開始
    /// </summary>
    protected virtual void BeginInvincible() { }

    /// <summary>
    /// 無敵終了
    /// </summary>
    protected virtual void EndInvincible() { }

    // デバッグ用のGizmo
    void OnDrawGizmosSelected()
    {
        Vector2 checkPosition = (Vector2)transform.position + m_groundCheckOffset;

        // 地面判定円を表示
        Gizmos.color = m_isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(checkPosition, m_groundCheckRadius);

        // 判定中心点を表示
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(checkPosition, 0.05f);
    }
}
