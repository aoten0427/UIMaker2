using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// プレイシーン管理
/// </summary>
public class PlayManager : MonoBehaviour
{
    private static PlayManager s_instance = null;


    #region 変数
    //プレイヤー
    [SerializeField]Player m_player;
    //キャンバス
    [SerializeField]Canvas m_canvas;
    //クリアデータ
    [SerializeField]ClearData m_clearData;
    //UIセンター
    UICenter m_uiCenter;
    
    //クリアセンター
    ClearCenter m_clearCenter;
    
    #endregion

    #region プロパティ
    public UICenter UICenter => m_uiCenter;
    public ClearCenter ClearCenter => m_clearCenter;
    #endregion



    #region 初期化
    private void Awake()
    {
        CreateInstance();

        if (m_player == null && LogConfig.UseLogLevel(LogLevel.Warn)) Debug.LogWarning("プレイヤーがいません");
        if (m_canvas == null && LogConfig.UseLogLevel(LogLevel.Warn)) Debug.LogWarning("キャンバスがありません");
        if(m_clearData == null)m_clearData = ClearData.Instance;

        //UIセンターを生成
        GameObject uICenterObject = m_canvas.gameObject;
        uICenterObject.transform.parent = transform;
        m_uiCenter = uICenterObject.AddComponent<UICenter>();
        //クリアセンター作成
        GameObject clearCenter = new GameObject();
        clearCenter.transform.parent = transform;
        m_clearCenter = clearCenter.AddComponent<ClearCenter>();
        //初期化
        Initialize();
    }

    /// <summary>
    /// 初期化
    /// </summary>
    private void Initialize()
    {
        m_player.Initialize();
        m_clearCenter.Initialize(m_clearData);
        m_uiCenter.Initialize(m_player, m_canvas);
    }
    #endregion

    #region インスタンス
    /// <summary>
    /// インスタンス生成
    /// </summary>
    private void CreateInstance()
    {
        if (s_instance == null)
        {
            s_instance = this;
        }
        else
        {
            Debug.LogWarning("PlayManagerが複数あります");
        }
    }

    /// <summary>
    /// インスタンス取得
    /// </summary>
    public static PlayManager Instance
    {
        get
        {
            if (s_instance != null)
            {
                return s_instance;
            }
            else
            {
                Debug.LogError("PlayManagerがありません");
            }
            return null;
        }

    }
    #endregion


    #region 破壊時 
    /// <summary>
    /// 破壊時に現在のインスタンスも破壊
    /// </summary>
    private void OnDestroy()
    {
        s_instance = null;
    }
    #endregion

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene("Select");
        }
        if(Input.GetKeyDown(KeyCode.R))
        {
            
            string currentSceneName = SceneManager.GetActiveScene().name;
            SceneManager.LoadScene(currentSceneName);
        }
    }
}
