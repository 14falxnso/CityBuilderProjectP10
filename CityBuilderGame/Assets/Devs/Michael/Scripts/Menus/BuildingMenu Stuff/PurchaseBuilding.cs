using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PurchaseBuilding : MonoBehaviour
{
    [Header("UI Info")]
    [SerializeField] private TextMeshProUGUI buildingNameText;
    [SerializeField] private string buildingName;
    [SerializeField] private Sprite buildingTexture;
    [SerializeField] private Image imageObject;

    //[SerializeField] private GameObject lockImage;

    [Header("Building Info")]
    [SerializeField] private TextMeshProUGUI dataText;
    [SerializeField] private BuildingData buildingObject;

    [Header("Purchase Info")]
    private bool purchasedBuilding = false;
    public float notificationTimer;

    [Header("Costs")]
    [SerializeField] private int buildingLevel;

    [SerializeField] private int currency1;
    [SerializeField] private int currency2;
    [SerializeField] private int currency3;

    [Header("Notificatie")]
    [SerializeField] private GameObject boughtBuildingMessage;
    [SerializeField] private TextMeshProUGUI bbMessageText;

    // player inventory linken

    [Header("Links")]
    [SerializeField] private Player playerScript;

    private void Start()
    {
        //lockImage.SetActive(true);
        imageObject.sprite = buildingTexture;
        playerScript = FindAnyObjectByType<Player>();
    }

    private void Update()
    {
        UpdateText();
    }

    public void BuyBuilding() // moet op de button komen
    {

        AddBuildingToPlayerInventory();
        purchasedBuilding = true;
        playerScript.IsInBuildingMode = true;
        Debug.Log("kopen maatje");

        ShowNotification();
        UpdateText();
    }

    public void RemoveLockImage() // de lock image verwijdeen
    {
        int testPlayerLevel = 100; // MOET OOK VERVANGEN WORDEN

        if (testPlayerLevel >= buildingLevel)
        {
            //lockImage.SetActive(false);
        }
    }

    private void AddBuildingToPlayerInventory() // vervang de tijdelijke list door de player inventory
    {
        playerScript.buildingToBuild = buildingObject;
    }

    private void UpdateText() // update de text 
    {
        buildingNameText.text = buildingName;
        dataText.text = currency1.ToString() + "|" + currency2.ToString() + "|" + currency3.ToString();
    }

    private void ShowNotification()
    {
        notificationTimer = 0f;
        boughtBuildingMessage.SetActive(true);

        if (purchasedBuilding == false)
        {
            bbMessageText.text = "Not enough level/resources.";
        }
        else
        {
            bbMessageText.text = "Purchased done!";
        }

        CancelInvoke(nameof(HideNotification));
        Invoke(nameof(HideNotification), 3f);
    }

    private void HideNotification()
    {
        boughtBuildingMessage.SetActive(false);
        notificationTimer = 0f;
    }

}
