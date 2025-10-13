using UnityEngine;
using UnityEngine.UI;

public class HeartHPUIView : UIView
{
    
    [SerializeField] private int m_maxNumber = 3;//最大個数
    private int m_currentNumber = 0;
    [SerializeField] Image m_heartImg;
    RectTransform m_rectTransform;

    /// <summary>
    /// 初期化
    /// </summary>
    public override void Initialize()
    {
        m_rectTransform = GetComponent<RectTransform>();
        if (m_rectTransform == null) m_rectTransform = gameObject.AddComponent<RectTransform>();
        m_rectTransform.anchoredPosition = MainPosition;

        m_currentNumber = m_maxNumber;
    }


    private void Update()
    {
        //テスト用
        if(Input.GetKeyUp(KeyCode.Space))
        {
            Damage();
        }
    }

    /// <summary>
    /// ダメージ
    /// </summary>
    public void Damage()
    {
        if (m_currentNumber <= 0) return;
    }

    /// <summary>
    /// 回復
    /// </summary>
    public void Recovery()
    {
        if (m_currentNumber >= m_maxNumber) return;
    }
}
