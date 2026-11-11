using System;
using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>
/// スパチャの担当。金額ごとの色の決定、行の追加、合計、ありがとう表示。
/// 誰がいつ投げるか(自動・プレイヤー)は知らない。
/// </summary>
public class SuperChatManager : MonoBehaviour
{
    [System.Serializable]
    public struct Tier
    {
        public int minYen;        // この金額以上
        public Color background;  // 背景色
        public Color text;        // 文字色
    }

    [Header("つなぐもの")]
    [SerializeField] ChatView view;          // チャット欄の表示
    [SerializeField] ChatRowStyler styler;   // 行の見た目(任意。今のテーマのスパチャ用の見た目にする。色は金額のまま)
    [SerializeField] SwipeJudge judge;       // 任意。タップで獲得したとき点数にする / 失敗したときミスにする(空なら、シーンから自動で探す)

    [Header("表示(任意)")]
    [SerializeField] TMP_Text scTotalText;   // SC合計
    [SerializeField] TMP_Text thanksText;    // ありがとう表示

    [Header("スパチャの色(金額が大きい順に並べる)")]
    [SerializeField]
    Tier[] tiers =
    {
        new Tier { minYen = 10000, background = new Color32(0xE6, 0x2B, 0x2B, 255), text = Color.white }, // 赤
        new Tier { minYen = 5000,  background = new Color32(0xE9, 0x1E, 0x63, 255), text = Color.white }, // ピンク
        new Tier { minYen = 2000,  background = new Color32(0xF5, 0x7C, 0x00, 255), text = Color.white }, // オレンジ
        new Tier { minYen = 1000,  background = new Color32(0xFF, 0xCA, 0x28, 255), text = Color.black }, // 黄色
        new Tier { minYen = 500,   background = new Color32(0x1D, 0xE9, 0xB6, 255), text = Color.black }, // 緑
        new Tier { minYen = 200,   background = new Color32(0x00, 0xE5, 0xFF, 255), text = Color.black }, // 水色
        new Tier { minYen = 0,     background = new Color32(0x1E, 0x88, 0xE5, 255), text = Color.white }, // 青
    };

    int total;          // スパチャ合計
    Coroutine thanksCo; // ありがとう表示のコルーチン

    /// スパチャ合計
    public int Total
    {
        get { return total; }
    }

    /// タップが受け付けられたとき(行, 何回目か)。演出用
    public event Action<SuperChatRow, int> TapAccepted;

    void Start()
    {
        if (judge == null) judge = FindFirstObjectByType<SwipeJudge>();
        if (thanksText) thanksText.text = ""; // 再生時に消す
        Refresh();
    }

    /// スパチャを1件流す
    public void Post(string user, int yen, string msg)
    {
        Tier tier = GetTier(yen);
        ChatRow row = view.AddSuperChat(user, yen, msg, tier.background, tier.text);
        if (styler != null) styler.Apply(row, ChatRowKind.Super);   // 今のテーマの見た目にする

        Collect(user, yen);
    }

    /// スパチャを、3回タップで獲得する行として1件流す。合計と「ありがとう」は、獲得できたときに出す
    public ChatRow PostTappable(string user, int yen, string msg)
    {
        Tier tier = GetTier(yen);
        ChatRow row = view.AddSuperChat(user, yen, msg, tier.background, tier.text);
        if (styler != null) styler.Apply(row, ChatRowKind.Super);

        SuperChatRow tap = row.GetComponent<SuperChatRow>();
        if (tap == null)
        {
            Debug.LogWarning("SuperChatManager: ChatRow の Prefab に SuperChatRow がありません。タップでは獲得できません。", row);
            return row;
        }

        tap.Setup(user, yen);
        tap.TapAccepted += (i, grade) => OnTapAccepted(tap, i);
        tap.Succeeded += OnSucceeded;
        tap.Failed += OnFailed;
        return row;
    }

    void OnTapAccepted(SuperChatRow row, int index)
    {
        if (TapAccepted != null) TapAccepted(row, index);
    }

    // 3回タップできた。金額がそのまま点数になる
    void OnSucceeded(SuperChatRow row, int yen, TimingGrade grade)
    {
        Collect(row.User, yen);
        if (judge != null) judge.ReportSuperChat(yen, grade);
    }

    // タップを外した。ミスは通常のコメントと同じ扱い
    void OnFailed(SuperChatRow row)
    {
        if (judge != null) judge.ReportMiss();
    }

    // 合計に足して、「ありがとう」を出す
    void Collect(string user, int yen)
    {
        total += yen;
        Refresh();

        if (thanksText)
        {
            if (thanksCo != null) StopCoroutine(thanksCo);
            thanksCo = StartCoroutine(ThanksRoutine(user, yen));
        }
    }

    Tier GetTier(int yen)
    {
        foreach (var t in tiers) if (yen >= t.minYen) return t;
        return tiers[tiers.Length - 1];
    }

    IEnumerator ThanksRoutine(string user, int yen)
    {
        thanksText.text = user + "さん ¥" + yen.ToString("N0") + " ありがとう!";
        yield return new WaitForSeconds(3f);
        thanksText.text = "";
    }

    void Refresh()
    {
        if (scTotalText) scTotalText.text = "SC合計 ¥" + total.ToString("N0");
    }
}
