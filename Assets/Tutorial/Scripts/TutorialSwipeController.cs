using UnityEngine;
using UnityEngine.EventSystems;

public class TutorialSwipeController : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{

    [SerializeField][Header("スワイプに必要な最小移動量")] private float swipeThreshold = 50f;

    private Vector2 dragStartPosition;

    private int totalPages;

    void Start()
    {
        totalPages = TutorialManager.Instance.MaxPageCount;

        OnPageChanged();
    }

    void OnEnable()
    {
        if (TutorialManager.Instance != null)
        {
            TutorialManager.Instance.currentPage = 0;
        }
        
        OnPageChanged();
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
            }
            else
            {
                // 右へスワイプ（前のページへ）
                PrevPage();
            }
        }
    }

    /// <summary>
    /// 右のページへ
    /// </summary>
    private void NextPage()
    {
        if (TutorialManager.Instance.currentPage < totalPages)
        {
            TutorialManager.Instance.currentPage++;
            OnPageChanged();
        }
    }

    /// <summary>
    /// 左のページへ
    /// </summary>
    private void PrevPage()
    {
        if (TutorialManager.Instance.currentPage > 0)
        {
            TutorialManager.Instance.currentPage--;
            OnPageChanged();
        }
    }

    private void OnPageChanged()
    {
        if (TutorialManager.Instance != null && TutorialPage.Instance != null)
        {
            if (TutorialManager.Instance.isScene && TutorialManager.Instance.currentPage >= TutorialManager.Instance.MaxPageCount)
            {
                TutorialManager.Instance.SaveUnlockedTutorial();

                ChangeScene.Instance.SceneChange("MainGameScene");
            }

            else if (TutorialManager.Instance.currentPage < TutorialManager.Instance.MaxPageCount)
            {
                if (TutorialManager.Instance != null && TutorialPage.Instance != null)
                {
                    TutorialManager.Instance.UpdateTutorialPage();
                    TutorialPage.Instance.UpdatepafeCount();
                }
            }
        }
    }
}

