using UnityEngine;

public class AudioManager : MonoBehaviour
{
    //どこからでも呼べるように
    public static AudioManager Instance { get; private set; }

    //今なっているBGMを覚えておく変数
    //※止める時、BGMを二重再生しない為
    private AK.Wwise.Event currentBgm;

    //現在BGMがさいせいされているか
    private bool isPlayingBgm;

    [Header("音量(Wwise RTPC)")]
    [SerializeField] private AK.Wwise.RTPC bgmVolumeRtpc;
    [SerializeField] private AK.Wwise.RTPC seVolumeRtpc;

    //BGM,SEで別々の名前で保存
    private const string BgmKey = "BGMVolume";
    private const string SeKey  = "SEVolume";

    //現在の音量
    public float BGMVolume { get; private set; } = 1f;
    public float SEVolume { get; private set; } = 1f;

    //スライダー最小の時の音量
    private const float MinDb = -60f;
    void Awake()
    {
         Debug.Log("AudioManager Awake 実行");   
                          
        //重複防止
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        //シーンをまたいで残す(途切れ防止)
        DontDestroyOnLoad(gameObject);

        //保存されている音量を読み込む
        BGMVolume = PlayerPrefs.GetFloat(BgmKey, 1f);
        SEVolume = PlayerPrefs.GetFloat(SeKey, 1f);
    }

    void Start()
    {
        if(Instance != this)
        {
            return;
        }

        //起動時に保存してあった音量をWwiseに反映
        ApplyBGM();
        ApplySE();
    }

    //BGMの再生
    public void PlayBGM(AK.Wwise.Event newBGM,int fadeMs = 1000)
    {
        //イベントが未設定の場合は何もしない
        if(newBGM == null || !newBGM.IsValid())
        {
            return;
        }

        //同じBGMが再生されているのなら何もしない
        if(isPlayingBgm && currentBgm.Id == newBGM.Id)
        {
            return;
        }

        //前のBGMがあるのなら、フェードアウトしながら止める
        if(isPlayingBgm)
        {
            currentBgm.Stop(gameObject, fadeMs);
        }

        //新しいBGMを再生し、今再生している極として記録
        newBGM.Post(gameObject);
        currentBgm = newBGM;
        isPlayingBgm = true;
    }

    //BGMを止める
    public void StopBGM(int fadeMs = 1000)
    {
        if(!isPlayingBgm)
        {
            return;
        }

        currentBgm.Stop(gameObject, fadeMs);
        isPlayingBgm =false;
    }

    //SEを鳴らす共通の窓口
    public void PlaySE(AK.Wwise.Event se,GameObject source = null)
    {
        if(se == null || !se.IsValid())
        {
            return;
        }

        se.Post(source != null ? source : gameObject);
    }

    public void SetBGMVolume(float linear)
    {
        BGMVolume = linear;
        PlayerPrefs.SetFloat(BgmKey, linear);
        ApplyBGM();
    }

    //SE音量変更
    public void SetSEVolume(float linear)
    {
        SEVolume = linear;
        PlayerPrefs.SetFloat(SeKey, linear);
        ApplySE();
    }

    //現在のBGM音量をWwiseに送る
    private void ApplyBGM()
    {
        //RTPCが未設定なら無効
        if(bgmVolumeRtpc != null && bgmVolumeRtpc.IsValid())
        {
            //全体に反映
            bgmVolumeRtpc.SetGlobalValue(ToDb(BGMVolume));
        }
    }

    private void ApplySE()
    {
        if(seVolumeRtpc != null && seVolumeRtpc.IsValid())
        {
            seVolumeRtpc.SetGlobalValue(ToDb(SEVolume));
        }
    }

    //インスペクターで設定するスライドの値をｄＢに変換 
    private static float ToDb(float linear)
    {
        if(linear <= 0.0001f)
        {
            return -80f; //最小値
        }

        float t = Mathf.Clamp01(linear);

        return Mathf.Lerp(MinDb, 0f, t*t);
    }

}
