using UnityEngine;

/// <summary>
/// ポーズ画面(暗くする背景・メニュー)を、一時停止の間だけ出す担当(ゲームのシーンに置く)。
/// 何を押したら何が起きるか(やり直し・ホーム)は知らない(PauseMenuActions の仕事)。
/// 使い方: Panel に、画面全体を覆う親(暗くする Image と、メニューを子に持つ。いちばん手前に置く)を入れる。
/// </summary>
public class PausePanelView : MonoBehaviour
{
    [SerializeField] PauseController pause;
    [SerializeField] GameObject panel;

    void OnEnable()
    {
        if (pause == null) return;
        pause.Paused += Show;
        pause.Resuming += Hide;
        pause.Resumed += Hide;
    }

    void OnDisable()
    {
        if (pause == null) return;
        pause.Paused -= Show;
        pause.Resuming -= Hide;
        pause.Resumed -= Hide;
    }

    void Start()
    {
        if (panel == null) return;
        panel.SetActive(pause != null && pause.IsPaused);   // 始まりは、閉じておく
    }

    void Show()
    {
        if (panel != null) panel.SetActive(true);
    }

    void Hide()
    {
        if (panel != null) panel.SetActive(false);
    }
}
