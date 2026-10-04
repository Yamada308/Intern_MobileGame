using UnityEngine;

public class ResultUIController : MonoBehaviour
{
    [SerializeField][Header("成功時のUI")] private GameObject successUI;
    [SerializeField][Header("失敗時のUI")] private GameObject failureUI;

    void Start()
    {
        // ゲーム開始時は両方とも非表示にしておく
        HideAll();
    }

    // 成功UIを表示
    public void ShowSuccess()
    {
        if (successUI != null) successUI.SetActive(true);
        if (failureUI != null) failureUI.SetActive(false);
    }

    // 失敗UIを表示
    public void ShowFailure()
    {
        if (failureUI != null) failureUI.SetActive(true);
        if (successUI != null) successUI.SetActive(false);
    }

    // 両方のUIを非表示にする
    public void HideAll()
    {
        if (successUI != null) successUI.SetActive(false);
        if (failureUI != null) failureUI.SetActive(false);
    }
}