using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject menu;
    [SerializeField] private bool state = false;

    // private void Start() {
    //     PauseGame();
    // }
    
    public void PauseGame()
    {
        if (!state)
        {
            Time.timeScale = 0f;
            menu.SetActive(true);
        }
        else
        {
            Time.timeScale = 1.0f;
            menu.SetActive(false);
        }
        state = !state;
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
