using UnityEngine;
using UnityEngine.UI;
using static System.Net.Mime.MediaTypeNames;

public class StageNumber : MonoBehaviour
{
    [SerializeField] Sprite[] m_numbers = new Sprite[10];
    [SerializeField] UnityEngine.UI.Image m_ten;
    [SerializeField] UnityEngine.UI.Image m_one;
    [SerializeField] SelectManager m_selectManager;



    private void Start()
    {
        if (m_selectManager == null)
        {
            Debug.LogError("SelectManager が設定されていません");
            return;
        }

        m_selectManager.OnStageChange += NumberChange;
    }

    /// <summary>
    /// ステージ番号を次へ
    /// </summary>
    public void SelectNextStage()
    {
        m_selectManager.StageChange(1);
    }

    /// <summary>
    /// ステージ番号を前に
    /// </summary>
    public void SelectPreviousStage()
    {
        m_selectManager.StageChange(-1);
    }


    /// <summary>
    /// 番号変更
    /// </summary>
    /// <param name="number"></param>
    private void NumberChange(StageData stage)
    {
        if (stage == null) return;

        int number = stage.Number;

        // 十の位と一の位を取得
        int ten = number / 10;
        int one = number % 10;

        // 十の位が0の場合は0スプライトを設定
        m_ten.sprite = m_numbers[ten];
        m_one.sprite = m_numbers[one];
    }
}
