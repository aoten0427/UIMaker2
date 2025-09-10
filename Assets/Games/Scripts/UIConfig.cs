using UnityEngine;

public enum UIType
{
    None,
    // プレイヤーアクション
    Left,
    Right,
    Jump,
    Attack,
    Defense,
    Bow,
    Magic,
    Dodge,
    Dash,
    Grab,
    Throw,
    Parry,
    Charge,
    // プレイヤーステータス
    HP,
    MP,
    Stamina,
    StatusEffect,
    Temperature,
    ExperienceMeter,
    // ゲームルール
    TimeRemaining,
    Score,
    Combo,
    EnemyCount,
    // メタ
    Settings,
    StageName,
    Save
}

public enum ButtonType
{
    None,
    Up,
    Down,
    Left,
    Right,
    Z,
    X,
    C
}

public class UIConfig : MonoBehaviour
{

}
