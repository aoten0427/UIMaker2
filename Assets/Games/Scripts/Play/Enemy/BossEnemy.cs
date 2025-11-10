using UnityEngine;
using DG.Tweening;
using NUnit.Framework;
using System.Collections.Generic;
using System;
using System.Linq;
using UnityEngine.UI;
using R3;

[System.Serializable]
public class BossPattern
{
    public float m_interval;
    public int m_maxAttack;
}


public class BossEnemy : Enemy, IHPgage,ITarget
{
    [Header("移動設定")]
    [SerializeField] private float m_targetDistance = 8f;
    [SerializeField] private float m_moveForce = 10f;
    [SerializeField] private float m_maxSpeed = 5f;
    [SerializeField] private float m_distanceTolerance = 0.5f;
    [SerializeField] private float m_drag = 2f;

    [Header("アニメーション設定")]
    [SerializeField] private float m_floatAmplitude = 1f;
    [SerializeField] private float m_floatForce = 5f;          // 上下移動の力
    [SerializeField] private float m_floatDuration = 2f;
    [SerializeField] private Ease m_floatEase = Ease.InOutSine;


    [Header("攻撃設定")]
    [SerializeField]BossBullet m_bullet;
    [SerializeField]List<GameObject> m_attackPosition = new List<GameObject> ();
    [SerializeField] BossPattern m_normalPattern;
    [SerializeField] BossPattern m_runawayPattern;
    BossPattern m_currentPattern;
    float m_attackTimer = 0;
    [SerializeField] GameObject m_target;

    [SerializeField] float m_maxHP = 200;
    float m_currentHP;
    [SerializeField] float m_runawayPar = 0.5f;
    [SerializeField] Image m_hpbar;



    private Transform m_playerTransform;
    //private Rigidbody2D m_rb;
    private Tween m_floatTween;
    private float m_baseYPosition;
    private float m_targetFloatOffset;

    public string Name => "Boss1";

    private Subject<Unit> m_onDestroyed = new Subject<Unit>();
    public Observable<Unit> OnDestroyed => m_onDestroyed;

    private void Awake()
    {
        m_rigidbody = GetComponent<Rigidbody2D>();

        if (m_rigidbody == null)
        {
            Debug.LogError("Rigidbody2D component is required!");
            return;
        }

        m_rigidbody.gravityScale = 0f;
        m_rigidbody.linearDamping = m_drag;
        m_rigidbody.constraints = RigidbodyConstraints2D.FreezeRotation;

        m_currentHP = m_maxHP;
        m_currentPattern = m_normalPattern;
    }

    private void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            m_playerTransform = player.transform;
        }
        else
        {
            Debug.LogWarning("Player not found in scene!");
        }

        m_baseYPosition = transform.position.y;
        StartFloatAnimation();

        RegistrationChecker();
        RegistrationTargetChecker();
    }

    private void FixedUpdate()
    {
        if (m_playerTransform == null || m_rigidbody == null) return;

        MaintainDistance();
        ApplyFloatForce();
        Attack();
    }

    private void MaintainDistance()
    {
        Vector2 toPlayer = (Vector2)m_playerTransform.position - m_rigidbody.position;
        float currentDistance = toPlayer.magnitude;
        float distanceDifference = currentDistance - m_targetDistance;

        if (Mathf.Abs(distanceDifference) > m_distanceTolerance)
        {
            Vector2 horizontalDirection = new Vector2(toPlayer.normalized.x, 0);
            float forceMagnitude = Mathf.Clamp01(Mathf.Abs(distanceDifference) / m_targetDistance) * m_moveForce;
            Vector2 force = horizontalDirection * Mathf.Sign(distanceDifference) * forceMagnitude;

            m_rigidbody.AddForce(force);

            Vector2 velocity = m_rigidbody.linearVelocity;
            velocity.x = Mathf.Clamp(velocity.x, -m_maxSpeed, m_maxSpeed);
            m_rigidbody.linearVelocity = velocity;
        }
    }

    /// <summary>
    /// ふわふわの上下移動を物理演算で実現
    /// </summary>
    private void ApplyFloatForce()
    {
        float targetY = m_baseYPosition + m_targetFloatOffset;
        float currentY = m_rigidbody.position.y;
        float yDifference = targetY - currentY;

        // 目標位置への力を加える
        Vector2 floatForce = Vector2.up * yDifference * m_floatForce;
        m_rigidbody.AddForce(floatForce);

        // Y方向の速度制限
        Vector2 velocity = m_rigidbody.linearVelocity;
        velocity.y = Mathf.Clamp(velocity.y, -m_maxSpeed, m_maxSpeed);
        m_rigidbody.linearVelocity = velocity;
    }

    private void StartFloatAnimation()
    {
        m_floatTween = DOTween.To(
            () => m_targetFloatOffset,
            value => m_targetFloatOffset = value,
            m_floatAmplitude,
            m_floatDuration
        )
        .SetEase(m_floatEase)
        .SetLoops(-1, LoopType.Yoyo);
    }

    private void OnDestroy()
    {
        m_floatTween?.Kill();
        m_onDestroyed.OnNext(Unit.Default);
        m_onDestroyed.OnCompleted();
    }

    private void OnDisable()
    {
        m_floatTween?.Kill();
    }

    private void OnDrawGizmosSelected()
    {
        if (m_playerTransform == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) m_playerTransform = player.transform;
        }

        if (m_playerTransform != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(m_playerTransform.position, m_targetDistance);
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(m_playerTransform.position, m_targetDistance - m_distanceTolerance);
            Gizmos.DrawWireSphere(m_playerTransform.position, m_targetDistance + m_distanceTolerance);
        }
    }

    void Attack()
    {
        m_attackTimer += Time.deltaTime;

        if(m_attackTimer >= m_currentPattern.m_interval)
        {
            m_attackTimer = 0;
            //攻撃個数決定
            int attacknum = UnityEngine.Random.Range(0, m_currentPattern.m_maxAttack) + 1;
            //攻撃場所確定
            var positions = m_attackPosition.OrderBy(x => UnityEngine.Random.value).Take(attacknum).ToList();
            foreach(var pos in positions)
            {
                var bullet = Instantiate(m_bullet.gameObject, pos.transform);
                bullet.transform.localPosition = Vector3.zero;
                bullet.GetComponent<BossBullet>().Shot(m_target);
            }

        }
    }

    public override void Damage(DamageBox damagebox)
    {
        if (damagebox.Attacker.GetCharacterType() == CharacterType.Player)
        {
            m_currentHP -= damagebox.Damage;

            if (m_currentHP / m_maxHP <= m_runawayPar) m_currentPattern = m_runawayPattern;
            m_hpbar.fillAmount = m_currentHP / m_maxHP;

            if(m_currentHP <= 0)Destroy(gameObject);
        }

        


    }

    public GameConfig.User GetUser()
    {
        return GameConfig.User.Enemy;
    }

    public float GetHPPersent()
    {
        return m_currentHP / m_maxHP;
    }

    public void RegistrationChecker()
    {
        var checker = PlayManager.Instance.ClearCenter.CheckerAccess<CoundDownChecker>();
        if (checker != null) checker.Registration(this);
    }

    public void RegistrationTargetChecker()
    {
        var checker = PlayManager.Instance.ClearCenter.CheckerAccess<TargetChecker>();
        if(checker != null) checker.Registration(this);
    }

}