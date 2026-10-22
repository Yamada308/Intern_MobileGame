using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeScene : MonoBehaviour
{
    public static ChangeScene Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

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
        Fade.Instance.FadeOut();

        // フェードが終わるまで待つ
        yield return new WaitForSecondsRealtime(Fade.Instance.FadeTime);

        // LoadingSceneへ移動する
        PlayerPrefs.SetString("NextScene", sceneName);

        // 一度LoadingSceneに移動する
        SceneManager.LoadScene("LoadingScene");
    }

    
}
