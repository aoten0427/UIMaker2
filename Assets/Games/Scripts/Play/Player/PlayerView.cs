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

    public void Initialize()
    {
        m_spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        if (m_spriteRenderer == null) Debug.LogWarning("プレイヤーにSpiteRenderがありません");
        m_animator = GetComponent<Animator>();
        if (m_animator == null) Debug.LogWarning("プレイヤーにアニメーターがありません");
    }

    public void Walk(bool isWaking,bool isRight)
    {
        m_spriteRenderer.flipX = !isRight;
        m_animator.SetBool("Walk", isWaking);
    }

    public void Jump()
    {
        if (m_spriteRenderer == null) return;
        if (m_animator == null) return;
        m_animator.SetTrigger("Jump");
    }
}
