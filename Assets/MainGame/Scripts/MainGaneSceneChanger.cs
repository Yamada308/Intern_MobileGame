using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 時間切れになったら、次のシーンへ移る担当。
/// 制限時間は数えない(GameTimeLimit の仕事)。Finished を受け取って、シーンを切り替えるだけ。
/// 移るときは、傘の遷移(SceneTransition)を使う。
/// ※ 移動先のシーンは、File → Build Profiles(Build Settings)の Scene List に追加しておく。
/// </summary>
public class SceneChanger : MonoBehaviour
{
    [Header("つなぐもの")]
    [SerializeField] GameTimeLimit timeLimit;

    [Header("設定")]
    [SerializeField] string nextSceneName = "Result";  // 移動先のシーン名
    [SerializeField] float delaySeconds = 0.5f;         // 時間切れから移動までの待ち(秒)

    bool loading;

    void OnEnable()
    {
        timeLimit.Finished += OnFinished;
    }

    void OnDisable()
    {
        timeLimit.Finished -= OnFinished;
    }

    void OnFinished()
    {
        LoadNext();
    }

    /// すぐ移動したいとき(ボタンなど)からも呼べる
    public void LoadNext()
    {
        if (loading) return;
        loading = true;
        StartCoroutine(LoadRoutine());
    }

    IEnumerator LoadRoutine()
    {
        yield return new WaitForSecondsRealtime(delaySeconds);

        if (!Application.CanStreamedLevelBeLoaded(nextSceneName))
        {
            Debug.LogError("シーン「" + nextSceneName + "」が見つかりません。Build Settings の Scene List に追加してください。", this);
            loading = false;
            yield break;
        }

        // 傘の遷移つきで移る(今の画面が、傘の後ろに残る)
        SceneTransition.Go(nextSceneName);
    }
}
