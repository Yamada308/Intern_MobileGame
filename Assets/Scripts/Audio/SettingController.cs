using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SettingController : MonoBehaviour
{
    public static SettingController Instance { get; private set; }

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

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
        }

        //シングルトンインスタンスを設定
        Instance = this;

    }

    private void Start()
    {
        var audio = AudioManager.Instance;

        if(audio != null)
        {
            //スライダーを今の音量の位置に合わせる
            BGMSlider.SetValueWithoutNotify(Mathf.Lerp(BGMSlider.minValue,BGMSlider.maxValue,audio.BGMVolume));
            SESlider.SetValueWithoutNotify(Mathf.Lerp(SESlider.minValue,SESlider.maxValue,audio.SEVolume));
        }

        //スライダーを動かすたびにAudiomanagerに音量を渡す
        BGMSlider.onValueChanged.AddListener(v =>
        {
            if (AudioManager.Instance != null)
            {
                float normalized = Mathf.InverseLerp(BGMSlider.minValue, BGMSlider.maxValue, v);
                AudioManager.Instance.SetBGMVolume(normalized);
            }
        });

        SESlider.onValueChanged.AddListener(v =>
        {
            if (AudioManager.Instance != null)
            {
                float normalized = Mathf.InverseLerp(SESlider.minValue,SESlider.maxValue, v);
                AudioManager.Instance.SetSEVolume(normalized);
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
