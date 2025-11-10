using R3;
using UnityEngine;

public class ShieldUI : PlayUIElement,IPlayerCondition
{
    ShieldUIModel m_model;
    IntervalButtonUIView m_view;

    private void Awake()
    {
        base.Initialize(UIType.Shield);
        m_model = GetModel<ShieldUIModel>();
        m_view = GetView<IntervalButtonUIView>();

        //押された通知をセットさせる
        m_model.Pushed.
            Subscribe(push => m_view.Push(push)).
            AddTo(this);

        //インターバル時間をセット
        m_view.IntervalTime = m_model.Interval;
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
