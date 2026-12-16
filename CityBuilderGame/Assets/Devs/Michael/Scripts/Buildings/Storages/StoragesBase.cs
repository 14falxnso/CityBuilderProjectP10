using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public abstract class StoragesBase : MonoBehaviour
{
    protected const int MaxLevel = 3;

    public int maxAmountStorage = 250;
    public int currentStorage;
    public int storageLevel = 1;

    [Header("UI Info")]
    public GameObject DetailsUI;
    public Image StoredFill;
    public GameObject upgradeButton;
    public TextMeshProUGUI StoredText;
    public TextMeshProUGUI LevelText;
    public TextMeshProUGUI UpgradeText;
    public TextMeshProUGUI UpgradeRequirmentsText;

    [Header("Notificatie")]
    [SerializeField] private GameObject notificationUI;
    [SerializeField] private TextMeshProUGUI notificationTextUI;

    private int appliedCapacity;

    protected abstract ResourceType StoredResource { get; }

    protected virtual void Start()
    {
        if (maxAmountStorage <= 0) maxAmountStorage = 250;
        if (storageLevel <= 0) storageLevel = 1;
        StoredFill.fillAmount = (float)currentStorage / maxAmountStorage;
        StoredText.text = currentStorage.ToString() + "/" + maxAmountStorage.ToString();
        DetailsUI.SetActive(false);


        var stats = CityStatsManager.Instance;
        if (stats == null)
        {
            Debug.LogError("CityStatsManager not found in the scene!", this);
            return;
        }

        ApplyCapacity();
        currentStorage = stats.Get(StoredResource);
        stats.OnResourceChanged += HandleResourceChanged;

        if (upgradeButton != null && storageLevel >= MaxLevel)
            upgradeButton.SetActive(false);
    }

    protected virtual void OnDestroy()
    {
        var stats = CityStatsManager.Instance;
        if (stats == null) return;

        stats.OnResourceChanged -= HandleResourceChanged;

        if (appliedCapacity > 0)
        {
            stats.AddCapacity(StoredResource, -appliedCapacity);
            appliedCapacity = 0;
        }
    }

    private void HandleResourceChanged(ResourceType type, int amount)
    {
        if (type == StoredResource)
            currentStorage = amount;
        StoredFill.fillAmount = (float)currentStorage / maxAmountStorage;
        StoredText.text = currentStorage.ToString() + "/" + maxAmountStorage.ToString();
    }

    private void ApplyCapacity()
    {
        var stats = CityStatsManager.Instance;
        if (stats == null) return;

        int delta = maxAmountStorage - appliedCapacity;
        if (delta == 0) return;

        stats.AddCapacity(StoredResource, delta);
        appliedCapacity = maxAmountStorage;
    }

    virtual public void CheckForAmount()
    {
        if (currentStorage >= maxAmountStorage)
        {
            StartCoroutine(ShowNotification());
            Debug.Log("kan niet toevoegen");
            currentStorage = maxAmountStorage;
        }
    }

    virtual public void OnBuildingClicked()
    {
        OpenUI();
    }

    virtual public void OnBuildingPlaced()
    {
    }

    virtual public void OnBuildingMoved()
    {
    }

    virtual public void OnBuildingUpgraded()
    {
        if (storageLevel >= MaxLevel) return;

        storageLevel++;
        LevelText.text = "Lv. " + storageLevel.ToString();
        maxAmountStorage *= 2;
        ApplyCapacity();

        if (storageLevel >= MaxLevel && upgradeButton != null)
            upgradeButton.SetActive(false);
    }

    public void OpenUI()
    {
        if (DetailsUI != null) DetailsUI.SetActive(true);
    }

    public void CloseBuildingUI()
    {
        if (DetailsUI != null) DetailsUI.SetActive(false);
    }

    public bool OwnsUIObject(GameObject go)
    {
        return DetailsUI != null && go.transform.IsChildOf(DetailsUI.transform);
    }

    protected IEnumerator ShowNotification()
    {
        if (notificationUI == null || notificationTextUI == null) yield break;

        notificationUI.SetActive(true);
        notificationTextUI.text = "Can't collect materials";
        yield return new WaitForSeconds(2);
        notificationUI.SetActive(false);
    }
}