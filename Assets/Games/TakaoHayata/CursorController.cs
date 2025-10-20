using UnityEngine;
using UnityEngine.UI;

public class CursorController : MonoBehaviour
{
    private Canvas canvas;

    void Start()
    {
        canvas = GameObject.Find("Canvas").GetComponent<Canvas>();
    }

    void Update()
    {
        Vector2 mousePosition;  // マウスカーソルの座標
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas.GetComponent<RectTransform>(), Input.mousePosition, canvas.worldCamera, out mousePosition);

        GetComponent<RectTransform>().localPosition = mousePosition;

        if(Input.GetMouseButtonDown(0))
        {
            GetComponent<Image>().color = Color.gray;
        }
        if(Input.GetMouseButtonUp(0))
        {
            GetComponent<Image>().color = Color.white;
        }
    }
}
