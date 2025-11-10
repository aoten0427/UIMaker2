using R3;
using UnityEngine;

/// <summary>
/// 基本アタックモデル
/// </summary>
public class AttackUIModel : UIModel
{

    //データ
    private NormalAttackData m_data;
    float m_intervalTimer = 0;

    //ビューにインターバル時間を伝える
    public float Interval { get { return m_data.interval; } }

    ReactiveProperty<bool> m_isPush = new ReactiveProperty<bool>(false);
    public Observable<bool> Pushed => m_isPush;//外部用


    public override void Initialize()
    {
        m_data = GetModelData<NormalAttackData>();
    }

    public override void Update()
    {
        if(m_intervalTimer >= 0)
        {
            m_intervalTimer -= Time.deltaTime;
        }
        else
        {
           m_isPush.Value = false;
        }
    }

    /// <summary>
    /// 押されたら攻撃
    /// </summary>
    /// <param name="player"></param>
    public override void ButtonPressAction(Player player)
    {
        //インターバル中は攻撃しない
        if (m_intervalTimer > 0) return;
        //攻撃
        Attack(player);

        m_isPush.Value = true;
    }

    /// <summary>
    /// 攻撃アイテムを生成
    /// </summary>
    /// <param name="player"></param>
    void Attack(Player player)
    {
        //攻撃オブジェクトを生成
        GameObject normalAttackObject = player.CreateItem(m_data.attackObject);
        if (normalAttackObject == null) return;
        Bullet normalAttack = normalAttackObject.GetComponent<Bullet>();
        if (normalAttack == null) return;
        //プレイヤーをアタッカーにセット
        normalAttack.Attacker = player;
        //攻撃位置を計算
        normalAttack.Direction = player.m_direction;
        normalAttackObject.transform.localPosition = m_data.attackOffset;
        float angle = Mathf.Atan2(player.m_direction.y, player.m_direction.x) * Mathf.Rad2Deg;
        normalAttack.transform.rotation = Quaternion.Euler(0, 0, angle);

        //インターバル設定
        m_intervalTimer = m_data.interval;
    }
}
