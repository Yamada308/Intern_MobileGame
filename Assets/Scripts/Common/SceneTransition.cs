using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// シーンの移動を、傘の遷移つきで行う入口。どこからでも SceneTransition.Go("シーン名") と呼ぶだけ。
/// 流れ: 今の画面を撮る → 次のシーンを裏で読む → 傘が上から下へ流れて、通った跡が次のシーンになる。
/// 見た目は UmbrellaSweep、画面を撮るのは ScreenSnapshot の仕事。ここは順番を進めるだけ。
/// シーンに何も置かなくてよい(最初に呼ばれたときに、自動で作られる)。
/// ※ 次のシーンの演出を、遷移が終わってから始めたいときは、IsBusy が false になるのを待つ。
/// </summary>
public class SceneTransition : MonoBehaviour
{
    static SceneTransition instance;

    UmbrellaSweep sweep;
    bool busy;

    /// 遷移の最中(次のシーンを読み始めてから、傘が通り抜けるまで)なら true
    public static bool IsBusy
    {
        get
        {
            if (instance == null) return false;
            return instance.busy;
        }
    }

    /// 傘の遷移で、シーンを移動する
    public static void Go(string sceneName)
    {
        if (instance == null)
        {
            // 傘の画像の設定がなければ、遷移なしで移動する
            UmbrellaTransitionSettings settings = UmbrellaTransitionSettings.Load();
            if (settings == null || !settings.HasUmbrella)
            {
                Debug.LogWarning("傘の画像が未設定です。Assets/Resources/UmbrellaTransitionSettings に傘の画像を入れてください。遷移なしで移動します。");
                SceneManager.LoadScene(sceneName);
                return;
            }

            GameObject go = new GameObject("SceneTransition");
            DontDestroyOnLoad(go);
            instance = go.AddComponent<SceneTransition>();
            instance.sweep = UmbrellaSweep.Create(go.transform, settings.Umbrellas);
        }
        instance.Begin(sceneName);
    }

    void Begin(string sceneName)
    {
        if (busy) return;

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError("シーン「" + sceneName + "」が見つかりません。Build Settings の Scene List に追加してください。");
            return;
        }

        busy = true;
        StartCoroutine(Run(sceneName));
    }

    IEnumerator Run(string sceneName)
    {
        Texture2D snapshot = null;
        yield return ScreenSnapshot.Capture(t => snapshot = t);

        Debug.Log("[SceneTransition] 撮った画面: " + snapshot.width + "x" + snapshot.height + " / 現在のシーン: " + SceneManager.GetActiveScene().name);
        sweep.Show(snapshot);

        // 読み込みを、「裏の読み込み」と「切り替え(Awake / Start)」に分けて、かかった時間を測る
        // 遷移中は画面を静止画で覆っているので、滑らかさより速さを優先する(初期値の Low は、1フレームに数msしか読み込まない)
        ThreadPriority previousPriority = Application.backgroundLoadingPriority;
        Application.backgroundLoadingPriority = ThreadPriority.High;

        float started = Time.realtimeSinceStartup;
        AsyncOperation load = SceneManager.LoadSceneAsync(sceneName);
        load.allowSceneActivation = false;
        while (load.progress < 0.9f) yield return null;
        float loaded = Time.realtimeSinceStartup;

        load.allowSceneActivation = true;
        while (!load.isDone) yield return null;
        float activated = Time.realtimeSinceStartup;
        Application.backgroundLoadingPriority = previousPriority;   // 遷移が終わったら、元に戻す
        Debug.Log("[SceneTransition] " + sceneName + " 裏の読み込み: " + ((loaded - started) * 1000f).ToString("F0") + " ms / 切り替え(Awake・Start): " + ((activated - loaded) * 1000f).ToString("F0") + " ms");

        // 次のシーンの Start が動くまで待つ
        yield return null;
        yield return null;

        TransitionSound.PlaySweep();   // 傘が動き出す瞬間に、効果音を鳴らす
        yield return sweep.Play();

        sweep.Hide();
        if (snapshot != null) Destroy(snapshot);
        busy = false;
    }
}
