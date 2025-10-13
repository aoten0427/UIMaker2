using UnityEngine;
using R3;

/// <summary>
/// HPゲージUI
/// </summary>
public class HPGageUI : PlayUIElement,IPlayerCondition
{
    HPGageUIModel m_model;
    HPGageUIView m_view;

    private void Awake()
    {
        base.Initialize(UIType.HP);
        m_model = GetModel<HPGageUIModel>();
        m_view = GetView<HPGageUIView>();

        m_model.HPPercent.DistinctUntilChanged().
            Subscribe(persent => m_view.Damage(persent)).
            AddTo(this);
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
        return new HPGageUIModel();
    }

    public bool IsDie()
    {
        return m_model.IsDead();
    }

    public bool IsInvincible()
    {
        return false;
    }
}
