using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class PlacedBuildingList : MonoBehaviour
{
    [Header("Single Buildings")]
    public TownHall townHall;
    public WatchTower watchtowerBuilding;
    public ResearchHut researchHut;

    [Header("Housing")]
    public List<ResidentHouse> residentHouses; // residentHouse - script

    [Header("Cleaning Hut")]
    public List<CleaningBuilding> cleaningHuts;

    [Header("Fishing Hut")]
    public List<FishingHut> fishingHuts;

    [Header("Food Storages")]
    public List<FoodStorage> foodStorages;

    [Header("Bamboo Storages")]
    public List<BambooStorage> bambooStorage;

    [Header("Wood Storages")]
    public List<WoodStorage> woodStorages;

    [Header("Metal Storages")]
    public List<MetalStorage> metalStorages;

    [Header("Trawling Nets")]
    public List<TrawlingNet> trawlingNets;

    [Header("Èntertainment")]
    public List<EntertainmentBuilding> entertainmentBuildings;

    [Header("Farms")]
    public List<FarmBuilding> farmBuildings;
}
