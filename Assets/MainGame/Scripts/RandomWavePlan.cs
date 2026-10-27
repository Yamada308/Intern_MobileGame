using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 波ごとに、ゲージの長さ(矢印の本数)を決める担当(標準の決め方)。
/// 標準は 4・6・8 本が 4:4:2 の割合。長さと割合は Inspector の表で変えられる(行を足せば、12 本などの長さも使える)。
/// 1つの波のコメントの数は Wave Size。1つずつ、割合に従ってランダムに選ぶ。
/// </summary>
public class RandomWavePlan : WavePlanBase
{
    [Serializable]
    public class LengthEntry
    {
        public int arrows = 4;      // 矢印の本数
        public float weight = 1f;   // 出やすさ(割合)。0 なら出ない
    }

    [SerializeField] int waveSize = 6;   // 1つの波のコメントの数
    [SerializeField]
    LengthEntry[] entries =
    {
        new LengthEntry { arrows = 4, weight = 4f },
        new LengthEntry { arrows = 6, weight = 4f },
        new LengthEntry { arrows = 8, weight = 2f },
    };

    public override int[] NextWave()
    {
        List<LengthEntry> valid = new List<LengthEntry>();
        float total = 0f;
        if (entries != null)
        {
            for (int i = 0; i < entries.Length; i++)
            {
                if (entries[i] == null || entries[i].arrows < 1 || entries[i].weight <= 0f) continue;
                valid.Add(entries[i]);
                total += entries[i].weight;
            }
        }

        int size = Mathf.Max(1, waveSize);
        int[] wave = new int[size];

        if (valid.Count == 0)
        {
            Debug.LogWarning("RandomWavePlan: 使える長さがありません。4本で出します。", this);
            for (int i = 0; i < size; i++) wave[i] = 4;
            return wave;
        }

        for (int i = 0; i < size; i++)
        {
            wave[i] = Pick(valid, total);
        }
        return wave;
    }

    // 割合に従って、1つ選ぶ
    static int Pick(List<LengthEntry> valid, float total)
    {
        float r = UnityEngine.Random.value * total;
        for (int i = 0; i < valid.Count; i++)
        {
            r -= valid[i].weight;
            if (r <= 0f) return valid[i].arrows;
        }
        return valid[valid.Count - 1].arrows;
    }
}
