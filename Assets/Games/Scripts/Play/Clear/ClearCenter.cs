using NUnit.Framework;
using System.Collections.Generic;
using System.Data;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// クリア要件を管理
/// </summary>
public class ClearCenter:MonoBehaviour
{
    //オブジェクト名
    public static readonly string NAME = "ClearCenter";
    //生成クリアチェッカー
    List<ClearChecker> m_clearCheckers = new List<ClearChecker>();
    //クリアデータ
    ClearData m_clearData;

    bool m_islock = false;

    /// <summary>
    /// 
    /// </summary>
    private void Awake()
    {
        gameObject.name = NAME;
    }

    public void Initialize(ClearData cleardata = null)
    {
        m_clearData = cleardata;
        CreateChecker<TargetChecker>(ClearChecker.ClearType.TargetCheck);
    }

    /// <summary>
    /// チェッカーを生成
    /// </summary>
    /// <param name="clearType"></param>
    /// <returns></returns>
    public T CreateChecker<T>(ClearChecker.ClearType clearType) where T : ClearChecker
    {
        //タイプに対応したチェッカーを生成
        ClearChecker checker;
        switch (clearType)
        {
            case ClearChecker.ClearType.GoalCheck:
                checker = new GoalChecker(this);
                break;
            case ClearChecker.ClearType.CountDownCheck:
                checker = new CoundDownChecker(this);
                break;
            case ClearChecker.ClearType.HPCheck:
                checker = new PlayerHPChecker(this);
                break;
            case ClearChecker.ClearType.TargetCheck:
                checker = new TargetChecker(this);
                break;
            default:
                return null;
        }
        
        //チェッカーのタイプを判断
        if(checker is T typeModel)
        {
            m_clearCheckers.Add(checker);
            return typeModel;
        }

        if (LogConfig.UseLogLevel(LogLevel.Warn)) Debug.LogWarning(clearType + "に対応したクラスではありません");
        return null;
    }

    /// <summary>
    /// 対応チェッカーを返す
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public T CheckerAccess<T>() where T : ClearChecker
    {
        foreach(var checker in m_clearCheckers)
        {
            if (checker is T typeModel) return typeModel;
        }
        return null;
    }

    /// <summary>
    /// クリアデータを記録
    /// </summary>
    /// <param name="isclear"></param>
    public void SaveClearData(bool isclear)
    {
        if(m_islock) return;

        m_islock = true;
        m_clearData.IsClear = isclear;

        //todo終了処理


        SceneManager.LoadScene("Result");
    }
}
