using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable/UIModelData/ShieldData")]
public class ShieldData : UIModeldata
{
    [SerializeField] public GameObject shieldObject;
    [SerializeField] public Vector2 shieldOffset = Vector2.zero;
    [SerializeField] public float deploymentTime = 2.0f;
    [SerializeField] public float interval = 1.0f;
}
