using UnityEngine;

/// <summary>
/// 波の中のゲージの「開始を遅らせる拍の数」を決める部品(計算だけ。画面もゲージも知らない)。
/// 光りきる時刻(開始 + 長さ)どうしが、最低 minGap 拍あくように、後ろのゲージの開始を遅らせる。
/// 上から順に並べたコメントが、上から順に、一定以上の間隔で光りきるようになる。
/// 例: 長さ 4,4,6,6,8,8 / minGap 2 → 光りきるのは 4,6,8,10,12,14 拍目(遅らせる拍は 0,2,2,4,4,6)。
/// </summary>
public static class WaveTiming
{
    /// 最後のゲージが、区切りの終わり(tailMargin 拍手前)でちょうど光りきるように、光りきる時刻を均等にばらして、遅らせる拍の数を返す。
    /// 最初のゲージは、いちばん早く光りきれる時刻(その長さ)で光りきる。そこから最後まで、できるだけ等間隔にならべる。
    /// lengths は短い順に並んでいる前提。光りきる時刻どうしは、最低 minGap 拍あける。
    /// 長さが詰まりすぎて区切りに収まらないときは、収まる範囲でいちばん近い並びを返す(最後が区切りを超えることがある)。
    public static int[] FitToBlock(int[] lengths, int blockBeats, int tailMargin, int minGap)
    {
        int n = lengths.Length;
        int[] offsets = new int[n];
        if (n == 0) return offsets;

        int target = blockBeats - Mathf.Max(0, tailMargin);   // 最後のゲージが光りきる拍
        int gap = Mathf.Max(0, minGap);

        float step = gap;
        if (n > 1)
        {
            step = Mathf.Max(gap, (float)(target - lengths[0]) / (n - 1));
        }

        int previousEnd = 0;
        for (int i = 0; i < n; i++)
        {
            int end = Mathf.RoundToInt(target - (n - 1 - i) * step);
            end = Mathf.Max(end, lengths[i]);
            if (i > 0) end = Mathf.Max(end, previousEnd + gap);
            offsets[i] = end - lengths[i];
            previousEnd = end;
        }
        return offsets;
    }

    /// lengths の順番に、遅らせる拍の数を返す(lengths が短い順に並んでいる前提。minGap が 0 以下なら、全部 0)
    public static int[] StartOffsets(int[] lengths, int minGap)
    {
        int[] offsets = new int[lengths.Length];
        if (minGap <= 0) return offsets;

        int previousEnd = -minGap;   // 最初のゲージは、遅らせない
        for (int i = 0; i < lengths.Length; i++)
        {
            int end = Mathf.Max(lengths[i], previousEnd + minGap);
            offsets[i] = end - lengths[i];
            previousEnd = end;
        }
        return offsets;
    }
}
