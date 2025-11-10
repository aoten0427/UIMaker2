using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// PlaySceneでのUIを管理
/// </summary>
public class UICenter : MonoBehaviour
{
    public static readonly string NAME = "UICenter";

    //プレイヤー
    Player m_player;
    //キャンバス
    Canvas m_canvas;

    private void Awake()
    {
        gameObject.name = NAME;
    }

    /// <summary>
    /// 初期化
    /// </summary>
    public void Initialize(Player player,Canvas canvas)
    {
        m_player = player;
        m_canvas = canvas;
        LoadUIData();
    }

    /// <summary>
    /// アクティブUIデータを作成
    /// </summary>
    void LoadUIData()
    {
        //データベース取得
        UIDataList datas = UIDataList.Instance;
        //生成UI
        List<PlayUIElement> createdUIs = new List<PlayUIElement>();


        foreach (UIData data in datas.m_list)
        {
            //非アクティブの場合パス
            if (!data.Active) continue;

            //UIの生成
            GameObject ui = CreateUI(data.Type);
            PlayUIElement playUIElement = ui.GetComponent<PlayUIElement>();
            if (playUIElement == null) if(LogConfig.UseUIDebugLog(LogLevel.Error))Debug.LogError("[UICenter]PlayUIElementがついていません");

            //プレイヤーにボタンアクションを設定
            m_player.SetAction(data.ButtonType, Player.InputType.Hold, playUIElement.ButtonHoldAction);
            m_player.SetAction(data.ButtonType, Player.InputType.Press, playUIElement.ButtonPressAction);
            m_player.SetAction(data.ButtonType, Player.InputType.Release, playUIElement.ButtonReleaseAction);

            //各UIデータにプレイヤーをセット
            playUIElement.InitializePlayerData(m_player);

            createdUIs.Add(playUIElement);
        }

        SetupUISynergies(createdUIs);
    }

    /// <summary>
    /// UI間の連携を設定
    /// </summary>
    void SetupUISynergies(List<PlayUIElement> allUIs)
    {
        // 各UIに全UIリストを渡して、必要なものを探させる
        foreach (var ui in allUIs)
        {
            ui.SetupSynergies(allUIs);
        }
    }

    /// <summary>
    /// UI要素の生成
    /// </summary>
    /// <param name="type"></param>
    /// <returns></returns>
    GameObject CreateUI(UIType type)
    {
        GameObject newObj = new GameObject();
        newObj.transform.parent = transform;
        newObj.transform.localScale = Vector3.one;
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
                newObj.AddComponent<AttackUI>();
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
            case UIType.Shield:
                newObj.AddComponent<ShieldUI>();
                break;
            // プレイヤーステータス
            case UIType.HP:
                newObj.AddComponent<HPGageUI>();
                break;
            case UIType.MP:
                break;
            case UIType.Stamina:
                newObj.AddComponent<StaminaUI>();
                break;
            case UIType.StatusEffect:
                break;
            case UIType.Temperature:
                break;
            case UIType.ExperienceMeter:
                break;
            // ゲームルール
            case UIType.CountDown:
                newObj.AddComponent<CountDownUI>();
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
            case UIType.HeartHP:
                newObj.AddComponent<HeartHPUI>();
                break;
            case UIType.Bomb:
                newObj.AddComponent<BombUI>();
                break;
            default:
                break;
        }
        return newObj;
    }
}
