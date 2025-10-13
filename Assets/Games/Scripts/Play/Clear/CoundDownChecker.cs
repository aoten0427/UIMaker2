using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// カウントダウンシステム　IHPbarを使って勝敗判定
/// </summary>
public class CoundDownChecker : ClearChecker
{
    //HPバー
    List<IHPgage> m_hpbars = new List<IHPgage>();

    /// <summary>
    /// コンストラクタ
    /// </summary>
    /// <param name="clearCenter"></param>
    public CoundDownChecker(ClearCenter clearCenter) : base(clearCenter)
    {
    }

    public override ClearType GetClearType() { return ClearChecker.ClearType.CountDownCheck; }

    /// <summary>
    /// hpbar登録
    /// </summary>
    /// <param name="hpbar"></param>
    public void Registration(IHPgage hpbar)
    {
        m_hpbars.Add(hpbar);
    }

    /// <summary>
    /// クリア判定を下す
    /// </summary>
    public void CheckFinishCoundDown()
    {
        Debug.Log("チェックを開始します");
        //何もなければクリア失敗
        if (m_hpbars.Count <= 1)
        {
            clearCenter.SaveClearData(false);
            return;
        }
        //プレイヤー取得
        IHPgage player = null;
        foreach(IHPgage hPbar in m_hpbars)
        {
            if(hPbar.GetUser()==GameConfig.User.Player)player = hPbar;
        }
        if(player == null)
        {
            clearCenter.SaveClearData(false);
            return;
        }

        //敵がいた場合敵とのHPをみて勝敗を決める
        bool result = false;
        foreach (IHPgage hPbar in m_hpbars)
        {
            if (hPbar.GetUser() == GameConfig.User.Enemy)
            {
                result = HPJudge(player);
                clearCenter.SaveClearData(result);
                return;
            }
        }
    }

    /// <summary>
    /// プレイヤーと敵のHPをみて勝敗を判定
    /// </summary>
    /// <param name="playerhp"></param>
    /// <returns></returns>
    private bool HPJudge(IHPgage playerhp)
    {
        foreach(IHPgage hpbar in m_hpbars)
        {
            if (playerhp == hpbar) continue;//プレイヤーならパス
            if (hpbar.GetUser() != GameConfig.User.Enemy) continue;//敵ではないならパス
            //プレイヤーのHP割合のほうが多いなら勝ち
            if(playerhp.GetHPPersent() > hpbar.GetHPPersent())return true;
        }
        return false;
    }

    
}
