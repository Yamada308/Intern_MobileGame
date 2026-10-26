using System.Collections;
using UnityEngine;

public class ChangePage : MonoBehaviour
{
    [SerializeField][Header("テキストを表示させるスクリプト")] private TextController textController;

    /// <summary>
    /// 現在のページ数(実際のページ数の-1)
    /// </summary>
    int currentPage = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    IEnumerator Start()
    {
        // 傘の遷移を待つ
        while (SceneTransition.IsBusy)
        {
            yield return null;
        }

        // 一拍空ける
        yield return new WaitForSeconds(0.7f);

        currentPage = 0;
        EndingManager.Instance.UpdateEndingType();
        PageChange();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PageChange()
    {
        // ページが6ページ以内なら
        if (currentPage < 6)
        {
            // 現在のページのテキストを表示
            textController.MoveText(EndingManager.Instance.GetText()[currentPage]);
            
        }
    }

    /// <summary>
    /// 画面がタップされたときに呼ばれるメソッド
    /// </summary>
    public void OnClickScreen()
    {
        if (textController.GetIsMoveText)
        {
            textController.ClickScreen();

            textController.SetIsMoveText(false);
        }
        // ページが6ページ以上ならホームに戻る
        else if (currentPage >= 5)
        {
            ChangeScene.Instance.SceneChange("TitleScene");
        }
        else
        {
            // ページ数を増やす
            ++currentPage;
            // 新しいページを表示する
            PageChange();
            
        }
    }
}
