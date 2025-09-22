using UnityEngine;

/// <summary>
/// プレイヤーのHPでクリア判断
/// </summary>
public class PlayerHPChecker : ClearChecker
{

    /// <summary>
    /// コンストラクタ
    /// </summary>
    /// <param name="clearCenter"></param>
    public PlayerHPChecker(ClearCenter clearCenter) : base(clearCenter)
    {
    }

    public override ClearType GetClearType() { return ClearChecker.ClearType.HPCheck; }

    /// <summary>
    /// 死亡
    /// </summary>
    public void Dead()
    {
        clearCenter.SaveClearData(false);
    }

    
}
