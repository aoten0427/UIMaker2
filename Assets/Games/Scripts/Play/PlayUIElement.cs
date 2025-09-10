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
        base.Initialize(type);
        //名前を設定
        gameObject.name = UIData.Name;

        transform.localPosition = Vector3.zero;

        Debug.Log(UIData.Name + "作成");

        //モデル生成
        m_model = MakeModel();

        //ビュー生成
        if (UIData.ViewObjct == null) Debug.LogError("ビューオブジェクトがありません");
        m_viewObject = Instantiate(UIData.ViewObjct, transform);
        m_view = m_viewObject.GetComponent<UIView>();
        if (m_view == null) Debug.LogWarning("ビューオブジェクトにUIViewがありません");

        //ビューデータ初期化
        m_view.MainPosition = UIData.m_viewPosition;
        m_view.Initialize();


        Debug.Log(UIData.Name + "作成終了");

    }

    /// <summary>
    /// モデル作成
    /// </summary>
    /// <returns></returns>
    public abstract UIModel MakeModel();

    /// <summary>
    /// モデルの取得
    /// </summary>
    /// <typeparam name="T">モデルクラス名</typeparam>
    /// <returns></returns>
    public T GetModel<T>()
    {
        T model = GetComponent<T>();
        if (model == null)
        {
            Debug.Log("指定されたモデルを持っていません");
        }
        return model;
    }

    /// <summary>
    /// ビュー取得
    /// </summary>
    /// <typeparam name="T">ビュークラス名</typeparam>
    /// <returns></returns>
    public T GetView<T>()
    {
        T view = m_viewObject.GetComponent<T>();
        if (view == null)
        {
            Debug.Log("指定されたビューを持っていません");
        }
        return view;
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
