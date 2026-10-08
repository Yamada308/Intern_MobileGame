using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DressUpController : MonoBehaviour
{
    [SerializeField] CharacterView character;
    [SerializeField] ClothListView ownedList;
    [SerializeField] ClothListView equippedList;

    IClothDataSource source;
    List<ItemData> owned;
    readonly EquipState state = new();

    void Start()
    {
        source = new CsvClothDataSource();
        
    }
}
