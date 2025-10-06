using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// ÉäÉUÉãÉgä«óù
/// </summary>
public class ResultManager : MonoBehaviour
{
    [SerializeField] ClearData m_clearData;
    [SerializeField] GameObject m_clearObject;
    [SerializeField] GameObject m_failedObject;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(m_clearData == null)m_clearData = ClearData.Instance;
        
        if (m_clearData.IsClear)
        {
            m_clearObject.SetActive(true);
            m_failedObject.SetActive(false);
        }
        else
        {
            m_clearObject.SetActive(false);
            m_failedObject.SetActive(true);
        }
    }

    private void Update()
    {
        if(Input.GetKeyUp(KeyCode.Space))
        {
            SceneManager.LoadScene("Select");
        }
    }
}
