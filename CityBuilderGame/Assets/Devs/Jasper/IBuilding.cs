using UnityEngine;

public interface IBuilding
{
    void OnBuildingClicked();
    void OnBuildingPlaced();
    void OnBuildingMoved();
    void OnBuildingUpgraded();
    void CloseBuildingUI();
    bool OwnsUIObject(GameObject go);
}