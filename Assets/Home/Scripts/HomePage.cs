using System;
using System.Collections;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;

public class HomePage : MonoBehaviour,IBeginDragHandler,IDragHandler,IEndDragHandler
{
    [Header("ページ構成")]
    [Tooltip("3pg分を横に並べた親。アンカーは左上。各ページハ画面幅と同じ")]
    [SerializeField] private RectTransform pagesRoot;

    [Tooltip("ページの総数")]
    [SerializeField] private int pageCount = 3;

    [Header("スワイプ判定")]
    [Tooltip("これ以上ドラックしたら隣のページへ進む")]
    [SerializeField, Range(0.05f, 0.5f)] private float swipeThreshold = 0.2f;

    [Tooltip("ページが吸い付くまでの時間")]
    [SerializeField] private float snapDuration = 0.25f;

    [Tooltip("両端で引っ張られる余白。0にすると端で止まる")]
    [SerializeField, Range(0f, 0.3f)] private float overScroll = 0.1f;

    [Header("連携")]
    [Tooltip("ページの●の表示。設定しなくてもウフォクよ")]
    [SerializeField] private PageDots dots;

    //現在表示中のページ番号
    public int currentPage {  get; private set; }

    //切り替わり時に通知

    public event Action<int> OnPageChanged;

    private Canvas canvas;
    private float pageWidth;
    private float dragStartX;
    private Coroutine snapRoutine;
    private bool[] hasPageContent;  //ページごとに中身があるかを記録

    private void Awake()
    {
        //初めは前頁進めれる
        hasPageContent = new bool[pageCount];

        for(int i = 0; i < pageCount;i++)
        {
            hasPageContent[i] = true;
        }
    }

    private void Start()
    {
        //canvasの取得
        canvas = GetComponentInParent<Canvas>();
        //このオブジェクトの幅を位ページ分の幅とする
        pageWidth = ((RectTransform)transform).rect.width;
        //初めは０番目を表示
        SetPageImmediate(0);
    }

    //ドラッグ処理
    public void OnBeginDrag(PointerEventData e)
    {
        if(snapRoutine != null)
        {
            StopCoroutine(snapRoutine);
        }

        dragStartX = pagesRoot.anchoredPosition.x;
    }

    //指の移動量に合わせてpagesRootを動かす
    public void OnDrag(PointerEventData e)
    {
        float dragDistance = (e.position.x - e.pressPosition.x) / canvas.scaleFactor;
        float x = dragStartX + dragDistance;

        //動かせる周囲を制限
        float min = -MaxPageIndex * pageWidth - pageWidth * overScroll;
        float max = pageWidth * overScroll;

        pagesRoot.anchoredPosition = new Vector2(Mathf.Clamp(x, min, max), 0);
    }

    //ダラック終了移動量を見て、次のページかどうかを見る
    public void OnEndDrag(PointerEventData e)
    {
        //指をさした位置かか話した位置までの横方向の移動量
        float dragDistance = (e.position.x - e.pressPosition.x) / canvas.scaleFactor;

        //基本は今のページに戻る
        int target = currentPage;
    
        if(Mathf.Abs(dragDistance) > pageWidth * swipeThreshold)
        {
            //左スワイプ→右側のページを出す
            //左へスパイプ
            target += dragDistance < 0 ? 1 : -1;
        }
        GoToPage(target);
    }

    //ページ移動
    public void GoToPage(int index)
    {
        //範囲外の番号が来ても壊れないように書生
        index = Mathf.Clamp(index, 0, MaxPageIndex);

        bool changed = index != currentPage;

        currentPage = index;

        //前のスナップが残っていたら止めてから、新しいスナップを開始
        if(snapRoutine != null)
        {
            StopCoroutine(snapRoutine);
        }
        snapRoutine = StartCoroutine(Snap(-index * pageWidth));

        //ページが切り替わった時だけ通知する
        if (changed)
        {
            OnPageChanged?.Invoke(currentPage);
        }

        //ページ点も行進
        if(dots != null)
        {
            dots.SetPage(currentPage);
        }
    }

    private void SetPageImmediate(int index)
    {
        currentPage = index;
        pagesRoot.anchoredPosition = new Vector2(-index * pageWidth, 0);
        if(dots != null)
        {
            dots.SetPage(index);
        }
    }

    //現在地から目標値まで段々減速しながら動かす
    private IEnumerator Snap(float targetX)
    {
        float startX = pagesRoot.anchoredPosition.x;
        float t = 0f;

        while(t < 1f)
        {
            t += Time.unscaledDeltaTime / snapDuration;

            //イージング
            float eased = 1f - Mathf.Pow(1f - Mathf.Clamp01(t), 3f);

            pagesRoot.anchoredPosition = new Vector2(Mathf.Lerp(startX, targetX, eased), 0);

            yield return null;
        }

        //誤差が残らないように最終位置に合わせる
        pagesRoot.anchoredPosition = new Vector2(targetX, 0);
    }

    private int MaxPageIndex
    {
        get
        {
            for(int i = pageCount - 1; i > 0;i--)
            {
                if (hasPageContent[i])
                {
                    return i;
                }
            }
            return 0;
        }
    }

    public void SetHasPageContent(int index,bool hasContent)
    {
        if (index <= 0 || index >= pageCount) return;

        hasPageContent[index] = hasContent;

        //ページ点も進める数の分だけ表示
        if(dots != null)
        {
            dots.SetCount(MaxPageIndex + 1);
        }

        //今いるおえーじが進めない範囲になったら戻す
        if(currentPage > MaxPageIndex)
        {
            GoToPage(MaxPageIndex);
        }
    }
}