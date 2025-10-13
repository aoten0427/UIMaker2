using UnityEngine;
using UnityEngine.UI;

public class TestBossEnemy : Enemy,IHPgage
{
    [SerializeField] Image m_hpGage;
    private const int MAX_HP = 100;
    private float m_currentHP = MAX_HP;


    private void Awake()
    {
        base.Initialize();
        RegistrationChecker();
    }

    private void Update()
    {
        if(Input.GetKeyUp(KeyCode.L))
        {
            Damage(10);
        }
    }

    public override void Damage(DamageBox damagebox)
    {
        Damage(damagebox.Damage);
    }

    public void Damage(int damage)
    {
        m_currentHP -= damage;
        m_hpGage.fillAmount = m_currentHP / MAX_HP;
    }

    public GameConfig.User GetUser()
    {
        return GameConfig.User.Enemy;
    }

    public float GetHPPersent()
    {
        return m_currentHP / MAX_HP;
    }

    public void RegistrationChecker()
    {
        var checker = PlayManager.Instance.ClearCenter.CheckerAccess<CoundDownChecker>();
        if(checker != null)checker.Registration(this);
    }
}
