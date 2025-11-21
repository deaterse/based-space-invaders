using UnityEngine;

public class StartGame : MonoBehaviour
{   
    private void Start()
    {
        // timeScale = 0, our game is paused.
        Time.timeScale = 0f;
    }

    public void StartButton()
    {
        // timeScale = 1, our game is working on normal speed.
        Time.timeScale = 1f; 

        // we are destroying our Play button, bcs game is started.
        Destroy(gameObject);
    }
}
