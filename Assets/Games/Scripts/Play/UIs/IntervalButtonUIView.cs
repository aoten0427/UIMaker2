using UnityEngine;
using UnityEngine.UI;

public class IntervalButtonUIView : UIView
{
    RectTransform m_rectTransform;

    [SerializeField] private float m_intervalTime = 1.0f;           // インターバル[s]
    public float IntervalTime { get { return m_intervalTime; } set {  m_intervalTime = value; } }

    [SerializeField] private GameObject m_count;                    // カウント
    [SerializeField] private Image m_tenDigit;                      // 十桁
    [SerializeField] private Image m_dot;                           // 小数点
    [SerializeField] private Image m_singleDigit;                   // 一桁
    [SerializeField] private Sprite[] m_numbers = new Sprite[10];   // 数字のスプライト

    [SerializeField] private GameObject m_mask;     // マスク
    [SerializeField] private RectTransform m_gauge; // ゲージ

    private float m_displayTime = 0f; // 表示する時間[s]

    /// <summary>
    /// 初期化
    /// </summary>
    public override void Initialize()
    {
        m_rectTransform = GetComponent<RectTransform>();
        if (m_rectTransform == null) m_rectTransform = gameObject.AddComponent<RectTransform>();
        m_rectTransform.anchoredPosition = MainPosition;

        m_displayTime = 0f;
        Push(false);
    }

    private void Update()
    {
        // カウントダウン
        m_displayTime = Mathf.Max(m_displayTime - Time.deltaTime, 0f);

        if(m_displayTime == 0f)
        {
            Push(false);
        }

        ////テスト用
        //if (Input.GetKeyDown(KeyCode.Space))
        //{
        //    Push(true);
        //}

        // スプライトの切り替え
        int tendigit = (int)((m_displayTime)) % 10;
        int singleDigit = (int)(m_displayTime * 10) % 10;
        m_tenDigit.sprite = m_numbers[tendigit];
        m_singleDigit.sprite = m_numbers[singleDigit];
        m_gauge.localPosition = new Vector2(0f, (1f - m_displayTime / m_intervalTime) * -72f);
    }

    public void Push(bool ispush)
    {
        if(ispush)
        {
            // インターバルが残り0秒でないなら何も実行しない
            if (m_displayTime > 0f)
            {
                return;
            }

            m_displayTime = m_intervalTime;

            m_count.SetActive(true);
            m_mask.SetActive(true);
        }
        else
        {
            m_count.SetActive(false);
            m_mask.SetActive(false);
        }
    }
}
