using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// ランク発表の流れを進める担当(画面が暗くなる → ランクが回る → TAP の案内 → タップで暗幕が消えて詳細画面へ)。
/// 回している間のタップは「回転を飛ばして、すぐ確定」、止まったあとのタップは「詳細画面へ進む」。
/// 発表が終わると Closed が呼ばれる。ResultView は、それを待って収益のカウントアップを始める。
/// 注意: このスクリプトは、暗幕(Overlay)の外の、最初から表示されているオブジェクトに付けること。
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
    [SerializeField] float fadeInSeconds = 0.4f;
    [SerializeField] float fadeOutSeconds = 0.3f;

    enum State { Intro, Spinning, WaitTap, Closing }

    State state;
    bool tapped;

    public bool IsDone { get; private set; }
    public event Action Closed;

    void Start()
    {
        if (group == null || tapReceiver == null || face == null || spinner == null)
        {
            Debug.LogWarning("RankReveal: 必要な欄がつながっていないので、発表を飛ばします");
            Finish();
            return;
        }

        group.alpha = 0f;
        group.gameObject.SetActive(true);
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

        state = State.Intro;
        yield return UiFader.Fade(group, 1f, fadeInSeconds);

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
