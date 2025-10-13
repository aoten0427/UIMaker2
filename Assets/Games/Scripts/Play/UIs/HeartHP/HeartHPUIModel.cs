using UnityEngine;

public class HeartHPUIModel : UIModel
{
    private int m_heartNumber = 3;

    public void Damage(DamageBox box)
    {
        m_heartNumber--;
        Debug.Log("ハートダメージ");
    }

    public bool IsDie()
    {
        return m_heartNumber <= 0;
    }
}
