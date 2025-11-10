using R3;
using UnityEngine;

public class HeartHPUI : PlayUIElement,IPlayerCondition
{
    HeartHPUIModel m_model;
    HeartHPUIView m_view;


    private void Awake()
    {
        base.Initialize(UIType.HeartHP);

        m_model = GetModel<HeartHPUIModel>();
        m_view = GetView<HeartHPUIView>();
        m_model.HeartNum.Subscribe(num => m_view.ChangeHP(num)).AddTo(this);
    }

    /// <summary>
    /// プレイヤーと連携
    /// </summary>
    /// <param name="player"></param>
    public override void InitializePlayerData(Player player)
    {
        player.RegisterCondition(this);
        player.OnPlayerDamage += m_model.Damage;
    }

    public override UIModel MakeModel()
    {
        return new HeartHPUIModel();
    }

    public bool IsDie()
    {
        return m_model.IsDie();
    }

    public bool IsInvincible()
    {
        return false;
    }
}
