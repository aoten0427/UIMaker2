
using UnityEngine;
using UnityEngine.UI;

public class TargetCost : MonoBehaviour
{
    [SerializeField] Sprite[] m_numbers = new Sprite[10];
    //ランクコスト

    [SerializeField] Image m_ten1;
    [SerializeField] Image m_one1;
    [SerializeField] Image m_ten2;
    [SerializeField] Image m_one2;
    [SerializeField] Image m_ten3;
    [SerializeField] Image m_one3;

    [SerializeField] SelectManager m_selectManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (m_selectManager == null) Debug.LogError("セレクトマネージャーがありません", gameObject);
        m_selectManager.OnStageChange += TargetCostUpdate;
    }


    void TargetCostUpdate(StageData stageData)
    {
        if (stageData == null) return;
        var evaluationCost = stageData.EvaluationConst;

        CostUpdate(m_ten3, m_one3, evaluationCost[0]);
        CostUpdate(m_ten2, m_one2, evaluationCost[1]);
        CostUpdate(m_ten1, m_one1, evaluationCost[2]);
    }

    private void CostUpdate(Image Iten,Image Ione,int cost)
    {
        int number = cost;

        // 十の位と一の位を取得
        int ten = number / 10;
        int one = number % 10;

        // 十の位が0の場合は0スプライトを設定
        Iten.sprite = m_numbers[ten];
        Ione.sprite = m_numbers[one];
    }
}
