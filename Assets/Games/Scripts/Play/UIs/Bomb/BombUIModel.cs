using R3;
using UnityEngine;

public class BombUIModel : UIModel
{
    //データ
    BombData m_data;
    //計測タイマー
    float m_timer;
    //インターバル中か
    bool m_isInterval;
    //押したのをViewに伝えるための変数
    ReactiveProperty<bool> m_isPush = new ReactiveProperty<bool>(false);
    public Observable<bool> Pushed => m_isPush;//外部用

    public float Interval { get { return m_data.interval; } }

    public override void Initialize()
    {
        m_data = GetModelData<BombData>();
    }

    public override void Update()
    {
        if (m_isInterval) return;
        m_timer += Time.deltaTime;
        if(m_timer > m_data.interval)
        {
            m_isInterval = false;
            m_timer = 0;
        }
    }

    public override void ButtonPressAction(Player player)
    {
        if (m_isInterval) return;
        m_isInterval=true;
        m_isPush.Value = true;
        CreateBomb(player);
    }

    private void CreateBomb(Player player)
    {
        GameObject bomb = player.CreateItem(m_data.bombObject);
        bomb.transform.localPosition = m_data.bombOffset;
    }
}
