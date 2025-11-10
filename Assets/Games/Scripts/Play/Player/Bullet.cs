using UnityEngine;

public class Bullet : DamageBox, IProjectileAttack
{
    Vector2 m_direction;
    [SerializeField] float m_speed = 60;

    public Vector2 Direction { get => m_direction; set => m_direction = value; }

    private void Awake()
    {
        base.Initialize();
        LifeTime = 2.0f;
        DestroyOnHit = true;
    }

    private void Update()
    {
        base.UpdateLifeTime();
        Vector3 pos = transform.position;
        Vector2 move = m_direction * m_speed * Time.deltaTime;
        transform.position += new Vector3(move.x, move.y, 0);
    }
}
