using UnityEngine;

/// <summary>
/// 移動パラメーター
/// </summary>
[CreateAssetMenu(menuName = "Scriptable/UIModelData/MoveData")]
public class MoveData : UIModeldata
{
    //移動パラメーター
    public float m_speed = 4.0f;//移動速度
    public float m_maxSpeed = 8.0f;//最大速度
    public float m_acceleration = 60.0f;//初期化速度
    public float m_airSpeed = 0.5f;//空中移動割合
    [Range(0f, 1f)]public float m_deceleration = 1.0f;//減速速度
}
