using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class CurrentCost : MonoBehaviour
{
    [SerializeField] Sprite[] m_numbers = new Sprite[10];
    [SerializeField] Image m_ten;
    [SerializeField] Image m_one;
    [SerializeField] SelectManager m_selectManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (m_selectManager == null) Debug.LogError("セレクトマネージャーがありません",gameObject);
        m_selectManager.OnCostChange += UpdateCost;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    /// <summary>
    /// コスト更新
    /// </summary>
    /// <param name="cost"></param>
    void UpdateCost(int cost)
    {
        // 十の位と一の位を取得
        int ten = cost / 10;
        int one = cost % 10;

        // 十の位が0の場合は0スプライトを設定
        m_ten.sprite = m_numbers[ten];
        m_one.sprite = m_numbers[one];
    }
}
