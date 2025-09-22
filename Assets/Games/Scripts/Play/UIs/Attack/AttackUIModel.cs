using UnityEngine;

/// <summary>
/// 基本アタックモデル
/// </summary>
public class AttackUIModel : UIModel
{
    /// <summary>
    /// 攻撃用データ
    /// </summary>
    [CreateAssetMenu(menuName = "Scriptable/UIModelData/NormalAttack")]
    public class AttackModeldata : UIModeldata
    {
        [SerializeField] public GameObject attackObject;//攻撃オブジェクト
        [SerializeField] public Vector2 attackOffset = new Vector2(0.3f, 0);//攻撃位置
        [SerializeField] public float interval = 1.0f;//インターバル
    }

    //データ
    private AttackModeldata m_data;
    float m_intervalTimer = 0;


    public override void Initialize()
    {
        m_data = GetModelData<AttackModeldata>();
    }

    public override void Update()
    {
        if(m_intervalTimer > 0)m_intervalTimer -= Time.deltaTime;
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
    }

    /// <summary>
    /// 攻撃アイテムを生成
    /// </summary>
    /// <param name="player"></param>
    void Attack(Player player)
    {
        //攻撃オブジェクトを生成
        GameObject normalAttackObject = player.MakeItem(m_data.attackObject);
        if (normalAttackObject == null) return;
        NormalAttack normalAttack = normalAttackObject.GetComponent<NormalAttack>();
        if (normalAttack == null) return;
        //プレイヤーをアタッカーにセット
        normalAttack.Attacker = player;
        //攻撃位置を計算
        Vector2 attackoffset = player.m_direction * m_data.attackOffset;
        normalAttackObject.transform.localPosition = attackoffset;
        //インターバル設定
        m_intervalTimer = m_data.interval;
    }
}
