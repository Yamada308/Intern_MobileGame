using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class HomePager : MonoBehaviour,IBeginDragHandler,IDragHandler,IEndDragHandler
{
    [Header("参照")]
    [SerializeField] RectTransform viewport;
    [SerializeField] RectTransform container;
    [SerializeField] PageDots dots;

    [Header("設定")]
    [SerializeField] int startPage = 1;
    [SerializeField] float swipeThreshold = 0.2f;
    [SerializeField] float flickVelocity = 1000f;
    [SerializeField] float snapSpeed = 12f;
    [SerializeField] float overScroll = 100f;

    float pageWidth;
    int pageCount;
    int current;
    float targetX;
    float dragStartX;
    float velocityX;
    bool dragging;
    public int CurrentPage => current;

    void Start()
    {
        Canvas.ForceUpdateCanvases();

        pageCount = container.childCount;
        pageWidth = viewport.rect.width;

        //格ページを横一列に配置
        for (int i = 0; i < pageCount; i++)
        {
            var page = (RectTransform)container.GetChild(i);
            page.anchorMin = new Vector2(0, 0);
            page.anchorMax = new Vector2(0, 1);
            page.pivot = new Vector2(0, 0.5f);
            page.sizeDelta = new Vector2(pageWidth, 0);
            page.anchoredPosition = new Vector2(i * pageWidth, 0);
        }

        container.anchorMin = new Vector2(0, 0);
        container.anchorMax = new Vector2(0, 1);
        container.pivot = new Vector2(0, 0.5f);
        container.sizeDelta = new Vector2(pageWidth * pageCount, 0);

        current = Mathf.Clamp(startPage, 0, pageCount - 1);
        targetX = PageToX(current);
        container.anchoredPosition = new Vector2(targetX, 0);
        dots?.Set(current);
    }

    float PageToX(int page) => -page * pageWidth;

    public void OnBeginDrag(PointerEventData e)
    {
        dragging = true;
        dragStartX = container.anchoredPosition.x;
        velocityX = 0f;
    }

    public void OnDrag(PointerEventData e)
    {
        float x = container.anchoredPosition.x + e.delta.x;
        float min = PageToX(pageCount - 1) - overScroll;
        float max = overScroll;
        x = Mathf.Clamp(x, min, max);
        container.anchoredPosition = new Vector2(x, 0);

        //速度を滑らかに記録(話した瞬間はdeltaが0になりやすいため)
        float instant = e.delta.x / Mathf.Max(Time.unscaledDeltaTime, 0.0001f);
        velocityX = Mathf.Lerp(velocityX, instant, 0.5f);
    }

    public void OnEndDrag(PointerEventData e)
    {
        dragging = false;

        float moved = container.anchoredPosition.x - dragStartX;
        bool farEnough = Mathf.Abs(moved) > pageWidth * swipeThreshold;
        bool flicked = Mathf.Abs(velocityX) > flickVelocity;

        if(farEnough || flicked)
        {
            //右スワイプすると左のページ(index - 1)が出る
            float dir = farEnough ? moved : velocityX;
            current += dir > 0 ? -1 : 1;
        }

        current = Mathf.Clamp(current, 0, pageCount - 1);
        targetX = PageToX(current);
        dots?.Set(current);
    }

    void Update()
    {
        if (dragging) return;

        var p = container.anchoredPosition;
        p.x = Mathf.Lerp(p.x, targetX, Time.unscaledDeltaTime * snapSpeed);
        container.anchoredPosition = p;
    }

    public void GoToPage(int page)
    {
        current = Mathf.Clamp(page, 0, pageCount - 1);
        targetX = PageToX(current);
        dots?.Set(current);
    }
}
