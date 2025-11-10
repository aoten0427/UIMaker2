using R3;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class ShieldUIModel : UIModel
{
    private bool m_isInterval;
    private bool m_isDeployment;//シールドを展開中か
    private float m_timer;//計測用タイマー
    ShieldData m_data;//データ
    Shield m_shield;//シールド本体

    //ビューにインターバル時間を伝える
    public float Interval { get { return m_data.interval; } }

    //押したのをViewに伝えるための変数
    ReactiveProperty<bool> m_isPush = new ReactiveProperty<bool>(false);
    public Observable<bool> Pushed => m_isPush;//外部用

    public bool IsDeployment => m_isDeployment;

    /// <summary>
    /// 初期化　データ取得
    /// </summary>
    public override void Initialize()
    {
        m_data = GetModelData<ShieldData>();
    }

    /// <summary>
    /// ボタンを押されたらシールドを展開
    /// </summary>
    /// <param name="player"></param>
    public override void ButtonPressAction(Player player)
    {
        if (m_isDeployment||m_isInterval) return;
        m_isInterval = true;
        m_isDeployment = true;
        m_timer = 0;
        CreateShield(player);
        m_isPush.Value = true;
    }

    /// <summary>
    /// シールドを生成
    /// </summary>
    /// <param name="player"></param>
    private void CreateShield(Player player)
    {
        //シールドがない場合生成
        if (m_shield == null)
        {
            GameObject shiledobj = player.CreateItem(m_data.shieldObject);
            shiledobj.transform.localPosition = m_data.shieldOffset;
            m_shield = shiledobj.GetComponent<Shield>();
            m_shield.OnHitDamageBox += OnHitDamageBox;
        }
       
        //シールド展開
        m_shield.Deployment(m_data.deploymentTime);
    }

    /// <summary>
    /// 更新
    /// </summary>
    public override void Update()
    {
        if(!m_isDeployment&&!m_isInterval) return;
        m_timer += Time.deltaTime;
        if(m_timer > m_data.deploymentTime)
        {
            m_isDeployment=false;
        }

        if(m_timer > m_data.interval)
        {
            m_isInterval =false;
            m_timer = 0;
        }
    }

    private void OnHitDamageBox(DamageBox damagebox)
    {
        Reflection(damagebox);
    }

    private void Reflection(DamageBox damagebox)
    {
        IProjectileAttack attack = damagebox.gameObject.GetComponent<IProjectileAttack>();
        if (attack == null) return;
        attack.Direction = -attack.Direction;
    }
}
