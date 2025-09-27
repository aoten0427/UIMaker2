using R3;
using UnityEngine;

/// <summary>
/// ジャンプUI
/// </summary>
public class JumpUI : PlayUIElement
{
    JumpUIModel m_model;
    ButtonUIView m_view;

    private void Awake()
    {
        base.Initialize(UIType.Jump);
        m_model = GetModel<JumpUIModel>();
        m_view = GetView<ButtonUIView>();

        //押された通知をセットさせる
        m_model.Pushed.DistinctUntilChanged().
            Subscribe(push => m_view.Push(push)).
            AddTo(this);
    }

    public override UIModel MakeModel()
    {
        return new JumpUIModel();
    }
}
