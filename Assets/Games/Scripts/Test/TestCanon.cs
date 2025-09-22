using UnityEngine;
using UnityEngine.Rendering;

public class TestCanon : MonoBehaviour
{
    [SerializeField] GameObject testBullet;
    [SerializeField] Vector2 m_direction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.B))
        {
            GameObject bullet = Instantiate(testBullet,transform);
            TestDamage testDamage = bullet.GetComponent<TestDamage>();
            testDamage.SetDirection(m_direction);
        }
    }
}
