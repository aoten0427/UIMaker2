using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable/UIModelData/Bombdata")]
public class BombData : UIModeldata
{
    [SerializeField] public GameObject bombObject;
    [SerializeField] public Vector2 bombOffset = Vector2.zero;
    [SerializeField] public float interval = 10.0f;
}
