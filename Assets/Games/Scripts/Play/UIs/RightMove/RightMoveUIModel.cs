using R3;
using UnityEngine;

/// <summary>
/// 右移動モデル
/// </summary>
public class RightMoveUIModel : UIModel
{
    /// <summary>
    /// 移動パラメーター
    /// </summary>
    [CreateAssetMenu(menuName = "Scriptable/UIModelData/MoveData")]
    public class MoveData : UIModeldata
    {
        //移動パラメーター
        public float m_speed = 4.0f;//移動速度
        public float m_maxSpeed = 8.0f;//最大速度
        public float m_acceleration = 60.0f;//初期化速度
        public float m_airSpeed = 0.5f;//空中移動割合
        public float m_deceleration = 30.0f;//減速速度
    }

    //移動データ
    MoveData m_data;
    //通知
    ReactiveProperty<bool> m_isPush = new ReactiveProperty<bool>(false);
    public Observable<bool> Pushed => m_isPush;

    public override void Initialize()
    {
        m_data = GetModelData<MoveData>();
    }

    /// <summary>
    /// 押されていた移動する
    /// </summary>
    /// <param name="player"></param>
    public override void ButtonHoldAction(Player player)
    {
        Rigidbody2D rb = player.m_rigidbody;
        Vector2 vel = rb.linearVelocity;

        //地上、空中でスピード変換
        float speed = player.m_isGrounded ? m_data.m_speed : m_data.m_speed * m_data.m_airSpeed;
        speed *= m_data.m_acceleration;

        //最大値設定
        if (vel.x > -m_data.m_maxSpeed)
        {
            var forceToApply = Mathf.Min(speed * Time.deltaTime,
                m_data.m_maxSpeed - Mathf.Abs(vel.x));
            rb.AddForce(new Vector2(forceToApply, 0), ForceMode2D.Force);
        }
    }

    /// <summary>
    /// 押されたのを感知
    /// </summary>
    /// <param name="player"></param>
    public override void ButtonPressAction(Player player)
    {
        if (!player.m_isMove) return;

        //押したのを通知
        m_isPush.Value = true;

        //初期加速
        Rigidbody2D rigidbody = player.m_rigidbody;
        if (rigidbody != null)
        {
            float instantBoost = m_data.m_speed * 0.3f;
            rigidbody.AddForce(new Vector2(instantBoost, 0), ForceMode2D.Impulse);
        }

        AnimatorSet(player, true);
    }

    /// <summary>
    /// 離されたのを感知
    /// </summary>
    /// <param name="player"></param>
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

        
        if (currentVelocity.x < 0)
        {
            var decelerationForce = Mathf.Min(m_data.m_deceleration * Time.deltaTime,
                Mathf.Abs(currentVelocity.x));
            rigidbody.AddForce(new Vector2(-decelerationForce, 0), ForceMode2D.Force);
        }
    }

    /// <summary>
    /// アニメーション
    /// </summary>
    /// <param name="player"></param>
    /// <param name="move"></param>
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
