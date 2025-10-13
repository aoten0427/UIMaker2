using System.Collections.Generic;
using Unity.XR.OpenVR;
using UnityEngine;

/// <summary>
/// プレイシーンでのUI基底
/// </summary>
public abstract class PlayUIElement : UIElement
{
    //モデル
    UIModel m_model;
    //ビュー
    GameObject m_viewObject;
    UIView m_view;
    //キャンバス
    Canvas m_canvas;

    /// <summary>
    /// 初期化
    /// </summary>
    /// <param name="type"></param>
    public override void Initialize(UIType type)
    {
        //UIElementの初期化
        base.Initialize(type);
        //名前を設定
        gameObject.name = UIData.Name;

        transform.localPosition = Vector3.zero;

        if(LogConfig.UseUIDebugLog())Debug.Log(UIData.Name + "作成");

        //モデル生成
        m_model = MakeModel();
        m_model.ModelData = UIData.ModelData;
        m_model.Initialize();
        

        //ビュー生成
        if (UIData.ViewObjct == null&&LogConfig.UseUIDebugLog(LogLevel.Error)) Debug.LogError("ビューオブジェクトがありません");
        m_viewObject = Instantiate(UIData.ViewObjct, transform);
        m_view = m_viewObject.GetComponent<UIView>();
        if (m_view == null&& LogConfig.UseUIDebugLog(LogLevel.Warn)) Debug.LogWarning("ビューオブジェクトにUIViewがありません");

        //ビューデータ初期化
        m_view.MainPosition = UIData.m_viewPosition;
        m_view.Initialize();


        if (LogConfig.UseUIDebugLog()) Debug.Log(UIData.Name + "作成終了");

    }

    /// <summary>
    /// プレイヤー情報をセット
    /// </summary>
    /// <param name="player"></param>
    virtual public void InitializePlayerData(Player player) { }

    /// <summary>
    /// モデル作成(継承先で対応Model生成)
    /// </summary>
    /// <returns></returns>
    public abstract UIModel MakeModel();

    /// <summary>
    /// モデルの取得
    /// </summary>
    /// <typeparam name="T">モデルクラス名</typeparam>
    /// <returns></returns>
    public T GetModel<T>() where T : UIModel
    {
        if (m_model is T typedModel)
        {
            return typedModel;
        }

        if(LogConfig.UseUIDebugLog(LogLevel.Warn)) Debug.LogWarning("指定されたモデルを持っていません");
        return default(T);
    }

    /// <summary>
    /// ビュー取得
    /// </summary>
    /// <typeparam name="T">ビュークラス名</typeparam>
    /// <returns></returns>
    public T GetView<T>() where T : UIView
    {
        T view = m_viewObject.GetComponent<T>();
        if (view == null)
        {
            if (LogConfig.UseUIDebugLog(LogLevel.Warn)) Debug.LogWarning("指定されたビューを持っていません");
        }
        return view;
    }

    /// <summary>
    /// 連携UI設定
    /// </summary>
    /// <param name="allUIs"></param>
    public virtual void SetupSynergies(List<PlayUIElement> allUIs) { }

    /// <summary>
    /// 更新処理　modelを更新
    /// </summary>
    private void FixedUpdate()
    {
        m_model.Update();
    }

    /// <summary>
    /// ボタンプレスアクション
    /// </summary>
    /// <param name="player"></param>
    public void ButtonHoldAction(Player player)
    {
        m_model.ButtonHoldAction(player);
    }

    /// <summary>
    /// ボタンプレスアクション
    /// </summary>
    /// <param name="player"></param>
    public void ButtonPressAction(Player player)
    {
       m_model.ButtonPressAction(player);
    }

    /// <summary>
    /// ボタンリリースアクション
    /// </summary>
    /// <param name="player"></param>
    public void ButtonReleaseAction(Player player)
    {
       m_model.ButtonReleaseAction(player);
    }
}
