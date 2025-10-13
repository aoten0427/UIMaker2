using UnityEngine;

/// <summary>
/// hpバーインタフェース
/// </summary>
public interface IHPgage
{
    //使用者を取得
    public GameConfig.User GetUser();
    //自身のHP割合を取得
    public float GetHPPersent();
    //チェッカーに登録
    public void RegistrationChecker();
}
