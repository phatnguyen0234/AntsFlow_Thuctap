using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelCatalog", menuName = "Game/Level Catalog")]
public class LevelCatalog : ScriptableObject
{
    public List<LevelData> levels = new List<LevelData>();
}
