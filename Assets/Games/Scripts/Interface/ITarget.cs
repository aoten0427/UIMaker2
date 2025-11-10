using R3;
using UnityEngine;

public interface ITarget
{
    //名前取得
   　string Name { get; }
    //チェッカーに登録
    public void RegistrationTargetChecker();
    //破壊時
    Observable<Unit> OnDestroyed { get; }
}
