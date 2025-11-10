using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// ÉäÉUÉãÉgä«óù
/// </summary>
public class ResultManager : MonoBehaviour
{
    [SerializeField] ClearData m_clearData;
    [SerializeField] GameObject m_clearObject;
    [SerializeField] Image m_clearScore;
    [SerializeField] Sprite[] m_clearSprite = new Sprite[3];
    [SerializeField] GameObject m_failedObject;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(m_clearData == null)m_clearData = ClearData.Instance;
        
        if (m_clearData.IsClear)
        {
            m_clearObject.SetActive(true);
            m_clearScore.gameObject.SetActive(true);
            m_failedObject.SetActive(false);

            SelectScore();
        }
        else
        {
            m_clearObject.SetActive(false);
            m_clearScore.gameObject.SetActive(false);
            m_failedObject.SetActive(true);
        }
    }

    private void SelectScore()
    {
        int socreindex = 0;
        int useCost = m_clearData.UseCost;
        for(int i = 0;i < m_clearData.EvaluationCost.Length;i++)
        {
            if(useCost <= m_clearData.EvaluationCost[i]) socreindex = i;
        }

        m_clearScore.sprite = m_clearSprite[socreindex];
    }



    public void StageSelect()
    {
        SceneManager.LoadScene("Select");
    }
}
