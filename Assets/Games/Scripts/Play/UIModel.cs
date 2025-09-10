using UnityEngine;

/// <summary>
/// UIの中身の挙動の基底
/// </summary>
public abstract class UIModel : MonoBehaviour
{
    //ボタンが押されている間
    virtual public void ButtonHoldAction(Player player) { }
    //ボタンが押された瞬間
    virtual public void ButtonPressAction(Player player) { }
    //ボタンが離された瞬間
    virtual public void ButtonReleaseAction(Player player) { }
}
