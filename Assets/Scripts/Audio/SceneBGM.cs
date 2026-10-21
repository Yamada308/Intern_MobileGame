using UnityEngine;

/// <summary>
///　格シーン二からのGamObjectを作って付ける
///　そのシーンで再生したいBGMをインスペクターで選ぶ
/// </summary>
public class SceneBGM : MonoBehaviour
{
    //このシーンのBGM
    public AK.Wwise.Event BGM;

    void Start()
    {
        //シーン開始時に　AudioManagerへBGMを渡す
        ////前のシーンと同じ極ならManager側で無視されて継続再生
        AudioManager.Instance.PlayBGM(BGM);
        
    }
}
