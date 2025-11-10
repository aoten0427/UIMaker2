using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI.Table;

/// <summary>
/// HPゲージビュー
/// </summary>
public class HPGageUIView : UIView
{
    RectTransform m_rectTransform;
    [SerializeField] Image m_hpgage;

    float m_movePersent = 0;
    bool m_isMoving = false;

    int m_time = 60;

    float m_start;
    float m_goal;
    float m_now;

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
            Damage(0.2f);
        }
        if (Input.GetKeyDown(KeyCode.Z))
        {
            Recovery(1.0f);
        }

        if (m_isMoving)
        {
            m_movePersent += 1.0f / m_time;

            if (m_movePersent >= 1)
            {
                m_isMoving = false;
            }
            else
            {
                m_now = m_start + (m_goal - m_start) * EaseOutExpo(m_movePersent);

                m_hpgage.fillAmount = m_now;
            }
        }
    }

    /// <summary>
    /// 割合を変更
    /// </summary>
    /// <param name="persent"></param>
    public void Damage(float persent)
    {
        if(persent < 0) persent = 0;

        m_start = m_hpgage.fillAmount;
        m_goal = persent;

        m_isMoving = true;
        m_movePersent = 0;
    }

    public void Recovery(float persent)
    {
        m_start = m_hpgage.fillAmount;
        m_goal = persent;

        m_isMoving = true;
        m_movePersent = 0;
    }
    public static float EaseOutExpo(float x)
    {
        return x == 1.0f ? 1.0f : 1.0f - Mathf.Pow(2.0f, -10.0f * x);
    }
}