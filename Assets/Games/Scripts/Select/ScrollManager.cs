using UnityEngine;
using UnityEngine.UI;

public class ScrollManager : MonoBehaviour
{
    ScrollRect m_scrollRect;

    private void Awake()
    {
        m_scrollRect = GetComponent<ScrollRect>();
        if (m_scrollRect == null) Debug.LogWarning("ScrollRect‚ª‚ ‚è‚Ü‚¹‚ñ");

        SelectUIElement[] selectUIElements = GetComponentsInChildren<SelectUIElement>();
        foreach (SelectUIElement selectUIElement in selectUIElements)
        {
            selectUIElement.OnPointerEvent += DragEvent;
        }
    }

    private void DragEvent(bool drag)
    {
        m_scrollRect.enabled = !drag;
    }
}
