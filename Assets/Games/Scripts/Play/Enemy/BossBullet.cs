using UnityEngine;
using DG.Tweening;

public class BossBullet : DamageBox, IProjectileAttack
{
    private Vector2 m_direction;
    [SerializeField] private float m_speed = 20;
    [SerializeField] private float m_waitTime = 1.0f;

    public Vector2 Direction { get => m_direction; set => m_direction = value; }

    private GameObject m_target;
    private bool m_isShot = false;
    private Sequence m_startSequence;

    private void Awake()
    {
        base.Initialize();
        LifeTime = 3.0f;
        DestroyOnHit = true;

        // 初期スケールを0に設定
        transform.localScale = Vector3.zero;
    }

    /// <summary>
    /// 弾を発射
    /// </summary>
    public void Shot(GameObject target)
    {
        if (target == null)
        {
            Debug.LogWarning("Target is null!");
            Destroy(gameObject);
            return;
        }

        m_target = target;
        StartChargeSequence();
    }

    /// <summary>
    /// チャージシーケンスを開始
    /// </summary>
    private void StartChargeSequence()
    {
        // 既存のシーケンスをクリーンアップ
        m_startSequence?.Kill();

        m_startSequence = DOTween.Sequence();

        // スケールを0から1に拡大
        m_startSequence.Append(
            transform.DOScale(Vector3.one, m_waitTime * 0.3f)
                .SetEase(Ease.OutBack)
        );

        // 待機時間中、ターゲットを追跡して回転
        m_startSequence.AppendCallback(() => StartTrackingRotation());
        m_startSequence.AppendInterval(m_waitTime * 0.7f);

        // 発射
        m_startSequence.AppendCallback(() => Fire());
    }

    /// <summary>
    /// ターゲットへの回転追跡を開始
    /// </summary>
    private void StartTrackingRotation()
    {
        // 回転追跡中フラグを立てる（Updateで使用）
        enabled = true;
    }

    /// <summary>
    /// 実際の発射処理
    /// </summary>
    private void Fire()
    {
        if (m_target == null)
        {
            // ターゲットが消失している場合は現在の方向に発射
            Debug.LogWarning("Target was destroyed before firing!");
        }
        else
        {
            // 最終的な方向を計算
            Vector2 direction = ((Vector2)m_target.transform.position - (Vector2)transform.position).normalized;
            m_direction = direction;

            // 最終的な回転を設定
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }

        m_isShot = true;
    }

    private void Update()
    {
        if (m_isShot)
        {
            // 発射後の移動
            base.UpdateLifeTime();
            Vector2 move = m_direction * m_speed * Time.deltaTime;
            transform.position += new Vector3(move.x, move.y, 0);
        }
        else if (m_target != null)
        {
            // 待機中のターゲット追跡回転
            RotateTowardsTarget();
        }
    }

    /// <summary>
    /// ターゲットの方向に回転
    /// </summary>
    private void RotateTowardsTarget()
    {
        Vector2 direction = (Vector2)m_target.transform.position - (Vector2)transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // 滑らかに回転（補間速度は調整可能）
        Quaternion targetRotation = Quaternion.Euler(0, 0, angle);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * 10f);
    }

    private void OnDestroy()
    {
        // Tweenのクリーンアップ
        m_startSequence?.Kill();
    }

    private void OnDisable()
    {
        m_startSequence?.Kill();
    }
}