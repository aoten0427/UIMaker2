using UnityEngine;

/// <summary>
/// 攻撃用データ
/// </summary>
[CreateAssetMenu(menuName = "Scriptable/UIModelData/NormalAttack")]
public class NormalAttackData : UIModeldata
{
    [SerializeField] public GameObject attackObject;//攻撃オブジェクト
    [SerializeField] public Vector2 attackOffset = new Vector2(0.3f, 0);//攻撃位置
    [SerializeField] public float interval = 1.0f;//インターバル
}
