using UnityEngine;

public class TestDamage : DamageBox,IProjectileAttack
{
    Vector2 m_direction;
    [SerializeField] float m_speed = 60;

    Vector2 IProjectileAttack.Direction { get => m_direction; set => m_direction = value; }

    public void SetDirection(Vector2 direction)
    {
        m_direction = direction;
        m_direction.Normalize();
    }

    private void Start()
    {
        base.Initialize();
        LifeTime = 10;
    }

    private void Update()
    {
        base.UpdateLifeTime();
        Vector3 pos = transform.position;
        Vector2 move = m_direction * m_speed * Time.deltaTime;
        transform.position += new Vector3(move.x, move.y, 0);
    }


}
