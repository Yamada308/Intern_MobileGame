using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeScene : MonoBehaviour
{
    public static ChangeScene Instance { get; private set; }

    private void Awake()
    {
        //シングルトンインスタンスを設定
        Instance = this;
    }

    // シーンの遷移
    public void SceneChange(string sceneName)
    {
        // 遷移先がインゲームならフェード使用しない
        if (sceneName == "MainGameScene")
        {
            // シーンを切り替える
            SceneTransition.Go(sceneName);
        }

        // それ以外の遷移先ならフェードあり遷移
        else
        {
            StartCoroutine(FadeAndSwitchScene(sceneName));
        }
    }

    private IEnumerator FadeAndSwitchScene(string sceneName)
    {
        // フェードアウトを開始する
        if (Fade.Instance != null)
        {
            Fade.Instance.FadeOut();
        }

        // フェードアウトが滑らかに動き出すための1フレームを挟む
        yield return null;

        // フェードが終わるまで待つ
        float waitTime = (Fade.Instance != null) ? Fade.Instance.FadeTime : 0.5f;
        yield return new WaitForSecondsRealtime(waitTime);

        // LoadingSceneへ移動する準備
        PlayerPrefs.SetString("NextScene", sceneName);

        // ローディングシーンに切り替える
        SceneManager.LoadScene("LoadingScene");
    }

    
}
