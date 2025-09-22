using UnityEngine;

/// <summary>
/// ジャンプUIビュー
/// </summary>
public class JumpUIView : UIView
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

    /// <summary>
    /// 押された際の処理
    /// </summary>
    /// <param name="ispush">押されているかどうか</param>
    public void Push(bool ispush)
    {
        Debug.Log("押された");
    }
}
