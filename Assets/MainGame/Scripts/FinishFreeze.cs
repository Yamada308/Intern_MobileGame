using UnityEngine;

/// <summary>
/// 時間切れの瞬間に、ゲームの時間を止める担当(ゲームのシーンに置く)。
/// 止まるもの: コメントが流れる・視聴者数が増減する(ゲームの時間で動くもの)。
/// 止まらないもの: 「配信終了!」のスタンプ・画面の揺れ・傘の遷移・数字のカウントアップ(止まらない時間で動くもの)。
/// 何を出すか・いつシーンを移るかは知らない(FinishBanner と SceneChanger の仕事)。
/// シーンを抜けるときは、必ず時間を元に戻す(止まったまま次のシーンへ行かないため)。
/// </summary>
public class FinishFreeze : MonoBehaviour
{
    [Header("つなぐもの")]
    [SerializeField] GameTimeLimit timeLimit;

    bool frozen;

    void OnEnable()
    {
        timeLimit.Finished += Freeze;
    }

    void OnDisable()
    {
        timeLimit.Finished -= Freeze;
        Release();
    }

    /// ゲームの時間を止める(ボタンで途中終了するときは、直接呼んでもよい)
    public void Freeze()
    {
        if (frozen) return;
        frozen = true;
        Time.timeScale = 0f;
    }

    // 止めていたときだけ、元に戻す
    void Release()
    {
        if (!frozen) return;
        frozen = false;
        Time.timeScale = 1f;
    }
}
