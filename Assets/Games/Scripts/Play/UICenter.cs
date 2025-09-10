using UnityEngine;

public class UICenter : MonoBehaviour
{
    //プレイヤー
    Player m_player;
    //キャンバス
    Canvas m_canvas;

    public void SetPlayer(Player player) { m_player = player; }
    public void SetCanvas(Canvas canvas) { m_canvas = canvas; }

    private void Start()
    {
        LoadUIData();
    }

    /// <summary>
    /// アクティブUIデータを作成
    /// </summary>
    void LoadUIData()
    {
        UIDataList datas = Resources.Load<UIDataList>(UIDataList.NAME);

        foreach(UIData data in datas.m_list)
        {
            //非アクティブの場合パス
            if (!data.Active) continue;

            //UIの生成
            GameObject ui = CreateUI(data.Type);
            PlayUIElement playUIElement = ui.GetComponent<PlayUIElement>();

            //プレイヤーにボタンアクションを設定
            m_player.SetAction(data.ButtonType, Player.InputType.Hold, playUIElement.ButtonHoldAction);
            m_player.SetAction(data.ButtonType, Player.InputType.Press, playUIElement.ButtonPressAction);
            m_player.SetAction(data.ButtonType, Player.InputType.Release, playUIElement.ButtonReleaseAction);
        }
    }

    /// <summary>
    /// UI要素の生成
    /// </summary>
    /// <param name="type"></param>
    /// <returns></returns>
    public GameObject CreateUI(UIType type)
    {
        GameObject newObj = new GameObject();
        newObj.transform.parent = transform;
        switch (type)
        {
            case UIType.None:
                break;
            // プレイヤーアクション
            case UIType.Left:
                newObj.AddComponent<LeftMoveUI>();
                break;
            case UIType.Right:
                newObj.AddComponent<RightMoveUI>();
                break;
            case UIType.Jump:
                newObj.AddComponent<JumpUI>();
                break;
            case UIType.Attack:
                break;
            case UIType.Defense:
                break;
            case UIType.Bow:
                break;
            case UIType.Magic:
                break;
            case UIType.Dodge:
                break;
            case UIType.Dash:
                break;
            case UIType.Grab:
                break;
            case UIType.Throw:
                break;
            case UIType.Parry:
                break;
            case UIType.Charge:
                break;
            // プレイヤーステータス
            case UIType.HP:
                break;
            case UIType.MP:
                break;
            case UIType.Stamina:
                break;
            case UIType.StatusEffect:
                break;
            case UIType.Temperature:
                break;
            case UIType.ExperienceMeter:
                break;
            // ゲームルール
            case UIType.TimeRemaining:
                break;
            case UIType.Score:
                break;
            case UIType.Combo:
                break;
            case UIType.EnemyCount:
                break;
            // メタ
            case UIType.Settings:
                break;
            case UIType.StageName:
                break;
            case UIType.Save:
                break;
            default:
                break;
        }
        return newObj;
    }
}
