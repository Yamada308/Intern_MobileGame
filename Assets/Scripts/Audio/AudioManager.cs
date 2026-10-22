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

}
