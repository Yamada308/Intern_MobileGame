using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// ポーズ画面のボタン(やり直し・ホームへ)が押されたときにすることを持つ担当(ゲームのシーンに置く)。
/// ボタンの OnClick に、Retry / GoHome をつなぐ。
/// どちらも、そのゲームの結果は残さない(お金は入らない。結果の画面にも行かない)。
/// 曲は止めてから移る(やり直したとき、同じ曲が「もう鳴っている」と見なされて、鳴らし直されないのを防ぐ)。
/// </summary>
public class PauseMenuActions : MonoBehaviour
{
    [Header("つなぐもの")]
    [SerializeField] PauseController pause;

    [Header("設定")]
    [SerializeField] string homeSceneName = "HomeScene";   // ホームのシーン名(Build Settings に入れておく)
    [SerializeField] int musicFadeMs = 300;                // 曲が消えるまでの時間

    bool leaving;

    /// 同じステージを、最初からやり直す
    public void Retry()
    {
        Leave(SceneManager.GetActiveScene().name);
    }

    /// ホーム画面へ戻る
    public void GoHome()
    {
        Leave(homeSceneName);
    }

    void Leave(string sceneName)
    {
        if (leaving) return;

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError("シーン「" + sceneName + "」が見つかりません。Build Settings の Scene List に追加してください。", this);
            return;
        }
        leaving = true;

        if (pause != null) pause.Resume();   // 時間・拍・曲・パネルを元に戻す(パネルが、傘の遷移に映り込まないようにもなる)

        if (AudioManager.Instance != null) AudioManager.Instance.StopBGM(musicFadeMs);

        SceneTransition.Go(sceneName);
    }
}
