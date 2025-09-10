using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SelectUIElement : UIElement, IPointerDownHandler, IPointerUpHandler
{
    //座標
    RectTransform m_rectTransform;
    //UIオブジェクト
    [SerializeField]
    GameObject m_moveUIObject;
    //生成した移動UI
    private MoveSelectUIElement m_moveSelectUIElement;
    //ドロップイベント
    public event Action<MoveSelectUIElement> OnDragEndEvent;
    public event Action<bool> OnPointerEvent;
    //キャンバスオブジェクト
    private GameObject m_canvasObject;

    private void Awake()
    {
        //UIElement初期化
        Initialize(UIType);
        //必要データ取得
        m_rectTransform = GetComponent<RectTransform>();
        if (m_rectTransform == null) Debug.LogWarning("RectTransformがありません");
        if (m_moveUIObject == null) Debug.LogWarning("SelectUI"+ gameObject.name + "のmoveObjectのプレハブが設定されていません");
        m_canvasObject = GetComponentInParent<Canvas>().gameObject;
    }


    /// <summary>
    /// 設置用UIオブジェクトを生成
    /// </summary>
    private void CreateMoveObject()
    {
        GameObject moveobj = Instantiate(m_moveUIObject);
        moveobj.transform.SetParent(m_canvasObject.transform, false);
        //トランスフォーム生成
        RectTransform rect = moveobj.GetComponent<RectTransform>();
        rect.anchoredPosition = Vector2.zero;
        //移動用オブジェクト生成
        m_moveSelectUIElement = moveobj.AddComponent<MoveSelectUIElement>();
        m_moveSelectUIElement.UIType = UIType;
        m_moveSelectUIElement.OnDragEndEvent += this.OnDragEndEvent;
    }

    /// <summary>
    /// クリック時移動オブジェクトを生成する
    /// </summary>
    /// <param name="eventData"></param>
    public void OnPointerDown(PointerEventData eventData)
    {
        CreateMoveObject();
        m_moveSelectUIElement.OnPointerDown(eventData);
        if(OnPointerEvent != null)OnPointerEvent(true);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="eventData"></param>
    public void OnPointerUp(PointerEventData eventData)
    {
        if (m_moveSelectUIElement) m_moveSelectUIElement.OnPointerUp(eventData);
        m_moveSelectUIElement = null;
        if (OnPointerEvent != null) OnPointerEvent(false);
    }
}
