using UnityEngine;
using UnityEngine.EventSystems;

public class SwipeController : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    // ページカウント表示
     private PageCountManager pageCountManager;

    
    [SerializeField][Header("スワイプに必要な最小移動量")] private float swipeThreshold = 100f;

    private Vector2 dragStartPosition;
    private int currentPage = 1;    // デフォルトのページ数
    [SerializeField][Header("最大ページ数")] private int totalPages = 2;

    void Start()
    {
        // ページカウントのscript取得
        pageCountManager = FindFirstObjectByType<PageCountManager>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        // ドラッグ開始位置を記録
        dragStartPosition = eventData.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
        // IEndDragHandler を動かすために必要（空処理でOK）
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        // ドラッグ終了位置との差分を計算
        Vector2 dragEndPosition = eventData.position;
        float distanceX = dragEndPosition.x - dragStartPosition.x;

        // 横方向のスワイプ判定
        if (Mathf.Abs(distanceX) >= swipeThreshold)
        {
            if (distanceX < 0)
            {
                // 左へスワイプ（次のページへ）
                NextPage();
                ShopItemManager.Instance.ChangePage(1);     // 次のページに
            }
            else
            {
                // 右へスワイプ（前のページへ）
                PrevPage();
                ShopItemManager.Instance.ChangePage(-1);    // 前のページに
            }
        }
    }

    /// <summary>
    /// 右のページへ
    /// </summary>
    private void NextPage()
    {
        if (currentPage < totalPages)
        {
            currentPage++;
            OnPageChanged();
        }
    }

    /// <summary>
    /// 左のページへ
    /// </summary>
    private void PrevPage()
    {
        if (currentPage > 1)
        {
            currentPage--;
            OnPageChanged();
        }
    }

    private void OnPageChanged()
    {
        // ページインジケーターの更新
        if (pageCountManager != null)
        {
            pageCountManager.UpdatePageIndicator(currentPage, totalPages);
        }

        Debug.Log($"ページ変更: {currentPage} / {totalPages}");
    }
}
