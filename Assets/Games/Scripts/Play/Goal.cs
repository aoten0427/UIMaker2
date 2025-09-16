using UnityEngine;

public class Goal : Clear
{
    private void Awake()
    {
        Initalize();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Goal");
        }
    }

}
