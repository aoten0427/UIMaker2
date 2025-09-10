using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(menuName = "Scriptable/UIData")]
public class UIDataList : ScriptableObject
{
    public static readonly string NAME = "UIDataList";

    public List<UIData> m_list = new List<UIData>();

    //対応UIを返す
    public UIData SearchData(UIType type)
    {
        foreach (UIData uIData in m_list)
        {
            if (uIData.Type == type) return uIData;
        }
        return null;
    }
}


//各UIの基本データ
[System.Serializable]
public class UIData
{
    //タイプ
    [SerializeField]
    private UIType m_type;
    //名前
    [SerializeField]
    private string m_name;
    //コスト
    [SerializeField]
    private int m_cost;
    //有効フラグ
    [SerializeField]
    private bool m_active;
    //対応ボタン
    [SerializeField]
    private ButtonType m_buttonType;
    //ビュー
    [SerializeField]
    GameObject m_viewObject;
    //描画位置
    [SerializeField]
    public Vector2 m_viewPosition;

    //アクセッサー
    public UIType Type => m_type;
    public string Name => m_name;
    public int Cost => m_cost;
    public bool Active { get { return m_active; }set { m_active = value; } }
    public ButtonType ButtonType { get {  return m_buttonType; } set {  m_buttonType = value; } }
    public GameObject ViewObjct => m_viewObject;
    public Vector2 ViewPosition { get { return m_viewPosition; } set { m_viewPosition = value; } }
}
