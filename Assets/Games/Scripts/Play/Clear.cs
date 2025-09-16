using UnityEngine;

public class Clear : MonoBehaviour
{
    [SerializeField]
    private ClearCenter m_clearCenter;

    public void Initalize()
    {
        m_clearCenter = FindAnyObjectByType<ClearCenter>();
        if (m_clearCenter == null) Debug.Log("ClearCenter‚ª‚ ‚è‚Ü‚¹‚ñ");
    }
}
