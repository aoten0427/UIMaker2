using System.Collections;
using UnityEngine;

/// <summary>
/// プレイヤーの見た目を管理
/// </summary>
public class PlayerView : MonoBehaviour
{
    //アニメーション関連
    Animator m_animator;
    public Animator PlayerAnimator { get { return m_animator; } }
    SpriteRenderer m_spriteRenderer;
    public SpriteRenderer PlayerSpriteRender { get { return m_spriteRenderer; } }

    //無敵表現
    private bool m_isInvincible = false;
    [SerializeField] private float m_blinkInterval = 0.15f; // 点滅間隔

    /// <summary>
    /// 初期化
    /// </summary>
    public void Initialize()
    {
        m_spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        if (m_spriteRenderer == null) Debug.LogWarning("プレイヤーにSpiteRenderがありません");
        m_animator = GetComponent<Animator>();
        if (m_animator == null) Debug.LogWarning("プレイヤーにアニメーターがありません");
    }

    /// <summary>
    /// 歩く
    /// </summary>
    /// <param name="isWaking"></param>
    /// <param name="isRight"></param>
    public void Walk(bool isWaking,bool isRight)
    {
        m_spriteRenderer.flipX = !isRight;
        m_animator.SetBool("Walk", isWaking);
    }

    /// <summary>
    /// ジャンプ
    /// </summary>
    public void Jump()
    {
        if (m_spriteRenderer == null) return;
        if (m_animator == null) return;
        m_animator.SetTrigger("Jump");
    }

    public void BeginInvincible()
    {
        m_isInvincible=true;
        StartCoroutine(InvincibleCoroutine());
    }

    private IEnumerator InvincibleCoroutine()
    {
        while(m_isInvincible)
        {
            m_spriteRenderer.enabled = !m_spriteRenderer.enabled;
            yield return new WaitForSeconds(m_blinkInterval);
        }
    }

    public void EndInvincible()
    {
        m_isInvincible = false;
        m_spriteRenderer.enabled = true;
    }
}
