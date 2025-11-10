using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HeartHPUIView : UIView
{
    
    [SerializeField] private int m_maxNumber = 5;//最大個数
    private int m_currentNumber = 0;
    [SerializeField]List<Image> m_heartImages = new List<Image>();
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
        if (Input.GetKeyUp(KeyCode.Space))
        {
            ChangeHP(3);
        }
    }

    public void ChangeHP(int hearttotal)
    {
        m_currentNumber = hearttotal;
        for(int i = 0; i < m_heartImages.Count; i++)
        {
            m_heartImages[i].gameObject.SetActive(true);
            if (i >= m_currentNumber)
            {
                m_heartImages[i].gameObject.SetActive(false);
            }
        }
    }
}
