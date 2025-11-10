using UnityEngine;
using R3;

/// <summary>
/// HPゲージモデル
/// </summary>
public class HPGageUIModel : UIModel,IHPgage
{
    private int m_maxHP = 100;
    private float m_currentHP;
    ReactiveProperty<float> m_hpPercent = new ReactiveProperty<float>(1);
    public Observable<float> HPPercent => m_hpPercent;

    public override void Initialize()
    {
        m_currentHP = m_maxHP;
        RegistrationChecker();
    }

    public override void Update()
    {

    }

    /// <summary>
    /// ダメージボックスからの処理
    /// </summary>
    /// <param name="damagebox"></param>
    public void Damage(DamageBox damagebox)
    {
        Damage(damagebox.Damage);
    }

    /// <summary>
    /// ダメージを受ける処理
    /// </summary>
    /// <param name="damage"></param>
    public void Damage(int damage)
    {
        m_currentHP -= damage;
        if(m_currentHP < 0)
        {

        }
        m_hpPercent.Value = GetHPPersent();
    }

    /// <summary>
    /// 体力がないかを確認
    /// </summary>
    /// <returns></returns>
    public bool IsDead()
    {
        return m_currentHP <= 0;
    }

    /// <summary>
    /// ユーザー　playerを返す
    /// </summary>
    /// <returns></returns>
    public GameConfig.User GetUser()
    {
        return GameConfig.User.Player;
    }

    /// <summary>
    /// 現在のHP割合を返す
    /// </summary>
    /// <returns></returns>
    public float GetHPPersent()
    {
        return m_currentHP / m_maxHP;
    }

    /// <summary>
    /// チェッカーに登録
    /// </summary>
    public void RegistrationChecker()
    {
        var checker = PlayManager.Instance.ClearCenter.CheckerAccess<CoundDownChecker>();
        if(checker != null)checker.Registration(this);
    }

    
}
