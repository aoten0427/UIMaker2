using UnityEngine;

/// <summary>
/// クリア時データ
/// </summary>
[CreateAssetMenu(menuName = "Scriptable/ClearData")]
public class ClearData:ScriptableObject
{
    //オブジェクト名
    public static readonly string NAME = "ClearData";
    static ClearData s_instance;
    //インスタンス取得
    public static ClearData Instance
    {
        get
        {
            if (s_instance == null)
            {
                s_instance = Resources.Load<ClearData>(NAME);
                if (s_instance == null)
                {
                    if (LogConfig.UseUIDebugLog(LogLevel.Error)) Debug.LogError("ResourcesにClearDataがありません: " + NAME);
                }
            }
            return s_instance;
        }
    }

    //現在のシーン名
    [SerializeField] private string m_selectScene;
    //ステージ番号
    [SerializeField] private int m_stageNumber = 0;
    //クリア状態
    [SerializeField]bool m_isClear = true;
    //使用コスト
    [SerializeField] int m_useCost = 0;
    //評価コスト
    [SerializeField] int[] m_evaluationConst = new int[3] { 3,2,1};

    //プロパティ
    public string SelectScene { get { return m_selectScene;} set { m_selectScene = value; } }
    public int StageNumber { get { return m_stageNumber; } set { m_stageNumber = value; } }
    public bool IsClear { get { return m_isClear; }set { m_isClear = value; } }
    public int UseCost {  get { return m_useCost; } set { m_useCost = value; } }
    public int[] EvaluationCost {  get { return m_evaluationConst; } set { m_evaluationConst = value; } }
}
