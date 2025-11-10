using System.Collections.Generic;
using System;
using UnityEngine;
using R3;
using R3.Triggers;
using System.Linq;

/// <summary>
/// プレイヤー
/// </summary>
public class Player : Character
{
    // 入力タイプ
    public enum InputType
    {
        Press,
        Hold,
        Release
    }

    //キーと入力タイプとそれに対応したアクション
    private Dictionary<ButtonType, Dictionary<InputType, Action<Player>>> m_buttonActions =
        new Dictionary<ButtonType, Dictionary<InputType, Action<Player>>>();

    PlayerView m_playerView;
    public PlayerView PlayerView => m_playerView;

    #region プレイヤーに対する各アクション
    //プレイヤーがダメージを受けた処理
    public event Action<DamageBox> OnPlayerDamage;
    //プレイヤーの状態
    private List<IPlayerCondition> m_conditions = new List<IPlayerCondition>();
    public void RegisterCondition(IPlayerCondition condition){ m_conditions.Add(condition);}
    #endregion

    public override CharacterType GetCharacterType()
    {
        return CharacterType.Player;
    }

    //HPチェッカー
    PlayerHPChecker m_hpchecker;

    /// <summary>
    /// 初期化
    /// </summary>
    public new void Initialize()
    {
        //キャラクターデータの初期化
        base.Initialize();
        //ボタン処理を初期化
        InitializeButtonAction();
        //ビュー作成
        m_playerView = GetComponent<PlayerView>();
        if (m_playerView == null) Debug.LogWarning("PlayerViewがありません");
        m_playerView.Initialize();
        //HPクリア処理生成
        m_hpchecker = PlayManager.Instance.ClearCenter.
            CreateChecker<PlayerHPChecker>(ClearChecker.ClearType.HPCheck);
    }

    private void Update()
    {
        //地上データ更新
        UpdateGroundState();
    }


    /// <summary>
    /// ボタンのアクションの初期化
    /// </summary>
    void InitializeButtonAction()
    {
        // すべてのボタンタイプに対して辞書を初期化
        foreach (ButtonType buttonType in Enum.GetValues(typeof(ButtonType)))
        {
            if (buttonType == ButtonType.None) continue;

            m_buttonActions[buttonType] = new Dictionary<InputType, Action<Player>>
            {
                { InputType.Press, (Player player) => { } },
                { InputType.Hold, (Player player) => { } },
                { InputType.Release, (Player player) => { } }
            };
        }

        // キー入力のサブスクリプション設定
        SetupKeySubscription(KeyCode.UpArrow, ButtonType.Up);
        SetupKeySubscription(KeyCode.DownArrow, ButtonType.Down);
        SetupKeySubscription(KeyCode.LeftArrow, ButtonType.Left);
        SetupKeySubscription(KeyCode.RightArrow, ButtonType.Right);
        SetupKeySubscription(KeyCode.Z, ButtonType.Z);
        SetupKeySubscription(KeyCode.X, ButtonType.X);
        SetupKeySubscription(KeyCode.C, ButtonType.C);
    }

    /// <summary>
    /// キー入力のサブスクリプションを設定
    /// </summary>
    /// <param name="keyCode">監視するキーコード</param>
    /// <param name="buttonType">対応するボタンタイプ</param>
    private void SetupKeySubscription(KeyCode keyCode, ButtonType buttonType)
    {

        // キーが押された瞬間
        this.UpdateAsObservable()
            .Where(_ => Input.GetKeyDown(keyCode))
            .Subscribe(_ => m_buttonActions[buttonType][InputType.Press](this))
            .AddTo(this);

        // キーが押されている間
        this.UpdateAsObservable()
            .Where(_ => Input.GetKey(keyCode))
            .Subscribe(_ => m_buttonActions[buttonType][InputType.Hold](this))
            .AddTo(this);

        // キーが離された瞬間
        this.UpdateAsObservable()
            .Where(_ => Input.GetKeyUp(keyCode))
            .Subscribe(_ => m_buttonActions[buttonType][InputType.Release](this))
            .AddTo(this);
    }

    /// <summary>
    /// アクションをセット
    /// </summary>
    /// <param name="buttonType">ボタンタイプ</param>
    /// <param name="inputType">入力タイプ（押した瞬間/押している間/離した瞬間）</param>
    /// <param name="action">実行するアクション</param>
    public void SetAction(ButtonType buttonType, InputType inputType, Action<Player> action)
    {
        if (buttonType == ButtonType.None) return;

        //
        m_buttonActions[buttonType][inputType] = action ?? ((Player player) => { });
    }

    /// <summary>
    /// アクションセット
    /// </summary>
    /// <param name="buttonType">ボタンタイプ</param>
    /// <param name="action">実行するアクション</param>
    public void SetAction(ButtonType buttonType, Action<Player> action)
    {
        SetAction(buttonType, InputType.Hold, action);
    }

    /// <summary>
    /// ダメージ処理
    /// </summary>
    /// <param name="damagebox"></param>
    public override void Damage(DamageBox damagebox)
    {
        //無敵中ならパス
        if (m_isInvincible || m_conditions.Any(c => c.IsInvincible()))return;
        //ダメージアクション
        OnPlayerDamage?. Invoke(damagebox);
        if (m_conditions.All(c => c.IsDie()))
        {
            Dead();
        }
        else
        {
            StartCoroutine(InvincibleCoroutine());
        }

    }

    /// <summary>
    /// 死亡時処理
    /// </summary>
    public void Dead()
    {
        Debug.Log("Playerは倒れました");
        m_hpchecker.Dead();
    }

    /// <summary>
    /// 自身のアイテムを生成
    /// </summary>
    /// <param name="itemname"></param>
    /// <returns></returns>
    public GameObject CreateItem(GameObject hasitem)
    {
        
        GameObject item = Instantiate(hasitem);
        item.transform.SetParent(transform);
        return item;
    }

    protected override void BeginInvincible()
    {
        m_playerView.BeginInvincible();
    }

    protected override void EndInvincible()
    {
        m_playerView?.EndInvincible();
    }
}
