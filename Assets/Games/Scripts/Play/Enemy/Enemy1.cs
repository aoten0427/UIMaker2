using UnityEngine;

public class Enemy1 : Enemy
{
    [Header("Bullet Settings")]
    [SerializeField] GameObject m_bullet;
    [SerializeField] float m_detectionRange = 10f;  // 探索範囲
    [SerializeField] float m_shootCooldown = 1.5f;  // 射撃間隔（秒）

    [SerializeField] float m_hp = 10;

    private Transform m_playerTransform;
    private float m_lastShootTime;
    private bool m_isPlayerInRange;

    private void Start()
    {
        // Playerを探索（シーン内に1つのみの前提）
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            m_playerTransform = player.transform;
        }
        else
        {
            Debug.LogWarning("Player not found in scene!");
        }

        m_lastShootTime = -m_shootCooldown; // 初回即座に撃てるように
    }

    private void Update()
    {
        if (m_playerTransform == null) return;

        // プレイヤーとの距離を計算
        float distanceToPlayer = Vector2.Distance(transform.position, m_playerTransform.position);
        m_isPlayerInRange = distanceToPlayer <= m_detectionRange;

        // 範囲内かつクールタイムが経過していれば射撃
        if (m_isPlayerInRange && Time.time >= m_lastShootTime + m_shootCooldown)
        {
            ShootAtPlayer();
            m_lastShootTime = Time.time;
        }
    }

    private void ShootAtPlayer()
    {
        if (m_bullet == null)
        {
            Debug.LogError("Bullet prefab is not assigned!");
            return;
        }

        // 弾を生成
        GameObject bulletObj = Instantiate(m_bullet, transform.position, Quaternion.identity);
        Bullet bullet = bulletObj.GetComponent<Bullet>();
        bullet.Attacker = this;

        if (bullet == null)
        {
            Debug.LogError("Bullet component not found on instantiated prefab!");
            Destroy(bulletObj);
            return;
        }

        // プレイヤーへの方向ベクトルを計算
        Vector2 direction = (m_playerTransform.position - transform.position).normalized;
        bullet.Direction = direction;

        // 弾の回転を設定（左向き画像を基準に回転）
        // 左向き（-1, 0）を基準角度とする
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        bulletObj.transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    public override void Damage(DamageBox damagebox)
    {
        if (damagebox.Attacker.GetCharacterType() == CharacterType.Player)
        {
            m_hp -= damagebox.Damage;

            if(m_hp <= 0)
            {
                Destroy(gameObject);
            }
            
        }
    }

    // デバッグ用：範囲を可視化
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, m_detectionRange);
    }
}