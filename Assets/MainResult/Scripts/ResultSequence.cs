using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// リザルト画面の「見せる順番」を決める担当(リザルトのシーンに置く)。
/// 最初は、所持金とUIだけが見えている。そのあと、次の順に出す。
///   1. スコア(獲得金額)がカウントアップで出る
///   2. 少し待って、所持金が獲得前から獲得後まで増える
///   3. 少し遅れて、ランクがスタンプのように押される
///   4. コメントとキャラクターが出る
///   5. ホームボタンが出る
/// 数字を数える(ResultView)・ランクの演出(RankView / RankEffect)・スタンプの動き(StampPop)は、それぞれの担当に任せて、
/// ここは「いつ始めさせるか」だけを決める。傘の遷移が終わるまで、始めずに待つ。
/// 隠したい物は、それぞれのグループに入れる(最初は透明で、触れない)。ゲームの時間が止まっていても動く。
/// </summary>
public class ResultSequence : MonoBehaviour
{
    [Header("つなぐもの")]
    [SerializeField] ResultView resultView;     // お金のカウントアップを始めさせる(ResultView の Start Manually を ON にする)
    [SerializeField] RankView rankView;         // ランクの演出を始めさせる(RankView の Play Effect At Start を OFF にする)
    [SerializeField] StampPop rankStamp;        // ランクの画像(RankImage)に付けた StampPop

    [Header("最初は隠しておく物(Hierarchy からドラッグ)")]
    [SerializeField] GameObject[] scoreObjects;     // 1. スコアの数字(ScoreDigit など)と、その見出し
    [SerializeField] GameObject[] rankObjects;      // 2. ランクのまわり(ランクの背景など。ランクの画像そのものは入れない)
    [SerializeField] GameObject[] commentObjects;   // 3. コメントとキャラクター
    [SerializeField] GameObject[] homeObjects;      // 4. ホームボタン

    [Header("タイミング(秒)")]
    [SerializeField] float firstWait = 0.6f;        // 画面が見えてから、スコアを出すまで
    [SerializeField] float scoreWait = 1.6f;        // スコアを出してから、所持金が増え始めるまで(獲得金額のカウントアップを見せる時間。その Duration より長くする)
    [SerializeField] float transferWait = 1.2f;     // 所持金が増え始めてから、ランクまで(増える時間。所持金の Duration より長くする)
    [SerializeField] float commentWait = 0.9f;      // ランクのスタンプが押されてから、コメントまで
    [SerializeField] float homeWait = 0.7f;         // コメントが出てから、ホームボタンまで
    [SerializeField] float fadeSeconds = 0.12f;     // 出るまでの時間(短いほど、パッと出る)
    [SerializeField, Range(0.3f, 1f)] float popFrom = 0.8f;   // 出る瞬間の小さい状態(1 = 大きさは変えない。小さいほど、ポンと膨らんで出る)

    readonly Dictionary<GameObject, Vector3> baseScales = new Dictionary<GameObject, Vector3>();

    void Awake()
    {
        // 見せる順番が来るまで、見えない・触れない状態にしておく
        HideAll(scoreObjects);
        HideAll(rankObjects);
        HideAll(commentObjects);
        HideAll(homeObjects);

        if (rankStamp != null) rankStamp.Hide();
    }

    void Start()
    {
        StartCoroutine(Run());
    }

    IEnumerator Run()
    {
        // 傘の遷移が終わるまで待つ(傘の下で、始まってしまわないように)
        while (SceneTransition.IsBusy) yield return null;

        // 所持金とUIだけが見えている状態から、少し待つ
        yield return new WaitForSecondsRealtime(firstWait);

        // 1. スコア(獲得金額)をカウントアップで出す
        if (resultView != null) resultView.ShowEarned();
        yield return FadeInAll(scoreObjects);
        yield return new WaitForSecondsRealtime(scoreWait);

        // 2. 所持金を、獲得後の金額まで増やす(獲得金額はそのまま残す)
        if (resultView != null) resultView.TransferToTotal();
        yield return new WaitForSecondsRealtime(transferWait);

        // 3. ランクをスタンプで押す(着地の瞬間に、揺れや光る輪を始める)
        yield return FadeInAll(rankObjects);
        if (rankStamp != null)
        {
            yield return StartCoroutine(rankStamp.Play(OnRankLanded));
        }
        else
        {
            OnRankLanded();
        }
        yield return new WaitForSecondsRealtime(commentWait);

        // 4. コメントとキャラクター
        yield return FadeInAll(commentObjects);
        yield return new WaitForSecondsRealtime(homeWait);

        // 5. ホームボタン
        yield return FadeInAll(homeObjects);
    }

    // スタンプが着地した瞬間
    void OnRankLanded()
    {
        if (rankView != null) rankView.PlayEffect();
    }

    // グループの全部を、見えない・触れない状態にする
    void HideAll(GameObject[] targets)
    {
        if (targets == null) return;

        for (int i = 0; i < targets.Length; i++)
        {
            if (targets[i] == null) continue;
            CanvasGroup g = GetGroup(targets[i]);
            g.alpha = 0f;
            g.interactable = false;
            g.blocksRaycasts = false;

            // 元の大きさを覚えて、小さくしておく(出るときに、ポンと膨らむ)
            baseScales[targets[i]] = targets[i].transform.localScale;
            targets[i].transform.localScale = baseScales[targets[i]] * popFrom;
        }
    }

    // グループの全部を、同時になめらかに出す(出たら触れるようにする)
    IEnumerator FadeInAll(GameObject[] targets)
    {
        if (targets == null || targets.Length == 0) yield break;

        float elapsed = 0f;
        while (elapsed < fadeSeconds)
        {
            elapsed += Time.unscaledDeltaTime;
            float a = Mathf.Clamp01(elapsed / fadeSeconds);
            SetAlpha(targets, a);
            SetScale(targets, EaseOutBack(a));
            yield return null;
        }

        SetAlpha(targets, 1f);
        SetScale(targets, 1f);
        for (int i = 0; i < targets.Length; i++)
        {
            if (targets[i] == null) continue;
            CanvasGroup g = GetGroup(targets[i]);
            g.interactable = true;
            g.blocksRaycasts = true;
        }
    }

    // 出る途中の大きさ(popFrom → 1 へ、少し行き過ぎてから戻る)
    void SetScale(GameObject[] targets, float progress)
    {
        float scale = Mathf.LerpUnclamped(popFrom, 1f, progress);
        for (int i = 0; i < targets.Length; i++)
        {
            if (targets[i] == null) continue;
            Vector3 baseScale;
            if (!baseScales.TryGetValue(targets[i], out baseScale)) baseScale = Vector3.one;
            targets[i].transform.localScale = baseScale * scale;
        }
    }

    // 最初は速く、少し行き過ぎて、戻って止まる
    float EaseOutBack(float t)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        float x = t - 1f;
        return 1f + c3 * x * x * x + c1 * x * x;
    }

    void SetAlpha(GameObject[] targets, float alpha)
    {
        for (int i = 0; i < targets.Length; i++)
        {
            if (targets[i] == null) continue;
            GetGroup(targets[i]).alpha = alpha;
        }
    }

    // CanvasGroup を返す(なければ付ける)
    CanvasGroup GetGroup(GameObject target)
    {
        CanvasGroup g = target.GetComponent<CanvasGroup>();
        if (g == null) g = target.AddComponent<CanvasGroup>();
        return g;
    }
}
