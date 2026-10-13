using UnityEngine;

/// <summary>
/// 選ばれたステージの設定を、ゲームの各担当に渡す担当(ゲームのシーンに置く)。
/// 制限時間・正解と不正解の点数・コメントの基本の速さと troll の割合を決める。
/// ゲーム中に変わる難易度は DifficultyScaler の仕事。ここは始まる前に1回渡すだけ。
/// 登録しなかった(空の)担当には渡さない。stages.json が読めなければ、Inspector の値のまま遊べる。
/// </summary>
[DefaultExecutionOrder(-100)]   // 他のスクリプトの Start より先に反映する
public class StageApplier : MonoBehaviour
{
    [Header("つなぐもの")]
    [SerializeField] StageCatalog catalog;

    [Header("設定を渡す相手(使わないものは空のまま)")]
    [SerializeField] GameTimeLimit timeLimit;
    [SerializeField] SwipeJudge judge;

    [Header("テスト用(エディタで直接ステージを試すとき)")]
    [SerializeField] bool useOverride = false;
    [SerializeField] int overrideIndex = 0;

    StageEntry current;

    /// 今のステージ(読めなかったときは null)
    public StageEntry Current
    {
        get { return current; }
    }

    void Awake()
    {
        int index = CurrentStage.Index;
        if (useOverride) index = overrideIndex;

        current = catalog.Get(index);
        if (current == null)
        {
            Debug.LogWarning("StageApplier: ステージを読めなかったので、Inspector の値で遊びます。", this);
            return;
        }

        if (timeLimit != null) timeLimit.SetDuration(current.duration);
        if (judge != null) judge.SetPoints(current.correctPoint, current.wrongPoint);
    }
}
