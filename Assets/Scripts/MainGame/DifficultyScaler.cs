using System;
using UnityEngine;

/// <summary>
/// ゲーム中の難易度(0〜1)を管理する担当。
/// ミスをすると上がり、正解が続くと少しずつ戻る。シーンを開き直すと 0 から始まる(保存しない)。
/// 難易度に応じた「コメントの速さの倍率」と「troll の割合」を計算して返す。
/// ステージの基本値は StageApplier から読む。コメントを流す処理(CommentSpawner)は知らない。
/// </summary>
public class DifficultyScaler : MonoBehaviour
{
    [Header("つなぐもの")]
    [SerializeField] SwipeJudge judge;
    [SerializeField] StageApplier stage;

    [Header("上がり方・戻り方")]
    [SerializeField, Range(0f, 1f)] float missStep = 0.15f;      // ミス1回で上がる量
    [SerializeField, Range(0f, 1f)] float recoverStep = 0.04f;   // 正解1回で戻る量(ミスより小さく)

    [Header("ステージが読めないときの基本値")]
    [SerializeField] float fallbackSpeed = 1f;
    [SerializeField] float fallbackTrollRate = 0.25f;
    [SerializeField] float fallbackExtraSpeed = 1f;
    [SerializeField] float fallbackExtraTroll = 0.2f;

    float level;

    /// 難易度が変わったときに呼ばれる(0〜1)
    public event Action<float> Changed;

    /// 今の難易度(0 = いちばん易しい、1 = 最大)
    public float Level
    {
        get { return level; }
    }

    /// 今のコメントの速さの倍率(1 = ふつう)
    public float SpeedMultiplier
    {
        get
        {
            float baseSpeed = fallbackSpeed;
            float extra = fallbackExtraSpeed;
            if (stage != null && stage.Current != null)
            {
                baseSpeed = stage.Current.commentSpeed;
                extra = stage.Current.maxExtraSpeed;
            }
            return baseSpeed * (1f + level * extra);
        }
    }

    /// 今の troll の割合(0〜1)
    public float TrollRate
    {
        get
        {
            float baseRate = fallbackTrollRate;
            float extra = fallbackExtraTroll;
            if (stage != null && stage.Current != null)
            {
                baseRate = stage.Current.trollRate;
                extra = stage.Current.maxExtraTroll;
            }
            return Mathf.Clamp01(baseRate + level * extra);
        }
    }

    void OnEnable()
    {
        judge.Judged += OnJudged;
    }

    void OnDisable()
    {
        judge.Judged -= OnJudged;
    }

    void OnJudged(bool correct)
    {
        float next = level;
        if (correct) next -= recoverStep;
        else next += missStep;

        next = Mathf.Clamp01(next);
        if (Mathf.Approximately(next, level)) return;

        level = next;
        if (Changed != null) Changed(level);
    }
}
