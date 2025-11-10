using R3;
using UnityEngine;

public class BombUI : PlayUIElement
{
    BombUIModel m_model;
    IntervalButtonUIView m_view;

    private void Awake()
    {
        base.Initialize(UIType.Bomb);

        m_model = GetModel<BombUIModel>();
        m_view = GetView<IntervalButtonUIView>();

        //押された通知をセットさせる
        m_model.Pushed.
            Subscribe(push => m_view.Push(push)).
            AddTo(this);

        m_view.IntervalTime = m_model.Interval;
    }

    public override UIModel MakeModel()
    {
        return new BombUIModel();
    }
}
