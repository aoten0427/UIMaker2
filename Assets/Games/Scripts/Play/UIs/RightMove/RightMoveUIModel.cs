using R3;
using UnityEngine;

public class RightMoveUIModel : UIModel
{
    //移動スピード
    float m_speed = 4.0f;
    float m_maxSpeed = 8.0f;
    float m_acceleration = 60.0f;
    float m_airSpeed = 0.5f;
    float m_deceleration = 30.0f;
    //押したのをViewに伝えるための変数
    ReactiveProperty<bool> m_isPush = new ReactiveProperty<bool>(false);
    public Observable<bool> Pushed => m_isPush;//外部用

    public override void ButtonHoldAction(Player player)
    {
        Rigidbody2D rb = player.m_rigidbody;
        Vector2 vel = rb.linearVelocity;

        //地上、空中でスピードを変化
        float speed = player.m_isGrounded ? m_speed : m_speed * m_airSpeed;
        speed *= m_acceleration;

        // 速度制限付きの加速
        if (vel.x > -m_maxSpeed)
        {
            var forceToApply = Mathf.Min(speed * Time.fixedDeltaTime,
                m_maxSpeed - Mathf.Abs(vel.x));
            rb.AddForce(new Vector2(forceToApply, 0), ForceMode2D.Force);
        }
    }

    public override void ButtonPressAction(Player player)
    {
        if (!player.m_isMove) return;

        //通知
        m_isPush.Value = true;

        // 即座に少し加速
        Rigidbody2D rigidbody = player.m_rigidbody;
        if (rigidbody != null)
        {
            float instantBoost = m_speed * 0.3f;
            rigidbody.AddForce(new Vector2(instantBoost, 0), ForceMode2D.Impulse);
        }

        AnimatorSet(player, true);
    }

    public override void ButtonReleaseAction(Player player)
    {
        m_isPush.Value = false;
        AnimatorSet(player, false);

        ApplyDeceleration(player);
    }

    /// <summary>
    /// 減速処理
    /// </summary>
    /// <param name="player"></param>
    private void ApplyDeceleration(Player player)
    {
        Rigidbody2D rigidbody = player.m_rigidbody;

        Vector2 currentVelocity = rigidbody.linearVelocity;

        // 右方向の速度のみ減速
        if (currentVelocity.x < 0)
        {
            var decelerationForce = Mathf.Min(m_deceleration * Time.fixedDeltaTime,
                Mathf.Abs(currentVelocity.x));
            rigidbody.AddForce(new Vector2(-decelerationForce, 0), ForceMode2D.Force);
        }
    }

    private void AnimatorSet(Player player, bool move)
    {
        SpriteRenderer spriteRenderer = player.GetComponent<SpriteRenderer>();
        Animator animator = player.PlayerAnimator;
        if (spriteRenderer == null) return;
        if (animator == null) return;
        spriteRenderer.flipX = false;
        animator.SetBool("Walk", move);
    }
}
