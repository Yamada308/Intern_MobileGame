using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Loading : MonoBehaviour
{
    [Header("UI参照")]
    [SerializeField][Header("TIPSを表示するテキスト")] private TextMeshProUGUI tipsText;
    [SerializeField][Header("now loading..... を表示するテキスト")] private TextMeshProUGUI loadingText;
    [SerializeField][Header("時計回りに回転させるアイコン")] private RectTransform loadingIcon;

    [Header("アニメーション設定")]
    [SerializeField][Header("ドットが1つ増える間隔（秒）")] private float dotInterval = 0.5f;
    [SerializeField][Header("アイコンが1回転する時間（秒）")] private float rotationDuration = 3.0f;

    [SerializeField][Header("最低限見せる時間（秒）")] private float stayTime = 3.0f;

    private List<string> tipsList = new List<string>()
    {
        "配信者の名前は梅宮めいというぞ",
        "梅宮めいは実はコミュ障なんだって…",
        "梅宮めいは幼く落ち着かない性格らしい…",
        "高いメンシプに入るほど多くの配信を見られる！",
        "ショップでは、配信者に着せ替えさせるアイテムを購入できる！",
        "ホームから購入したアイテムが見えるらしい！"
    };

    void Start()
    {
        // ローディング画面に入った瞬間、前のシーンの白丸を透明にしてTIPSを見えやすくする
        if (Fade.Instance != null)
        {
            Fade.Instance.SetFadeAlpha(0.0f);
        }

        // TIPSとアニメーション開始
        ShowRandomTips();
        StartCoroutine(LoadingAnimationRoutine());

        // すぐにロードを始めるのではなく、ローディング画面の描画が安定するまで1フレーム待ってから裏ロードを開始する
        StartCoroutine(DelayedLoadStart());
    }

    private IEnumerator DelayedLoadStart()
    {
        // 画面が確実に描画されるまで1～2フレーム待機する
        yield return null;
        yield return null;

        // ChangeSceneから渡された「次にいくべきシーン名」をゲットして裏ロード＆待機を同時に開始
        string nextScene = PlayerPrefs.GetString("NextScene", "HomeScene");
        StartCoroutine(LoadTargetSceneAsync(nextScene));
    }

    private void ShowRandomTips()
    {
        if (tipsText != null && tipsList.Count > 0)
        {
            int randomIndex = Random.Range(0, tipsList.Count);
            tipsText.text = tipsList[randomIndex];
        }
    }

    private IEnumerator LoadingAnimationRoutine()
    {
        int dotCount = 0;
        int maxDots = 5;
        float timer = 0f;

        while (true)
        {
            timer += Time.unscaledDeltaTime;

            if (timer >= dotInterval)
            {
                timer = 0f;
                dotCount++;
                if (dotCount > maxDots)
                {
                    dotCount = 0;
                }

                string dots = new string('.', dotCount);
                if (loadingText != null)
                {
                    loadingText.text = $"now loading{dots}";
                }
            }

            if (loadingIcon != null)
            {
                float angle = -360f * (Time.unscaledDeltaTime / rotationDuration);
                loadingIcon.Rotate(0f, 0f, angle);
            }

            yield return null;
        }
    }

    private IEnumerator LoadTargetSceneAsync(string sceneName)
    {
        float elapsedTime = 0f;

        // 次のシーンの非同期読み込みを開始（一時停止）
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        asyncLoad.allowSceneActivation = false;

        // 読み込み（90%）と、最低限の時間の両方が完了するまでループで待つ
        while (asyncLoad.progress < 0.9f || elapsedTime < stayTime)
        {
            elapsedTime += Time.unscaledDeltaTime;
            yield return null;
        }

        // --- ロード完了 ＆ 最低限の時間が経過 ---

        // 次のシーンへ切り替わる「直前」に、白丸を再び真っ白に戻す
        if (Fade.Instance != null)
        {
            Fade.Instance.SetFadeAlpha(1.0f);
        }

        // 画面切り替えを許可する
        asyncLoad.allowSceneActivation = true;

        // シーンが切り替わった瞬間にフェードインして画面を明るくする
        if (Fade.Instance != null)
        {
            Fade.Instance.FadeIn();
        }
    }
}