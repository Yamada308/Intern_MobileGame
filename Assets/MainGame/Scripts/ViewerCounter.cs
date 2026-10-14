using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>
/// 視聴者数の担当。時間で増減し、表示を更新する。
/// コメントの量などは知らない(他のスクリプトが Viewers を読んで使う)。
/// </summary>
public class ViewerCounter : MonoBehaviour
{
    [SerializeField] TMP_Text viewerText;                          // 視聴者数の表示枠
    [SerializeField] int viewers = 1234;                           // 開始人数
    [SerializeField] Vector2Int viewerRange = new Vector2Int(50, 20000); // 下限・上限
    [SerializeField] float tick = 1f;                              // 何秒ごとに更新するか
    [SerializeField, Range(0f, 0.2f)] float drift = 0.03f;         // 1回あたりの揺れ幅(割合)
    [SerializeField, Range(-0.1f, 0.1f)] float trend = 0f;         // 上昇率(+で増えやすい / -で減りやすい)

    int peak;   // このゲーム中の最高同時接続数

    /// 現在の視聴者数
    public int Viewers
    {
        get { return viewers; }
    }

    /// このゲーム中の最高同時接続数
    public int Peak
    {
        get { return peak; }
    }

    void Start()
    {
        peak = viewers;
        Refresh();
        StartCoroutine(Loop());
    }

    /// ゲームの出来事から視聴者数を増減させる(例: AddViewers(500) / AddViewers(-300))
    public void AddViewers(int delta)
    {
        viewers = Mathf.Clamp(viewers + delta, viewerRange.x, viewerRange.y);
        if (viewers > peak) peak = viewers;
        Refresh();
    }

    /// 上昇率を変える。例: SetTrend(0.02f)=増加傾向 / SetTrend(0)=ニュートラル
    public void SetTrend(float value)
    {
        trend = Mathf.Clamp(value, -0.1f, 0.1f);
    }

    IEnumerator Loop()
    {
        while (true)
        {
            yield return new WaitForSeconds(tick);
            // 現在の人数に比例して増減(±drift)に、上昇率を足す
            float rate = Random.Range(-drift, drift) + trend;
            int delta = Mathf.RoundToInt(viewers * rate);
            if (delta == 0)
            {
                delta = 1;
                if (Random.value < 0.5f) delta = -1;
            }
            AddViewers(delta);
        }
    }

    void Refresh()
    {
        if (viewerText) viewerText.text = "視聴者 " + viewers.ToString("N0") + "人";
    }
}
