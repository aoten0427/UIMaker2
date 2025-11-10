using UnityEngine;
using R3;

/// <summary>
/// 基本アタックUI
/// </summary>
public class AttackUI : PlayUIElement
{
    AttackUIModel m_model;
    IntervalButtonUIView m_view;

    private void Awake()
    {
        base.Initialize(UIType.Attack);

        m_model = GetModel<AttackUIModel>();
        m_view = GetView<IntervalButtonUIView>();

        //押された通知をセットさせる
        m_model.Pushed.
            Subscribe(push => m_view.Push(push)).
            AddTo(this);

        //インターバル時間をセット
        m_view.IntervalTime = m_model.Interval;
    }


    public override UIModel MakeModel()
    {
        return new AttackUIModel();
    }
}
