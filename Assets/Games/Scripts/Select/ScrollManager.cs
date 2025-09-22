using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// UIを設置するスクロールバーの管理
/// </summary>
public class ScrollManager : MonoBehaviour
{
    ScrollRect m_scrollRect;

    private void Awake()
    {
        m_scrollRect = GetComponent<ScrollRect>();
        if (m_scrollRect == null) Debug.LogWarning("ScrollRectがありません");

        //子からSelectUIElementを持っているものを取得
        SelectUIElement[] selectUIElements = GetComponentsInChildren<SelectUIElement>();
        //イベントを設定
        foreach (SelectUIElement selectUIElement in selectUIElements)
        {
            selectUIElement.OnPointerEvent += DragEvent;
        }
    }

    /// <summary>
    /// UIがドラッグされている場合はスクロールを切る
    /// </summary>
    /// <param name="drag"></param>
    private void DragEvent(bool drag)
    {
        m_scrollRect.enabled = !drag;
    }
}
