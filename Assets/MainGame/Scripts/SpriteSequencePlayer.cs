using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 連番画像(パラパラ漫画)を、Image の絵を切り替えて再生する担当(Image と同じオブジェクトに付ける)。
/// 何の演出か・いつ出すかは知らない。渡された画像の並びを、指定した秒数で最初から最後まで見せて、終わったら知らせる。
/// 止まらない時間(unscaled)で進む。
/// </summary>
[RequireComponent(typeof(Image))]
public class SpriteSequencePlayer : MonoBehaviour
{
    Image image;
    Sprite[] frames;
    float seconds;
    float elapsed;
    bool playing;
    RectTransform rect;
    Vector2 startPosition;
    float driftX;

    /// 再生が終わったときに呼ばれる
    public event Action<SpriteSequencePlayer> Finished;

    void Awake()
    {
        image = GetComponent<Image>();
        rect = image.rectTransform;
    }

    /// 最初から再生する
    public void Play(Sprite[] sequence, float totalSeconds, float driftDistanceX)
    {
        if (image == null) image = GetComponent<Image>();
        rect = image.rectTransform;
        startPosition = rect.anchoredPosition;
        driftX = driftDistanceX;
        if (sequence == null || sequence.Length == 0) return;

        frames = sequence;
        seconds = Mathf.Max(0.05f, totalSeconds);
        elapsed = 0f;
        playing = true;
        image.sprite = frames[0];
        image.enabled = true;
    }

    void Update()
    {
        if (!playing) return;

        elapsed += Time.unscaledDeltaTime;
        if (elapsed >= seconds)
        {
            playing = false;
            image.enabled = false;
            if (Finished != null) Finished(this);
            return;
        }

        // 最初は速く、だんだんゆっくり、スワイプの向きへ流れる
        float t = elapsed / seconds;
        float eased = 1f - (1f - t) * (1f - t);
        rect.anchoredPosition = startPosition + new Vector2(driftX * eased, 0f);

        int index = (int)(elapsed / seconds * frames.Length);
        if (index >= frames.Length) index = frames.Length - 1;
        image.sprite = frames[index];
    }
}
