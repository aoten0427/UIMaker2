using UnityEngine;
using UnityEngine.UI;

public class StaminaUIView : UIView
{
    [SerializeField] float m_decreasAmount;  ///< ゲージが減るスピード
    float m_nFillAmount = 1; ///< 今のスタミナ量
    float m_decreasTime;     ///< ゲージが減っているのにかかる時間
    float m_decreasGauge;    ///< ゲージが減る量
    float m_nDecreasGauge;   ///< ゲージが減る量

    RectTransform m_rectTransform;
    [SerializeField] Image m_staminaGage;

    /// <summary>
    /// 初期化
    /// </summary>
    public override void Initialize()
    {
        m_rectTransform = GetComponent<RectTransform>();
        if (m_rectTransform == null) m_rectTransform = gameObject.AddComponent<RectTransform>();
        m_rectTransform.anchoredPosition = MainPosition;

        m_nFillAmount = m_staminaGage.fillAmount;
    }

    private void Update()
    {
        //テスト用
        if (Input.GetKeyDown(KeyCode.Space))
        {
            StaminaUpdate(0.1f);
        }

        if(m_nFillAmount < m_staminaGage.fillAmount)
        {
            m_staminaGage.fillAmount -= m_decreasAmount;
            m_decreasTime += Time.deltaTime;
        }

    }

    /// <summary>
    /// 割合を変更
    /// </summary>
    /// <param name="persent"></param>
    public void StaminaUpdate(float persent)
    {
        if (persent < 0) persent = 0;
        m_nFillAmount -= persent;
        m_decreasGauge += persent;
    }


}
