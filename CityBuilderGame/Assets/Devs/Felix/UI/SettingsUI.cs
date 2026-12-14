using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsUI : MonoBehaviour
{
    [SerializeField] private Button saveButton;
    [SerializeField] private bool settingsChanged = false;

    [SerializeField] private List<Slider> allSliders;

    [SerializeField] private List<Setting> settings = new List<Setting>();

    public SettingSave save;

    private void OnEnable() {
        CheckForSave();

        SetCurrentValues(settings);
    }

    private void OnDisable() {
        settingsChanged = false;
    }

    void CheckForSave()
    {
        if(save.Settings.Count == 0)
        {
            save.Settings = settings;    
        }

        settings = save.Settings;

        if (!settingsChanged)
        {
            saveButton.interactable = false;
        }
        else
        {
            saveButton.interactable = true;
        }
    }

    public void ChangeSliderValue(Slider slider){
        Debug.Log(slider.name + " -> " + slider.value);
        settingsChanged = true;

        CheckForSave();
    }

    private void SetCurrentValues(List<Setting> settings)
    {
        foreach(Setting s in settings)
        {
            Slider sl = allSliders.Find(x => x.name == s.Name);
            sl.value = s.value;
        }
    }

    public void SaveSettings()
    {
        foreach(Slider s in allSliders)
        {
            Setting se = settings.Find(x => x.Name == s.name);
            se.value = s.value;
        }

        save.Settings = settings;

        Debug.Log("settings saved!!!!!");

        StartCoroutine(ShowIsSaved());
        saveButton.interactable = false;
    }

    private IEnumerator ShowIsSaved()
    {
        TextMeshProUGUI t = saveButton.GetComponentInChildren<TextMeshProUGUI>();

        string s  = t.text;

        t.text = "SAVED!";

        yield return new WaitForSeconds(0.2f);
        
        t.text = s;
    }
}

[System.Serializable]
public class Setting
{
    public string Name;
    public float value;
}