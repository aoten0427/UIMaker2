using R3;
using UnityEngine;

public class HeartHPUIModel : UIModel
{
    private int m_heartNumber = 5;
    ReactiveProperty<int> m_heartNum = new ReactiveProperty<int>();
    public ReactiveProperty<int> HeartNum => m_heartNum;

    public override void Initialize()
    {
        m_heartNum.Value = m_heartNumber;

    }

    public void Damage(DamageBox box)
    {
        m_heartNumber--;
        m_heartNum.Value = m_heartNumber;
    }

    public bool IsDie()
    {
        return m_heartNumber <= 0;
    }
}
