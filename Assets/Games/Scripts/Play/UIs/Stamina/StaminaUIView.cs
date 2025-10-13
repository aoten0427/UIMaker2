using UnityEngine;
using UnityEngine.UI;

public class StaminaUIView : UIView
{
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
    }

    private void Update()
    {
        //テスト用
        if (Input.GetKeyDown(KeyCode.Space))
        {
            StaminaUpdate(0.1f);
        }

    }

    /// <summary>
    /// 割合を変更
    /// </summary>
    /// <param name="persent"></param>
    public void StaminaUpdate(float persent)
    {
        if (persent < 0) persent = 0;
        m_staminaGage.fillAmount = persent;
    }


}
