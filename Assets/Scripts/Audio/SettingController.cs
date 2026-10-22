using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SettingController : MonoBehaviour
{
    [Header("パネル")]
    //設定ウィンドウ全体と閉開オブジェクト
    [SerializeField] private GameObject settingsPanel;

    [Header("音量設定")]
    //BGM
    [SerializeField] private Slider BGMSlider;
    //SE
    [SerializeField] private Slider SESlider;

    [Header("タイトル画面へ")]
    //戻り先のシーン名を記入
    [SerializeField] private string titleSceneName = "TitleScene";

    private void Start()
    {
        var audio = AudioManager.Instance;

        if(audio != null)
        {
            //スライダーを今の音量の位置に合わせる
            BGMSlider.SetValueWithoutNotify(audio.BGMVolume);
            SESlider.SetValueWithoutNotify(audio.SEVolume);
        }

        //スライダーを動かすたびにAudiomanagerに音量を渡す
        BGMSlider.onValueChanged.AddListener(v =>
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetBGMVolume(v);
            }
        });

        SESlider.onValueChanged.AddListener(v =>
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetSEVolume(v);
            }
        });

        //初めは閉じておく
        settingsPanel.SetActive(false);
    }
    public void Open()
    {
        settingsPanel.SetActive(true);
    }

    public void Close()
    {
        settingsPanel.SetActive(false);

        PlayerPrefs.Save();
    }

    public void BackToTitle()
    {
        PlayerPrefs.Save();

        SceneManager.LoadScene(titleSceneName);
    }

}
