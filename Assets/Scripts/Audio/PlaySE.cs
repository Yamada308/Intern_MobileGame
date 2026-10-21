using UnityEngine;

/// <summary>
/// SEを鳴らしたいオブジェクトに付ける
/// </summary>

public class PlaySE : MonoBehaviour
{
    //このボタン固有のSE
    public AK.Wwise.Event clickSE;

    //ボタンのOnClickに登録して呼ぶ
    public void OnClick()
    {
        AudioManager.Instance.PlaySE(clickSE);
    }
}
