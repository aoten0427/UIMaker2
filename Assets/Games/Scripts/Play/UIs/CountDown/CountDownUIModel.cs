using R3;
using UnityEngine;

/// <summary>
/// カウントダウンモデル
/// </summary>
public class CountDownUIModel : UIModel
{
    //データ
    [CreateAssetMenu(menuName = "Scriptable/UIModelData/CountDown")]
    private class CountDownData : UIModeldata
    {
        [SerializeField]public int m_beginCount = 10;//開始時間
    }


    //カウント
    private float m_count;
    //データ
    CountDownData m_data;
    //ビューへの通知
    ReactiveProperty<int> m_countValue = new ReactiveProperty<int>();
    public Observable<int> CountValue => m_countValue;
    //チェックフラグ
    bool m_isCheck = false;
    //チェッカー
    CoundDownChecker m_checker;

    public override void Initialize()
    {
        //データ取得
        m_data = GetModelData<CountDownData>();
        if (m_data == null && LogConfig.UseUIDebugLog(LogLevel.Error)) Debug.LogError("Countdowndataがありません");
        m_count = m_data.m_beginCount;
        //チェッカーを作成
        m_checker = PlayManager.Instance.ClearCenter.CreateChecker<CoundDownChecker>(ClearChecker.ClearType.CountDownCheck);
    }

    /// <summary>
    /// カウントダウン
    /// </summary>
    public override void Update()
    {
        m_count -= Time.deltaTime;
        m_countValue.Value = (int)m_count;
        if (m_countValue.Value < 0&&!m_isCheck)
        {
            Check();
        }
    }

    /// <summary>
    /// チェッカー起動
    /// </summary>
    private void Check()
    {
        m_checker.CheckFinishCoundDown();
        m_isCheck = true;
    }
}
