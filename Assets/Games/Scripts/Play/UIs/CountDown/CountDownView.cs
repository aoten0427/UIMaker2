using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// カウントダウンビュー
/// </summary>
public class CountDownView : UIView
{


    RectTransform m_rectTransform;
    [SerializeField] Image m_tenDigit;//十桁
    [SerializeField] Image m_singleDigit;//一桁
    [SerializeField] Sprite[] m_numbers = new Sprite[10];

    /// <summary>
    /// 初期化
    /// </summary>
    public override void Initialize()
    {
        m_rectTransform = GetComponent<RectTransform>();
        if (m_rectTransform == null) m_rectTransform = gameObject.AddComponent<RectTransform>();
        m_rectTransform.anchoredPosition = MainPosition;

        CountUpdate(32);
    }

    public void CountUpdate(int count)
    {
        // 範囲を制限
        count = Mathf.Clamp(count, 0, 99);

        int ten = count / 10;
        int single = count % 10;

        // 十の位
        if (m_tenDigit != null)
        {
            m_tenDigit.sprite = m_numbers[ten];
        }

        // 一の位
        if (m_singleDigit != null)
        {
            m_singleDigit.sprite = m_numbers[single];
        }
    }
}
