using UnityEngine;

public class PlayManager : MonoBehaviour
{
    //プレイヤー
    [SerializeField]
    Player m_player;
    [SerializeField]
    Canvas m_canvas;
    //UIセンター
    GameObject m_UICenter;

    private void Awake()
    {
        if (m_player == null) Debug.LogWarning("プレイヤーがいません");
        if (m_canvas == null) Debug.LogWarning("キャンバスがありません");

        //UIセンターを生成
        m_UICenter = m_canvas.gameObject;
        m_UICenter.transform.parent = transform;
        var uicenter = m_UICenter.AddComponent<UICenter>();
        //プレイヤー、キャンバスをセット
        uicenter.SetPlayer(m_player);
        uicenter.SetCanvas(m_canvas);
    }
}
