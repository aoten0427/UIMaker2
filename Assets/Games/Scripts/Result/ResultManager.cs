using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// ÉäÉUÉãÉgä«óù
/// </summary>
public class ResultManager : MonoBehaviour
{
    [SerializeField] GameObject m_clearObject;
    [SerializeField] GameObject m_failedObject;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        int isclear = ClearData.LoadData();
        if(isclear == 0 )
        {
            m_clearObject.SetActive(false);
            m_failedObject.SetActive(true);
        }
        else
        {
            m_clearObject.SetActive(true);
            m_failedObject.SetActive(false);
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
