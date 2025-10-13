using UnityEngine;

public class ButtonUIView : UIView
{
    RectTransform m_rectTransform;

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
        else
        {
            Push(false);
        }

        
    }

    /// <summary>
    /// 押された際の処理
    /// </summary>
    /// <param name="ispush">押されているかどうか</param>
    public void Push(bool ispush)
    {

    }
}
