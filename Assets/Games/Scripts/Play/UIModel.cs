using UnityEngine;

/// <summary>
/// UIの中身の挙動の基底
/// </summary>
public abstract class UIModel
{
    UIModeldata m_modeldata;
    public UIModeldata ModelData {  get { return m_modeldata; } set { m_modeldata = value; } }

    //初期化処理
    virtual public void Initialize() { }
    //更新処理
    virtual public void Update() { }

    //ボタンが押されている間
    virtual public void ButtonHoldAction(Player player) { }
    //ボタンが押された瞬間
    virtual public void ButtonPressAction(Player player) { }
    //ボタンが離された瞬間
    virtual public void ButtonReleaseAction(Player player) { }

    /// <summary>
    /// モデルデータを返す
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public T GetModelData<T>() where T : UIModeldata
    {
        if (m_modeldata == null)
        {
            //モデルデータを持っていない
            if(LogConfig.UseUIDebugLog(LogLevel.Warn))Debug.LogWarning("Modeldataを持っていません");
        }
        //モデルデータが一致すれば返す
        if (m_modeldata is T typeModel) return typeModel;
        if (LogConfig.UseUIDebugLog(LogLevel.Warn)) Debug.LogWarning("ModelDataが対応していません");
        return null;
    }
}


/// <summary>
/// モデルデータ基底クラス
/// </summary>
public abstract class UIModeldata : ScriptableObject
{
    
}


