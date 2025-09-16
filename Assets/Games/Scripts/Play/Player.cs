using System.Collections.Generic;
using System;
using UnityEngine;
using R3;
using R3.Triggers;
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

    Animator m_animator;
    public Animator PlayerAnimator { get { return m_animator; } }
    SpriteRenderer m_spriteRenderer;
    public SpriteRenderer PlayerSpriteRender {  get { return m_spriteRenderer; } }

    private new void Awake()
    {
        base.Awake();
        InitializeButtonAction();
        m_spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        if (m_spriteRenderer != null) Debug.LogWarning("プレイヤーにSpiteRenderがありません");
        m_animator = GetComponent<Animator>();
        if (m_animator == null) Debug.LogWarning("プレイヤーにアニメーターがありません");
    }

    private void Update()
    {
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
}
