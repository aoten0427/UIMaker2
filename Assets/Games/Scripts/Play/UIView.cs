using UnityEngine;

/// <summary>
/// UI‚ÌŒ©‚½–Ú‚Ì‹““®‚ÌŠî’ê
/// </summary>
public abstract class UIView : MonoBehaviour
{
    //İ’u‚³‚ê‚éêŠ
    private Vector2 m_mainPosition = new Vector2(0,0);
    public Vector2 MainPosition { get {  return m_mainPosition; } set { m_mainPosition = value; } }

    /// <summary>
    /// ‰Šú‰»
    /// </summary>
    public abstract void Initialize();
}
