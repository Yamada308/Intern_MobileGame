using UnityEngine;

/// <summary>
/// 「次の波(6〜7個のまとまり)に、どんな長さのゲージを出すか」を決める担当の、共通の土台。
/// WaveController は、これの中身を知らない。ランダム(RandomWavePlan)から、ステージの設定や手で書いたデータに
/// 差し替えるときは、これを継承した部品を作って、WaveController に付け替える。
/// </summary>
public abstract class WavePlanBase : MonoBehaviour
{
    /// 次の波の、ゲージの長さ(拍の数)の一覧。この数だけ、コメントが出る
    public abstract int[] NextWave();
}
