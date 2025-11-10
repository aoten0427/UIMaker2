using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class ButtonUIView : UIView
{
    RectTransform m_rectTransform;

    public Image targetImage;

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
        ////テスト用
        //if (Keyboard.current.aKey.isPressed)
        //{
        //    Push(true);
        //}
        //else
        //{
        //    Push(false);
        //}

        
    }

    /// <summary>
    /// 押された際の処理
    /// </summary>
    /// <param name="ispush">押されているかどうか</param>
    public void Push(bool ispush)
    {
        if(ispush == true)
        {
            targetImage.color = new Color(0.5f, 0.5f, 0.5f);
        }
        else if(ispush == false)
        {
            targetImage.color = new Color(1.0f, 1.0f, 1.0f);
        }
    }
}
