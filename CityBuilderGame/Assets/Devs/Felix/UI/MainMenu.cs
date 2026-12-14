using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject settingUiHolder;
    [SerializeField] private bool settingsOpen = false;

    private Animator animator;

    void Start()
    {
        if(settingUiHolder.activeSelf) settingUiHolder.SetActive(false);

        animator = GetComponent<Animator>();
    }

    public void ToggleSettings()
    {
        settingsOpen = !settingsOpen;
        settingUiHolder.SetActive(settingsOpen);
    }

    public void StartGame()
    {
        //dit moet nog goed gezet worden
        animator.SetBool("Play", true);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void SwitchToMainScene()
    {
        SceneManager.LoadScene(0);
    }
}
