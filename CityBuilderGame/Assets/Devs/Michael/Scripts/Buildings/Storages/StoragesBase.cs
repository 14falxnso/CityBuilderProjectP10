using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public abstract class StoragesBase : MonoBehaviour
{
    public int maxAmountStorage;

    public int currentStorage;

    public int storageLevel;

    [Header("UI Info")]
    public GameObject statisticsUI;
    public GameObject bigTabUI;
    public GameObject upgradeButton;

    public Image storageUI; // bg hoeft niet gekoppeld te worden

    [Header("Notificatie")]
    [SerializeField] private GameObject notificationUI;
    [SerializeField] private TextMeshProUGUI notificationTextUI;

    virtual public void CheckForAmount()
    {
        if (currentStorage >= maxAmountStorage)
        {
            ShowNotification();
            Debug.Log("kan niet toevoegen");
            currentStorage = maxAmountStorage;
        }
    }

    private void Start()
    {

    }

    virtual public void OnBuildingClicked()
    {
        //Open the building/upgrade menu
        //Highlight the building in some way

    }

    virtual public void OnBuildingPlaced()
    {
        //Audio effect ofzo?
        //Koele animatie ofzo idk?
    }

    virtual public void OnBuildingMoved()
    {
        //Audio effect ofzo?
        //Koele animatie ofzo idk?
    }

    virtual public void OnBuildingUpgraded()
    {
        //Upgrade the building, make it more efficient, etc
        //Sounds, animations, etc
    }

    public void OpenBuildingDetailTab()
    {
        if (statisticsUI.activeSelf)
        {
            bigTabUI.SetActive(!statisticsUI.activeSelf);
        }
        else
        {
            bigTabUI.SetActive(false);
            statisticsUI.SetActive(true);
        }
    }

    public void UpdateStorageUI()
    {
        storageUI.fillAmount = currentStorage / maxAmountStorage;
    }

    IEnumerator ShowNotification()
    {
        notificationUI.SetActive(true);
        notificationTextUI.text = "Can't collect materials";
        yield return new WaitForSeconds(2);
        notificationUI.SetActive(false);
    }

}
