using UnityEngine;

/// <summary>
/// 今、遊ぶステージの番号(0から)を覚えておく入れ物(静的クラス)。
/// ステージ選択の画面が Select で決め、ゲームのシーンの StageApplier が読む。
/// 「もう一度」で同じシーンを開き直しても、番号はそのまま残る。
/// </summary>
public static class CurrentStage
{
    public static int Index { get; private set; }

    public static void Select(int index)
    {
        Index = Mathf.Max(0, index);
    }

    // エディタで「ドメインリロードなし」で再生しても、前回の選択を引きずらないようにする
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetState()
    {
        Index = 0;
    }
}
