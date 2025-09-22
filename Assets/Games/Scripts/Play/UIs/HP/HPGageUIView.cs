using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// HPゲージビュー
/// </summary>
public class HPGageUIView : UIView
{
    RectTransform m_rectTransform;
    [SerializeField] Image m_hpgage;

    /// <summary>
    /// 初期化
    /// </summary>
    public override void Initialize()
    {
        m_rectTransform = GetComponent<RectTransform>();
        if (m_rectTransform == null) m_rectTransform = gameObject.AddComponent<RectTransform>();
        m_rectTransform.anchoredPosition = MainPosition;
    }

    /// <summary>
    /// 割合を変更
    /// </summary>
    /// <param name="persent"></param>
    public void HPUpdate(float persent)
    {
        if(persent < 0) persent = 0;
        m_hpgage.fillAmount = persent;
    }
}
