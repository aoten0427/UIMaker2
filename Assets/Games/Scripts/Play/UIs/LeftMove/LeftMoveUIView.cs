using UnityEngine;

/// <summary>
/// ¶ˆÚ“®ƒrƒ…[
/// </summary>
public class LeftMoveUIView : UIView
{
    RectTransform m_rectTransform;

    /// <summary>
    /// ‰Šú‰»
    /// </summary>
    public override void Initialize()
    {
        m_rectTransform = GetComponent<RectTransform>();
        if (m_rectTransform == null) m_rectTransform = gameObject.AddComponent<RectTransform>();
        m_rectTransform.anchoredPosition = MainPosition;
    }

    /// <summary>
    /// ‰Ÿ‚³‚ê‚½Û‚Ìˆ—
    /// </summary>
    /// <param name="ispush">‰Ÿ‚³‚ê‚Ä‚¢‚é‚©‚Ç‚¤‚©</param>
    public void Push(bool ispush)
    {

    }
}
