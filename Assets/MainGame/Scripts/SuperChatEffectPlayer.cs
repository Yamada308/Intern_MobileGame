using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// スーパーチャットをタップしたとき、その行に連番画像のエフェクトを出す担当(ゲームのシーンに置く)。
/// 1回目 = 小、2回目 = 中、3回目(獲得)= 大。Effects の 0・1・2 番に、それぞれの連番画像を入れる。
/// 何回タップされたかは SuperChatManager から聞く。点数やタップのルールは知らない。
/// 使い方: SwipeEffectPlayer と同じ、全画面の Effect Layer(Raycast は受けない)をつなぐ。
/// </summary>
public class SuperChatEffectPlayer : MonoBehaviour
{
    [Serializable]
    public class TapEffect
    {
        public Sprite[] frames;                 // 連番画像
        public float seconds = 0.6f;            // 再生にかける秒数
        public float sizeInRows = 3f;           // 画像の高さが、行の高さの何倍か
        public Color color = Color.white;
        public Vector2 offset;                  // 行の真ん中からのずれ
    }

    [Header("つなぐもの")]
    [SerializeField] SuperChatManager manager;
    [SerializeField] RectTransform effectLayer;

    [Header("エフェクト(0 = 1回目・小 / 1 = 2回目・中 / 2 = 3回目・大)")]
    [SerializeField] TapEffect[] effects = new TapEffect[3];

    readonly Stack<SpriteSequencePlayer> pool = new Stack<SpriteSequencePlayer>();

    void Awake()
    {
        if (manager == null) manager = FindFirstObjectByType<SuperChatManager>();
    }

    void OnEnable()
    {
        if (manager != null) manager.TapAccepted += OnTapAccepted;
    }

    void OnDisable()
    {
        if (manager != null) manager.TapAccepted -= OnTapAccepted;
    }

    void OnTapAccepted(SuperChatRow row, int index)
    {
        if (effectLayer == null || row == null) return;

        int i = index - 1;
        // 獲得できた最後のタップは、必要回数が何回でも「大」(最後の番号)を使う
        if (index >= row.TapsRequired) i = effects.Length - 1;
        if (i < 0 || i >= effects.Length) return;

        TapEffect fx = effects[i];
        if (fx == null || fx.frames == null || fx.frames.Length == 0) return;

        Play(fx, (RectTransform)row.transform);
    }

    void Play(TapEffect fx, RectTransform rowRect)
    {
        // 行の四隅を、演出の層の座標に直して、行の真ん中と高さを測る
        Vector3[] corners = new Vector3[4];
        rowRect.GetWorldCorners(corners);
        Vector2 bottomLeft = effectLayer.InverseTransformPoint(corners[0]);
        Vector2 topRight = effectLayer.InverseTransformPoint(corners[2]);
        Vector2 center = (bottomLeft + topRight) * 0.5f;
        float rowHeight = Mathf.Abs(topRight.y - bottomLeft.y);

        float aspect = 1f;   // 縦 / 横
        Sprite first = fx.frames[0];
        if (first != null && first.rect.width > 0f) aspect = first.rect.height / first.rect.width;

        float height = rowHeight * fx.sizeInRows;
        float width = height / aspect;

        SpriteSequencePlayer player = Take();
        Image image = player.GetComponent<Image>();
        image.color = fx.color;
        RectTransform r = image.rectTransform;
        r.sizeDelta = new Vector2(width, height);
        r.anchoredPosition = center + fx.offset;

        player.Play(fx.frames, fx.seconds, 0f);
    }

    SpriteSequencePlayer Take()
    {
        if (pool.Count > 0)
        {
            SpriteSequencePlayer pooled = pool.Pop();
            pooled.gameObject.SetActive(true);
            return pooled;
        }

        GameObject go = new GameObject("SuperChatFx", typeof(RectTransform), typeof(Image), typeof(SpriteSequencePlayer));
        go.transform.SetParent(effectLayer, false);
        Image image = go.GetComponent<Image>();
        image.raycastTarget = false;
        image.preserveAspect = false;
        RectTransform r = image.rectTransform;
        r.anchorMin = new Vector2(0.5f, 0.5f);
        r.anchorMax = new Vector2(0.5f, 0.5f);
        r.pivot = new Vector2(0.5f, 0.5f);

        SpriteSequencePlayer player = go.GetComponent<SpriteSequencePlayer>();
        player.Finished += Release;
        return player;
    }

    void Release(SpriteSequencePlayer player)
    {
        player.gameObject.SetActive(false);
        pool.Push(player);
    }
}
