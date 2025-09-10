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


    private void Awake()
    {
        m_rectTransform = GetComponent<RectTransform>();
        if (m_rectTransform == null) Debug.LogWarning("RectTransformがありません");
        m_position = m_rectTransform.anchoredPosition;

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
    public void DeleteUIData() { m_moveSelectUI = null; m_uiType = UIType.None; }

    private void OnDragEndHandler(MoveSelectUIElement follower)
    {
        if (IsWithinAcceptanceRange(follower.GetComponent<RectTransform>()))
        {
            follower.transform.position = transform.position;
            follower.transform.SetParent(transform, true);
            follower.m_location = this;
            m_uiType = follower.UIType;
        }
    }

        // 指定されたRectTransformが受け入れ範囲内にあるかチェック
    private bool IsWithinAcceptanceRange(RectTransform otherRect)
    {
        if (m_moveSelectUI) return false;

        // 両方のRectTransformの中心位置をワールド座標で取得
        Vector3 thisCenter = m_rectTransform.position;
        Vector3 otherCenter = otherRect.position;

        // 固定オブジェクトの幅と高さの半分（受け入れ範囲）
        Vector2 thisSize = m_rectTransform.rect.size * m_rectTransform.localScale;
        float halfWidth = thisSize.x * 0.5f;
        float halfHeight = thisSize.y * 0.5f;

        Vector2 otherSize = otherRect.rect.size * otherRect.localScale;
        float otherWidth = otherSize.x * 0.3f;
        float otherHeidht = otherSize.y * 0.3f;

        // X軸とY軸の距離を計算
        float distanceX = Mathf.Abs(thisCenter.x - otherCenter.x) - otherWidth;
        float distanceY = Mathf.Abs(thisCenter.y - otherCenter.y) - otherHeidht;

        // 両方の距離が受け入れ範囲内にあるかチェック
        return distanceX <= halfWidth && distanceY <= halfHeight;
    }
}
