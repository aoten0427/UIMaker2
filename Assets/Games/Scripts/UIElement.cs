using UnityEngine;



/// <summary>
/// UI要素の基底
/// </summary>
public abstract class UIElement : MonoBehaviour
{
    //タイプデータ
    [SerializeField]
    private UIType m_uitype;
    public UIType UIType {  get { return m_uitype; } }
    //UIデータ
    private UIData m_uiData;
    public UIData UIData{ get {return m_uiData;} }

    /// <summary>
    /// 初期化
    /// </summary>
    /// <param name="type"></param>
    public virtual void Initialize(UIType type)
    {
        //タイプをセット
        m_uitype = type;
        //UIデータの取得
        UIDataList datas = Resources.Load<UIDataList>(UIDataList.NAME);
        m_uiData = datas.SearchData(type);
    }
}
