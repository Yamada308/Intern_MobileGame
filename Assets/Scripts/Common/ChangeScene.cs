using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeScene : MonoBehaviour
{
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

        // 画面が隠れたあとにシーンを切り替える
        SceneManager.LoadScene(sceneName);

        // シーンが切り替わったあとにフェードイン（画面を明るくする）を呼ぶ
        Fade.Instance.FadeIn();
    }
}
