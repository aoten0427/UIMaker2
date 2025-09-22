using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ステージのデータ
/// </summary>
public class StageData : MonoBehaviour
{
    //シーン名
    [SerializeField]
    string m_sceneName;
    public string SceneName { get { return m_sceneName; } }
    //UIの設置場所
    List<UILocation> m_uis = new List<UILocation>();
    //キャンバス
    Canvas m_canvas;

    void Start()
    {
        //キャンバス取得
        m_canvas = GetComponentInParent<Canvas>();

        //UIの設置場所を取得
        foreach (Transform child in transform)
        {
            UILocation ui = child.GetComponent<UILocation>();
            if (ui != null)
            {
                m_uis.Add(ui);
            }
        }
    }

    /// <summary>
    /// ステージ開始時呼び出し
    /// </summary>
    public void BeginPlay()
    {
        UIDataList list = Resources.Load<UIDataList>(UIDataList.NAME);

        //一度アクティブフラグをオフに
        foreach (UIData ui in list.m_list)
        {
            ui.Active = false;
        }

        //設置されているUIのデータをセット
        foreach(UILocation location in m_uis)
        {
            if (location.UIType == UIType.None) continue;

            UIData data = list.SearchData(location.UIType);
            data.Active = true;
            data.ButtonType = location.Button;
            //キャンバスのスケールファクター分座標変更
            data.ViewPosition = location.Position / m_canvas.scaleFactor;
        }
    }
}
