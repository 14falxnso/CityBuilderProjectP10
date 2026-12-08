using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class PlacedBuildingList : MonoBehaviour
{
    [Header("Single Buildings")]
    public GameObject townHall;
    public GameObject watchtowerBuilding;
    public GameObject researchHut;

    [Header("Housing")]
    public List<GameObject> residentHouses; // residentHouse - script

    [Header("Cleaning Hut")]
    public List<CleaningBuilding> cleaningHuts;

    [Header("Fishing Hut")]
    public List<GameObject> fishingHuts;

    [Header("Wood Storages")]
    public List<GameObject> woodStorages;

    [Header("Metal Storages")]
    public List<GameObject> metalStorages;

    [Header("Trawling Nets")]
    public List<GameObject> trawlingNets;

    [Header("Èntertainment")]
    public List<GameObject> entertainmentBuildings;

    [Header("Farms")]
    public List<GameObject> farmBuildings;
}
