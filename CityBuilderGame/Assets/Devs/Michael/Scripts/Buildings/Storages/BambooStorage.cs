public class BambooStorage : StoragesBase
{
    private void Start()
    {
        maxAmountStorage = 250;

        var rm = CityStatsManager.Instance;
        rm.SetCapacity(ResourceType.Bamboo, maxAmountStorage);
        currentStorage = rm.Get(ResourceType.Bamboo);

        rm.OnResourceChanged += HandleResourceChanged;
    }

    private void OnDestroy()
    {
        if (CityStatsManager.Instance != null)
            CityStatsManager.Instance.OnResourceChanged -= HandleResourceChanged;
    }

    private void HandleResourceChanged(ResourceType type, int amount)
    {
        if (type == ResourceType.Bamboo)
            currentStorage = amount;
    }

    public override void OnBuildingClicked()
    {
        base.OnBuildingClicked();
        bigTabUI.SetActive(true);
    }

    public override void OnBuildingPlaced()
    {
        base.OnBuildingPlaced();
    }

    public override void OnBuildingMoved()
    {
        base.OnBuildingMoved();
    }

    public override void OnBuildingUpgraded()
    {
        storageLevel++;

        if (storageLevel == 2 || storageLevel == 3)
            maxAmountStorage *= 2;

        if (storageLevel >= 3)
            upgradeButton.SetActive(false);

        CityStatsManager.Instance.SetCapacity(ResourceType.Bamboo, maxAmountStorage);
    }
}