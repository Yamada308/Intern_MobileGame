using UnityEngine;

public class SavedStreamScreen : MonoBehaviour
{
    [SerializeField] SteamScreenView view;
    [SerializeField] bool loadSaved = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(loadSaved)
        {
            Reload();
        }
    }

    public void Reload()
    {
        var db = ItemDatabaseCSV.Instance;

        if(db != null )
        {
            Debug.LogError("ItemDatabaseCSV‚ª‚²‚´‚¢‚Ü‚¹‚ñ");
            return;
        }
    

        var outfit = OutFitSaveStore.Current(OutFitSaveStore.Load());

        var state = new EquipState();

        foreach(var entry in outfit.items)
        {
            var item = db.GetItem(entry.itemID);
            
            if(item != null)
            {
                state.Equip(item);
            }
        }
        view.Refresh(state);
    }
}
