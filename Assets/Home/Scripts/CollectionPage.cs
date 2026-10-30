using System.Linq;
using UnityEngine;
public class CollectionPage : MonoBehaviour
{
    // ItemList.csvダミー行のID
    private const int NoDataId = 1;

    [Header("表示先")]
    [Tooltip("スロットを並べる親(GridLayoutGroupを付けると自動で整列)")]
    [SerializeField] private Transform contentRoot;

    [Tooltip("1アイテム分のスロットのプレハブ")]
    [SerializeField] private CollectionSlot slotPrefab;

    [Header("このページに表示するもの")]
    [Tooltip("表示するカテゴリ(複数指定可)")]
    [SerializeField] private ItemCategory[] showCategories;

    [Tooltip("所持リストの何番目から表示するか(カテゴリで分けるなら0のままでOK)")]
    [SerializeField] private int startIndex = 0;

    [Tooltip("このページに表示する最大個数")]
    [SerializeField] private int maxCount = 12;

    [Header("連携(任意)")]
    [Tooltip("ページ切り替えの通知元。設定すると、このページが表示されたときに更新する")]
    [SerializeField] private HomePage homePage;

    [Tooltip("このページが何ページ目か(HomePageの番号。2枚目なら1)")]
    [SerializeField] private int myPageIndex = 1;

    private bool started;   //start済みか否か
    private void Start()
    {
        started = true;
        Refresh();
    }

    private void OnEnable()
    {
        if (homePage != null) homePage.OnPageChanged += HandlePageChanged;

        if(started)
        {
            Refresh(); // 表示されたタイミングで最新化
        }
    }

    private void OnDisable()
    {
        // 購読したままオブジェクトが消えるとエラーになるので解除する
        if (homePage != null) homePage.OnPageChanged -= HandlePageChanged;
    }

    //ページが切り替わったとき、自分のページが表示されたなら更新する
    private void HandlePageChanged(int page)
    {
        //自分がページを開いたときにか一個前のページを自分が開いたとき
        if (page == myPageIndex || page == myPageIndex -1) Refresh();
    }

    //所持状況を読み直して、スロットを作り直す
    public void Refresh()
    {
        // 前回のスロットを全部消す
        foreach (Transform child in contentRoot)
        {
            Destroy(child.gameObject);
        }

        //  所持データを取得
        var save = ItemDataSaveManager.Instance;

        if(ItemDatabaseCSV.Instance == null)
        {
            Debug.LogWarning("[CollectionPage] ItemDatabaseCSVが見つかりません");
            return;
        }

        if (save == null)
        {
            Debug.LogWarning("[CollectionPage] ItemDataSaveManager が見つかりません。");
            return;
        }

        foreach (var inv in save.saveData.inventory)
        {
            var m = ItemDatabaseCSV.Instance.GetItem(inv.itemID);
            if (inv.count <= 0) Debug.Log($"除外(count0): {inv.itemID}");
            else if (m == null) Debug.Log($"除外(CSVに無い): {inv.itemID}");
            else if (m.id == NoDataId) Debug.Log($"除外(ダミー行): {inv.itemID}");
            else if (!showCategories.Contains(m.category)) Debug.Log($"除外(カテゴリ外): {m.name} / {m.category}");
        }

        //所持データとCSVのデータを突き合わせこのページに出すものだけに絞る
        var entries = save.saveData.inventory
            .Where(inv => inv.count > 0)                       // 個数0は持っていない

            .Select(inv => (inv, master: ItemDatabaseCSV.Instance.GetItem(inv.itemID)))
            .Where(x => x.master != null)                      // CSVに無いIDは除外
            .Where(x => x.master.id != NoDataId)               // ダミー行は除外
            .Where(x => showCategories.Contains(x.master.category)) // このページのカテゴリだけ
            .OrderBy(x => x.master.id)                         // ID順
            .Skip(startIndex)
            .Take(maxCount)
            .ToList();

        Debug.Log($"[CollectionPage] {name}: 所持{save.saveData.inventory.Count}件/表示{entries.Count}表示{entries.Count}件");

        if (homePage != null)
        {
            homePage.SetHasPageContent(myPageIndex, entries.Count > 0);
        }

        //スロットを生成して表示
        foreach (var x in entries)
        {
            CollectionSlot slot = Instantiate(slotPrefab, contentRoot);
            slot.Setup(x.master, x.inv.count);
        }
    }
}