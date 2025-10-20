using UnityEngine;
using UnityEngine.UI;

public class CursorController : MonoBehaviour
{
    void Start()
    {
        
    }

    void Update()
    {
        Vector2 mousePosition = Input.mousePosition;
        mousePosition = Camera.main.ScreenToViewportPoint(mousePosition);
        GetComponent<RectTransform>().localPosition = mousePosition;
    }
}
