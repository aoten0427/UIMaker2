using UnityEngine;
using UnityEngine.UI;

public class SelectUIElementView : MonoBehaviour
{
    enum IconColor
    { 
        Button,
        Gage,
        Rules
    }


    [SerializeField] Image m_iconColorImage;
    [SerializeField]IconColor m_iconColor;


    void Start()
    {
        switch (m_iconColor)
        {
            case IconColor.Button:
                m_iconColorImage.color = new Color(1, 0.3921569f, 0,1);
                break;
            case IconColor.Gage:
                m_iconColorImage.color= Color.green;
                break;
            case IconColor.Rules:
                m_iconColorImage.color= Color.blue;
                break;
        }
    }

}
