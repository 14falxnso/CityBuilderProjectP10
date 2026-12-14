using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SettingSave", menuName = "Scriptable Objects/SettingSave")]
public class SettingSave : ScriptableObject
{
    public List<Setting> Settings = new List<Setting>();
}
