using UnityEngine;

/// <summary>
/// ボタンの OnClick から呼んで、傘の遷移でシーンを移る担当。どの画面でも使える。
/// Fade には頼らないので、Fade のプレハブがないシーンでも動く。
/// 遷移中の連打は無視する。いつ呼ぶか・どの見た目のボタンかは知らない。
/// </summary>
public class UmbrellaSceneChanger : MonoBehaviour
{
    /// 指定したシーンへ、傘の遷移で移る(OnClick の引数に、シーン名を入れる)
    public void Go(string sceneName)
    {
        if (SceneTransition.IsBusy) return;
        SceneTransition.Go(sceneName);
    }
}
