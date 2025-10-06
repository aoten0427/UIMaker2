using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// セレクトシーン管理
/// </summary>
public class SelectManager : MonoBehaviour
{
    //ステージデータ
    [SerializeField]
    List<GameObject> m_stages;
    //選択中のステージ
    StageData m_selectStage;
    //最大ステージ数
    int m_maxStage;
    //選択ステージ番号
    [SerializeField]int m_selectNumber;
    //ステージプレハブ設置場所
    readonly Vector2 STAGE_POSITION = new Vector2(40, 0);


    private void Awake()
    {
        foreach (GameObject obj in m_stages)
        {
            if (obj.GetComponents<StageData>() == null) Debug.LogWarning(obj.name + "にStageDataがありません");
            obj.SetActive(false);
        }

        m_maxStage = m_stages.Count;
        if (m_maxStage == 0 && LogConfig.UseLogLevel(LogLevel.Warn)) Debug.LogWarning("1つ以上のステージを設定してください");
        if(m_selectNumber >= m_maxStage)m_selectNumber = 0;
        if (m_maxStage > 0) SelectStage(m_selectNumber);
    }

    // Update is called once per frame
    void Update()
    {
        PickStage();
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
            LoadPlay();
        }
    }

    /// <summary>
    /// ステージ選択
    /// </summary>
    private void SelectStage(int n)
    {
        //ステージ番号が範囲内かチェック
        if (n < 0 || n >= m_maxStage) return;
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

    public void LoadTitle()
    {
        SceneManager.LoadScene("Title");
    }

    public void LoadPlay()
    {
        m_selectStage.BeginPlay();
        SceneManager.LoadScene(m_selectStage.SceneName);
    }
}
