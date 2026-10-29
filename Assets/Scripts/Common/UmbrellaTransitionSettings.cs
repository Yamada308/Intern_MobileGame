using UnityEngine;

/// <summary>
/// 傘の遷移で使う画像を指定する設定(ScriptableObject)。
/// Assets/Resources/ の中(サブフォルダでもよい)に置くこと。名前は「UmbrellaTransitionSettings」を推奨(1つだけ置く)。
/// 傘の絵は、上から見た傘が、正方形の画像いっぱいに描かれ、背景が透明なもの(中心が回転の中心になる)。
/// </summary>
[CreateAssetMenu(fileName = "UmbrellaTransitionSettings", menuName = "StreamGame/Umbrella Transition Settings")]
public class UmbrellaTransitionSettings : ScriptableObject
{
    const string ResourceName = "UmbrellaTransitionSettings";

    [Header("傘の画像(上から見た傘。Texture Type は Sprite。複数入れると、傘ごとにランダムで選ばれる)")]
    [SerializeField] Sprite[] umbrellas;

    [Header("効果音(任意。傘が動き出す瞬間に鳴る Wwise のイベント。空なら鳴らさない)")]
    [SerializeField] AK.Wwise.Event sweepSE;

    public Sprite[] Umbrellas
    {
        get { return umbrellas; }
    }

    /// 傘が動き出す瞬間に鳴らす効果音
    public AK.Wwise.Event SweepSE
    {
        get { return sweepSE; }
    }

    /// 使える画像が1つでも入っているか
    public bool HasUmbrella
    {
        get
        {
            if (umbrellas == null) return false;
            for (int i = 0; i < umbrellas.Length; i++)
            {
                if (umbrellas[i] != null) return true;
            }
            return false;
        }
    }

    /// Resources の中(サブフォルダも含む)から設定を探して読む(なければ null)
    public static UmbrellaTransitionSettings Load()
    {
        UmbrellaTransitionSettings[] found = Resources.LoadAll<UmbrellaTransitionSettings>("");
        for (int i = 0; i < found.Length; i++)
        {
            if (found[i].name == ResourceName) return found[i];
        }
        if (found.Length > 0) return found[0];
        return null;
    }
}
