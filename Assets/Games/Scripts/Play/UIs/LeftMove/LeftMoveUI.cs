using R3;
using UnityEngine;

public class LeftMoveUI : PlayUIElement
{
    LeftMoveUIModel m_model;
    LeftMoveUIView m_view;

    private void Awake()
    {
        base.Initialize(UIType.Left);
        m_model = GetModel<LeftMoveUIModel>();
        m_view = GetView<LeftMoveUIView>();

        //押された通知をセットさせる
        m_model.Pushed.DistinctUntilChanged().
            Subscribe(push => m_view.Push(push)).
            AddTo(this);
    }

    public override UIModel MakeModel()
    {
        return gameObject.AddComponent<LeftMoveUIModel>();
    }
}
