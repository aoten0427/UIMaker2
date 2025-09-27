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

    void Initialize()
    {
        m_spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        if (m_spriteRenderer == null) Debug.LogWarning("プレイヤーにSpiteRenderがありません");
        m_animator = GetComponent<Animator>();
        if (m_animator == null) Debug.LogWarning("プレイヤーにアニメーターがありません");
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
