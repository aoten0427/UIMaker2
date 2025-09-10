using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;
using static UnityEditor.FilePathAttribute;

public class MoveSelectUIElement : MonoBehaviour,IPointerDownHandler, IPointerUpHandler
{
    //移動キャンバス
    [SerializeField]
    private Canvas m_canvas;
    private RectTransform m_rectTransform;
    //ドラッグフラグ
    private bool m_IsDragging = false;
    //設置場所
    public UILocation m_location { get; set; }
    //ドロップイベント
    public event Action<MoveSelectUIElement> OnDragEndEvent;
    //UIType
    private UIType m_uiType;
    public UIType UIType { get {  return m_uiType; }set { m_uiType = value; } }

    private void Awake()
    {
        m_rectTransform = GetComponent<RectTransform>();
        m_canvas = GetComponentInParent<Canvas>();
        Vector2 position;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            m_canvas.transform as RectTransform,
            Input.mousePosition,
            m_canvas.worldCamera,
            out position);
        // オブジェクトの位置をマウス位置に設定
        m_rectTransform.position = m_canvas.transform.TransformPoint(position);
    }


    // Update is called once per frame
    void Update()
    {
        if(m_IsDragging)
        {
            Vector2 position;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                m_canvas.transform as RectTransform,
                Input.mousePosition,
                m_canvas.worldCamera,
                out position);
            // オブジェクトの位置をマウス位置に設定
            m_rectTransform.position = m_canvas.transform.TransformPoint(position);
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        // 左クリックの場合のみドラッグを開始
        if (eventData.button == PointerEventData.InputButton.Left)
        {
           m_IsDragging = true;
           if(m_location)m_location.DeleteUIData();
           m_location = null;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        m_IsDragging=false;
        OnDragEndEvent?.Invoke(this);
        ////どこにも設置されていないなら削除する
        if (m_location == null)
        {
            Destroy(gameObject);
        }
    }


}
