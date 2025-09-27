using R3;
using UnityEngine;

/// <summary>
/// ジャンプUIモデル
/// </summary>
public class JumpUIModel : UIModel
{
    [SerializeField]
    float m_jumpPower = 300;
    //押したのをViewに伝えるための変数
    ReactiveProperty<bool> m_isPush = new ReactiveProperty<bool>(false);
    public Observable<bool> Pushed => m_isPush;//外部用

    

    public override void ButtonPressAction(Player player)
    {
        if (player.m_isGrounded || player.m_jumpCount < player.m_maxJumpCount)
        {
            // ジャンプ実行
            player.m_jumpCount++;
            player.m_rigidbody.AddForce(Vector2.up * m_jumpPower);
        }
        //通知
        m_isPush.Value = true;

        AnimatorSet(player);
    }

    private void AnimatorSet(Player player)
    {
        SpriteRenderer spriteRenderer = player.GetComponent<SpriteRenderer>();
        Animator animator = player.PlayerAnimator;
        if (spriteRenderer == null) return;
        if (animator == null) return;
        animator.SetTrigger("Jump");
    }
}
