using UnityEngine;

// Resources/Data/rank.json を読む。無ければ初期値
public static class RankSettingsLoader
{
    public static RankSettings Load()
    {
        TextAsset text = Resources.Load<TextAsset>("Data/rank");
        if (text == null)
        {
            Debug.LogWarning("Resources/Data/rank.json が見つかりません。初期値を使います");
            return new RankSettings();
        }
        return JsonUtility.FromJson<RankSettings>(text.text);
    }
}
