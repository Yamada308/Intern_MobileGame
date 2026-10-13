using UnityEngine;

/// <summary>
/// stages.json からステージの一覧を読み込む担当。
/// 読み込むだけで、どのステージを使うか(CurrentStage)や、設定をゲームに反映すること(StageApplier)は知らない。
/// </summary>
public class StageCatalog : MonoBehaviour
{
    [SerializeField] TextAsset stageJson;   // stages.json をドラッグ

    StageList list;

    public int Count
    {
        get
        {
            EnsureLoaded();
            return list.stages.Length;
        }
    }

    /// 番号(0から)のステージ。範囲外なら、いちばん近いステージ。1つもなければ null
    public StageEntry Get(int index)
    {
        EnsureLoaded();
        if (list.stages.Length == 0) return null;

        int i = Mathf.Clamp(index, 0, list.stages.Length - 1);
        return list.stages[i];
    }

    void EnsureLoaded()
    {
        if (list != null) return;

        list = new StageList();
        if (stageJson == null)
        {
            Debug.LogWarning("StageCatalog: stages.json が登録されていません", this);
            return;
        }

        StageList loaded = JsonUtility.FromJson<StageList>(stageJson.text);
        if (loaded != null && loaded.stages != null) list = loaded;
    }
}
