using UnityEngine;

public class StaminaUI : PlayUIElement
{
    StaminaUIModel m_model;
    StaminaUIView m_view;

    private void Awake()
    {
        base.Initialize(UIType.Stamina);
        m_model = GetModel<StaminaUIModel>();
        m_view = GetView<StaminaUIView>();
    }

    public override UIModel MakeModel()
    {
        return new StaminaUIModel();
    }
}
