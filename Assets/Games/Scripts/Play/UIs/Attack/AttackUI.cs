using UnityEngine;

/// <summary>
/// 基本アタックUI
/// </summary>
public class AttackUI : PlayUIElement
{
    AttackUIModel m_model;
    AttackUIView m_view;

    private void Awake()
    {
        base.Initialize(UIType.Attack);

        m_model = GetModel<AttackUIModel>();
        m_view = GetView<AttackUIView>();

    }


    public override UIModel MakeModel()
    {
        return new AttackUIModel();
    }
}
