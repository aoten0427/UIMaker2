using UnityEngine;
using R3;

/// <summary>
/// カウントダウンUI
/// </summary>
public class CountDownUI : PlayUIElement
{
    CountDownUIModel m_model;
    CountDownView m_view;

    private void Awake()
    {
        base.Initialize(UIType.CountDown);

        m_model = GetModel<CountDownUIModel>();
        m_view = GetView<CountDownView>();

        m_model.CountValue.DistinctUntilChanged().
            Subscribe(count => m_view.CountUpdate(count)).
            AddTo(this);
    }

    public override UIModel MakeModel()
    {
        return new CountDownUIModel();
    }
}
