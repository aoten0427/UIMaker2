using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SelectManager : MonoBehaviour
{
    //ステージデータ
    [SerializeField]
    List<Object> m_stages;
    //選択中のステージ
    StageData m_selectStage;
    //最大ステージ数
    int m_maxStage;
    //選択ステージ番号
    int m_selectNumber;
    //ステージプレハブ設置場所
    readonly Vector2 STAGE_POSITION = new Vector2(-30, 5);
    private void Awake()
    {
        foreach (Object obj in m_stages)
        {
            if (obj.GetComponents<StageData>() == null) Debug.LogWarning(obj.name + "にStageDataがありません");
        }

        m_maxStage = m_stages.Count;
        if (m_maxStage > 0) SelectStage(0);
    }

    // Update is called once per frame
    void Update()
    {
        PickStage();
    }

    void StageSelect()
    {
        m_selectStage.BeginPlay();
        SceneManager.LoadScene("TestPlay");
    }

    /// <summary>
    /// ステージ選択
    /// </summary>
    void PickStage()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            SelectStage(m_selectNumber - 1);
        }
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            SelectStage(m_selectNumber + 1);
        }
        if(Input.GetKeyDown(KeyCode.Space))
        {
            StageSelect();
        }
    }

    /// <summary>
    /// ステージ選択
    /// </summary>
    private void SelectStage(int n)
    {
        //ステージ番号が範囲内かチェック
        if (n < 0 || n > m_maxStage) return;
        //現在のステージのアクティブをオフに
        if (m_selectStage) m_selectStage.gameObject.SetActive(false);
        //ステージデータ取得
        m_selectStage = m_stages[n].GetComponent<StageData>();
        //ステージのアクティブをオンに
        m_selectStage.gameObject.SetActive(true);
        //ポジションをセット
        m_selectStage.GetComponent<RectTransform>().anchoredPosition = STAGE_POSITION;
        //ステージ番号更新
        m_selectNumber = n;
    }
}
