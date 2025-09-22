using UnityEngine;
using R3;

/// <summary>
/// HPゲージUI
/// </summary>
public class HPGageUI : PlayUIElement
{
    HPGageUIModel m_model;
    HPGageUIView m_view;

    private void Awake()
    {
        base.Initialize(UIType.HP);
        m_model = GetModel<HPGageUIModel>();
        m_view = GetView<HPGageUIView>();

        m_model.HPPercent.DistinctUntilChanged().
            Subscribe(persent => m_view.HPUpdate(persent)).
            AddTo(this);
    }

    /// <summary>
    /// プレイヤーと連携
    /// </summary>
    /// <param name="player"></param>
    public override void InitializePlayerData(Player player)
    {
        player.IsPlayerDead.Add(m_model.IsDead);
        player.PlayerDamage += m_model.Damage;
    }

    public override UIModel MakeModel()
    {
        return new HPGageUIModel();
    }
}
