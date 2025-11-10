using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            GridFadeController.Instance.FadeOutAndLoadScene("Select");
        }
    }

    public void ChangeScene()
    {
        SceneManager.LoadScene("Select");
    }
}
