using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// クリア状態を記録する
/// </summary>
public abstract class ClearChecker
{
    //タイプ
    public enum ClearType
    { 
        GoalCheck,
        HPCheck,
        CountDownCheck,
        TargetCheck
    }

    //クリアセンター
    [SerializeField]
    private ClearCenter m_clearCenter;
    public ClearCenter clearCenter => m_clearCenter;

    //自身のタイプを返す
    public abstract ClearType GetClearType();

    /// <summary>
    /// コンストラクタ
    /// </summary>
    /// <param name="clearCenter"></param>
    public ClearChecker(ClearCenter clearCenter)
    {
        m_clearCenter = clearCenter;
    }

   
}
