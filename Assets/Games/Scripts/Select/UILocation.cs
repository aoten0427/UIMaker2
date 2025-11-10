using UnityEngine;

/// <summary>
/// UIの設置場所
/// </summary>
public class UILocation : MonoBehaviour
{
    //自身のボタンタイプ
    [SerializeField]
    ButtonType m_buttonType;
    public ButtonType Button { get { return m_buttonType; } }
    //トランスフォーム
    RectTransform m_rectTransform;
    //座標
    Vector2 m_position;
    public Vector2 Position { get { return m_position; } }
    //入っているもの
    MoveSelectUIElement m_moveSelectUI;
    //UIタイプ
    private UIType m_uiType;
    public UIType UIType { get { return m_uiType; } set { m_uiType = value; } }

    SelectManager m_selectManager;

    private void Awake()
    {
        m_rectTransform = GetComponent<RectTransform>();
        if (m_rectTransform == null && LogConfig.UseLogLevel(LogLevel.Warn)) Debug.LogWarning("RectTransformがありません");
        m_position = m_rectTransform.anchoredPosition;

        m_selectManager = FindFirstObjectByType<SelectManager>();
        if (m_selectManager == null) Debug.LogWarning("セレクトマネージャーがありません");

        RegisterToMouseFollowers();
    }

    /// <summary>
    /// UIデータにイベントを設定
    /// </summary>
    void RegisterToMouseFollowers()
    {
        // シーン内のすべてのMouseFollowerを検索
        SelectUIElement[] allFollowers = Object.FindObjectsByType<SelectUIElement>(FindObjectsSortMode.None);

        foreach (SelectUIElement element in allFollowers)
        {
            //イベントを登録
            element.OnDragEndEvent += OnDragEndHandler;
        }
    }

    /// <summary>
    /// UIデータを消去
    /// </summary>
    public void DeleteUIData() 
    { 
        m_moveSelectUI = null;
        m_uiType = UIType.None;
        m_selectManager.CalculationCost();
    }

    private void OnDragEndHandler(MoveSelectUIElement follower)
    {
        if (!gameObject.activeInHierarchy) return;
        if (IsWithinAcceptanceRange(follower.GetComponent<RectTransform>()))
        {
            follower.transform.position = transform.position;
            follower.transform.SetParent(transform, true);
            follower.m_location = this;
            m_uiType = follower.UIType;
            m_moveSelectUI = follower;
            m_selectManager.CalculationCost();
        }
    }

    /// <summary>
    /// 指定されたRectTransformが受け入れ範囲内にあるかチェック
    /// WorldSpaceキャンバスがScreenSpace-Overlayの子である構成に対応
    /// </summary>
    private bool IsWithinAcceptanceRange(RectTransform otherRect)
    {
        if (m_moveSelectUI) return false;

        // 親のScreenSpace-Overlayキャンバスのスケールファクターを取得
        Canvas rootCanvas = m_rectTransform.GetComponentInParent<Canvas>();
        while (rootCanvas.transform.parent != null && rootCanvas.transform.parent.GetComponent<Canvas>() != null)
        {
            rootCanvas = rootCanvas.transform.parent.GetComponent<Canvas>();
        }
        
        float canvasScaleFactor = rootCanvas.scaleFactor;

        // 両方の位置を取得（同じスケール空間内）
        Vector3 thisCenter = m_rectTransform.position;
        Vector3 otherCenter = otherRect.position;

        // サイズ計算（ルートキャンバスのスケールファクターを考慮）
        Vector2 thisSize = m_rectTransform.rect.size * m_rectTransform.lossyScale;
        float halfWidth = thisSize.x * 0.5f;
        float halfHeight = thisSize.y * 0.5f;

        Vector2 otherSize = otherRect.rect.size * otherRect.lossyScale;
        float otherWidth = otherSize.x * 0.3f;
        float otherHeight = otherSize.y * 0.3f;

        // X軸とY軸の距離を計算
        float distanceX = Mathf.Abs(thisCenter.x - otherCenter.x) - otherWidth;
        float distanceY = Mathf.Abs(thisCenter.y - otherCenter.y) - otherHeight;

        // 両方の距離が受け入れ範囲内にあるかチェック
        return distanceX <= halfWidth && distanceY <= halfHeight;
    }
}
