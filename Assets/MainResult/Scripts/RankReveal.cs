using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// ランク発表の流れを進める担当(画面が暗い状態で始まる → ランクが回る → TAP の案内 → タップで暗幕が消えて詳細画面へ)。
/// 回している間のタップは「回転を飛ばして、すぐ確定」、止まったあとのタップは「詳細画面へ進む」。
/// 発表が終わると Closed が呼ばれる。ResultView は、それを待って収益のカウントアップを始める。
/// 注意: このスクリプトは、暗幕(Overlay)の外の、最初から表示されているオブジェクトに付けること。
/// 暗幕は、シーンが表示される最初のフレームから暗い状態にする(結果画面が一瞬見えるのを防ぐ)。
/// </summary>
public class RankReveal : MonoBehaviour
{
    [Header("暗幕(CanvasGroup を付けたオブジェクト。中に暗い画像・ランク・TAPの案内を入れる)")]
    [SerializeField] CanvasGroup group;
    [SerializeField] TapReceiver tapReceiver;   // 暗幕いっぱいの画像に付ける
    [SerializeField] RankFace face;
    [SerializeField] RankSpinner spinner;
    [SerializeField] GameObject tapPrompt;      // 「TAP」の案内。ランクが止まってから出る

    [Header("時間")]
    [SerializeField] float introWaitSeconds = 0.3f;   // 暗い画面のまま、ランクが回り出すまで待つ時間(秒)
    [SerializeField] float fadeOutSeconds = 0.3f;

    enum State { Intro, Spinning, WaitTap, Closing }

    State state;
    bool tapped;

    public bool IsDone { get; private set; }
    public event Action Closed;

    // Awake は、シーンが最初に描かれる前に呼ばれるので、結果画面が見える前に、暗幕を出せる
    void Awake()
    {
        if (group == null) return;

        group.alpha = 1f;
        group.gameObject.SetActive(true);
    }

    void Start()
    {
        if (group == null || tapReceiver == null || face == null || spinner == null)
        {
            Debug.LogWarning("RankReveal: 必要な欄がつながっていないので、発表を飛ばします");
            if (group != null) group.gameObject.SetActive(false);
            Finish();
            return;
        }

        face.Clear();
        if (tapPrompt != null) tapPrompt.SetActive(false);

        tapReceiver.Tapped += OnTapped;
        StartCoroutine(Run());
    }

    void OnDestroy()
    {
        if (tapReceiver != null) tapReceiver.Tapped -= OnTapped;
    }

    IEnumerator Run()
    {
        RankOutcome outcome = RankOutcome.Create();

        // 暗い画面のまま、少し待ってから回し始める
        state = State.Intro;
        if (introWaitSeconds > 0f) yield return new WaitForSecondsRealtime(introWaitSeconds);

        state = State.Spinning;
        bool spinDone = false;
        spinner.Play(face, outcome.Rank, () => spinDone = true);
        while (!spinDone) yield return null;

        state = State.WaitTap;
        tapped = false;
        if (tapPrompt != null) tapPrompt.SetActive(true);
        while (!tapped) yield return null;

        state = State.Closing;
        if (tapPrompt != null) tapPrompt.SetActive(false);
        yield return UiFader.Fade(group, 0f, fadeOutSeconds);
        group.gameObject.SetActive(false);

        Finish();
    }

    void OnTapped()
    {
        if (state == State.Spinning)
        {
            spinner.Skip();
            return;
        }
        if (state == State.WaitTap)
        {
            tapped = true;
        }
    }

    void Finish()
    {
        IsDone = true;
        if (Closed != null) Closed();
    }
}
