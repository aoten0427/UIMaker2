using R3;
using System.Collections;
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
        player.StartCoroutine(PushOff());

        AnimatorSet(player);
    }

    IEnumerator PushOff()
    {
        yield return new WaitForSeconds(0.5f);
        m_isPush.Value = false;
    }


    private void AnimatorSet(Player player)
    {
        player.PlayerView.Jump();
    }
}
