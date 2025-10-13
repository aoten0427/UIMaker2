using UnityEngine;

public class StaminaUIModel : UIModel
{
    const int MAX_STAMINA = 100;
    int m_currentStamina;


    public override void Initialize()
    {
        m_currentStamina = MAX_STAMINA;
    }

    /// <summary>
    /// スタミナ使用
    /// </summary>
    /// <param name="useValue"></param>
    /// <returns></returns>
    public bool UseStamina(int useValue)
    {
        if(m_currentStamina - useValue < 0)return false;
        m_currentStamina -= useValue;
        return true;
    }
}
