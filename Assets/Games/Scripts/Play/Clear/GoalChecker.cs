using UnityEngine;

/// <summary>
/// ゴール用チェッカー
/// </summary>
public class GoalChecker : ClearChecker
{
    /// <summary>
    /// コンストラクタ
    /// </summary>
    /// <param name="clearCenter"></param>
    public GoalChecker(ClearCenter clearCenter) : base(clearCenter)
    {
    }

    public override ClearType GetClearType() { return ClearChecker.ClearType.GoalCheck; }

    //ゴール
    public void Goal()
    {
        clearCenter.SaveClearData(true);
    }

    
}
