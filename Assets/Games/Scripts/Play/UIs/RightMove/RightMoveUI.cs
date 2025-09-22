using R3;
using UnityEngine;

/// <summary>
/// 右移動UI
/// </summary>
public class RightMoveUI : PlayUIElement
{
    RightMoveUIModel m_model;
    RightMoveUIView m_view;

    private void Awake()
    {
        base.Initialize(UIType.Right);
        m_model = GetModel<RightMoveUIModel>();
        m_view = GetView<RightMoveUIView>();

        //押された通知をセットさせる
        m_model.Pushed.DistinctUntilChanged().
            Subscribe(push => m_view.Push(push)).
            AddTo(this);
    }

    public override UIModel MakeModel()
    {
        return new RightMoveUIModel();
    }
}
