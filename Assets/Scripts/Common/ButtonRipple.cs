using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// ボタンを押した場所から、薄い灰色の波紋がふわっと広がって消える、押した感触の担当。
/// ボタン(Button + Image)に付けるだけで動く。ボタンの中身(押したときの処理)は知らない。
/// ・波紋は、ボタンの外にはみ出さない(ボタンの文字の後ろに出る)
/// ・ゲームの時間が止まっていても動くよう、止まらない時間(unscaled)で動かす
/// </summary>
public class ButtonRipple : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] Color color = new Color(0.62f, 0.62f, 0.62f, 0.45f);  // 薄い灰色(Aが濃さ)
    [SerializeField] float duration = 0.5f;                                 // 広がって消えるまで(秒)
    [SerializeField] bool clipToButtonShape = false;                        // ONなら、丸い角などボタンの形に沿って切り取る(ボタンの Image に画像が必要)

    RectTransform rect;
    RectTransform layer;

    void Awake()
    {
        rect = (RectTransform)transform;
        CreateLayer();
    }

    // 波紋を置く層を、ボタンいっぱいの大きさで作る(ボタンの文字より後ろ、背景画像より手前)
    void CreateLayer()
    {
        GameObject go = new GameObject("RippleLayer", typeof(RectTransform));
        go.layer = gameObject.layer;
        layer = go.GetComponent<RectTransform>();
        layer.SetParent(rect, false);
        layer.anchorMin = Vector2.zero;
        layer.anchorMax = Vector2.one;
        layer.offsetMin = Vector2.zero;
        layer.offsetMax = Vector2.zero;
        layer.SetAsFirstSibling();

        if (clipToButtonShape && GetComponent<Image>() != null)
        {
            if (GetComponent<Mask>() == null)
            {
                gameObject.AddComponent<Mask>();   // ボタンの形で切り取る
            }
        }
        else
        {
            go.AddComponent<RectMask2D>();         // 四角く切り取る
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        Vector2 local;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, eventData.position, eventData.pressEventCamera, out local))
        {
            return;
        }
        StartCoroutine(Play(local));
    }

    IEnumerator Play(Vector2 local)
    {
        // 押した場所に、小さな丸を置く
        GameObject go = new GameObject("Ripple", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.layer = gameObject.layer;
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.SetParent(layer, false);
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = local - rect.rect.center;
        rt.sizeDelta = Vector2.zero;

        Image image = go.GetComponent<Image>();
        image.sprite = RippleSprite.Get();
        image.raycastTarget = false;   // ボタンの押しを邪魔しない
        image.color = color;

        // いちばん遠い角まで届く大きさ(直径)
        float diameter = FarthestCorner(local) * 2f;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float eased = 1f - (1f - t) * (1f - t) * (1f - t);    // 最初は速く、終わりに向けてゆっくり広がる
            float size = diameter * eased;
            rt.sizeDelta = new Vector2(size, size);

            Color c = color;
            c.a = color.a * (1f - t);                              // 広がりながら、だんだん薄くなる
            image.color = c;
            yield return null;
        }

        Destroy(go);
    }

    // 押した場所から、ボタンの四隅のうち、いちばん遠い角までの距離
    float FarthestCorner(Vector2 point)
    {
        Rect r = rect.rect;
        float best = 0f;
        Vector2[] corners =
        {
            new Vector2(r.xMin, r.yMin),
            new Vector2(r.xMin, r.yMax),
            new Vector2(r.xMax, r.yMin),
            new Vector2(r.xMax, r.yMax),
        };
        for (int i = 0; i < corners.Length; i++)
        {
            float d = Vector2.Distance(point, corners[i]);
            if (d > best)
            {
                best = d;
            }
        }
        return best;
    }

    // 無効になったときに、残っている波紋を片づける
    void OnDisable()
    {
        if (layer == null)
        {
            return;
        }
        for (int i = layer.childCount - 1; i >= 0; i--)
        {
            Destroy(layer.GetChild(i).gameObject);
        }
    }
}
