using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ステージのデータ
/// </summary>
public class StageData : MonoBehaviour
{
    //ステージ番号
    [SerializeField] int m_number = 0;
    public int Number { get { return m_number; } }
    //シーン名
    [SerializeField]string m_sceneName;
    public string SceneName { get { return m_sceneName; } }
    //UIの設置場所
    List<UILocation> m_uis = new List<UILocation>();
    //キャンバス
    Canvas m_canvas;
    //評価コスト
    [SerializeField]int[] m_evaluationCost = new int[3] { 3,2,1};
    public int[] EvaluationConst { get { return m_evaluationCost; } }
    //クリアデータ
    [SerializeField] ClearData m_clearData;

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

        if (m_clearData == null) m_clearData = ClearData.Instance;
        
    }

    /// <summary>
    /// ステージ開始時呼び出し
    /// </summary>
    public void BeginPlay()
    {
        //クリアデータにコストを記録
        m_clearData.EvaluationCost[0] = m_evaluationCost[0];
        m_clearData.EvaluationCost[1] = m_evaluationCost[1];
        m_clearData.EvaluationCost[2] = m_evaluationCost[2];


        UIDataList list = Resources.Load<UIDataList>(UIDataList.NAME);
        //一度アクティブフラグをオフに
        foreach (UIData ui in list.m_list)
        {
            ui.Active = false;
        }

        int useCost = 0;
        //設置されているUIのデータをセット
        foreach(UILocation location in m_uis)
        {
            if (location.UIType == UIType.None) continue;

            UIData data = list.SearchData(location.UIType);
            data.Active = true;
            data.ButtonType = location.Button;
            //キャンバスのスケールファクター分座標変更
            data.ViewPosition = location.Position * 1.5f;
            //コストを加算
            useCost += data.Cost;
        }
        m_clearData.UseCost = useCost;
        m_clearData.SelectScene = m_sceneName;
        m_clearData.StageNumber = m_number - 1;
    }

    /// <summary>
    /// コストを返す
    /// </summary>
    /// <returns></returns>
    public int GetCurrentCost()
    {
        UIDataList list = Resources.Load<UIDataList>(UIDataList.NAME);

        int useCost = 0;
        //設置されているUIのデータをセット
        foreach (UILocation location in m_uis)
        {
            if (location.UIType == UIType.None) continue;

            UIData data = list.SearchData(location.UIType);
            //コストを加算
            useCost += data.Cost;
        }
        return useCost;
    }
}
