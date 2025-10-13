using UnityEngine;

public class ShieldUI : PlayUIElement,IPlayerCondition
{
    ShieldUIModel m_model;
    ShieldUIViews m_view;

    private void Awake()
    {
        base.Initialize(UIType.Shield);
        m_model = GetModel<ShieldUIModel>();
        m_view = GetView<ShieldUIViews>();

    }

    public override void InitializePlayerData(Player player)
    {
        player.RegisterCondition(this);
    }

    public override UIModel MakeModel()
    {
        return new ShieldUIModel();
    }

    public bool IsDie()
    {
        return true;
    }

    public bool IsInvincible()
    {
        return m_model.IsDeployment;
    }
}
