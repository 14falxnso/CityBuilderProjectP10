using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject settingUiHolder;
    [SerializeField] private bool settingsOpen = false;

    void Start()
    {
        if(settingUiHolder.activeSelf) settingUiHolder.SetActive(false);
    }

    public void ToggleSettings()
    {
        settingsOpen = !settingsOpen;
        settingUiHolder.SetActive(settingsOpen);
    }

    public void StartGame()
    {
        //dit moet nog goed gezet worden
        SceneManager.LoadScene(0);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
