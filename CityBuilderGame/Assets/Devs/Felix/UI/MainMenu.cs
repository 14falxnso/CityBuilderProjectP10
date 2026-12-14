using Unity.VisualScripting;
using UnityEngine;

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
}
