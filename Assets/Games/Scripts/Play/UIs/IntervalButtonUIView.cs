using UnityEngine;
using UnityEngine.UI;

public class IntervalButtonUIView : UIView
{
    RectTransform m_rectTransform;
    [SerializeField] float m_intervalTime = 1.0f;
    [SerializeField] Image m_tenDigit;//十桁
    [SerializeField] Image m_dot;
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
    }

    private void Update()
    {
        //テスト用
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Push(true);
        }
    }

    public void Push(bool ispush)
    {

    }
}
