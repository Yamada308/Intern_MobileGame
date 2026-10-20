using UnityEngine;

public class MainCharacter : MonoBehaviour
{
    [SerializeField] CharacterView character;

    //起動時に保存した衣装を読み込むか※着せ替えシーンはオフ
    [SerializeField] bool loadSaveOutfit = true;

    void Start()
    {
        if(loadSaveOutfit)
        {
            Reload();
        }
    }

    //保存データを読み直して反映
    public void Reload()
    {
        var db = ItemDatabaseCSV.Instance;
        if(db == null)
        {
            Debug.LogError("ItemDatabaseCSVがありません");
            return;
        }

        //今着ているコーデを読み込み、idからItemDataをひきいて着せる
        var outfit = OutFitSaveStore.Current(OutFitSaveStore.Load());

        var state = new EquipState();

        foreach (int id in OutFitSaveStore.LoadEquippedIds())
        {
            var item = db.GetItem(id);

            if (item != null)
            {
                state.Equip(item);
            }
        }

        character.Refresh(state);

    }
}
