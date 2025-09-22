using UnityEngine;

/// <summary>
/// ゴール
/// </summary>
public class Goal:MonoBehaviour
{
    GoalChecker m_checker;

    /// <summary>
    /// ゴールチェッカーを取得
    /// </summary>
    private void Awake()
    {
        m_checker = PlayManager.Instance.ClearCenter.CreateChecker<GoalChecker>(ClearChecker.ClearType.GoalCheck);
    }

    /// <summary>
    /// プレイヤーに当たったらゴール
    /// </summary>
    /// <param name="collision"></param>
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            m_checker.Goal();
            Debug.Log("Goal");
        }
    }

}
