using System;
using UnityEngine;

/// <summary>
/// きらめき(SparkleField)の見た目の設定。何個、どんな大きさ・色で、どれくらいの速さで出すか。
/// </summary>
[Serializable]
public class SparkleStyle
{
    public Sprite[] sprites;                  // 使う画像(複数入れると、ランダムで選ぶ)。空なら、下の星・丸を使う
    public int count = 10;                    // 常に出ている数
    public bool useDot = false;               // ON なら星ではなく、やわらかい丸(画像を指定したときは使わない)
    public float sizeMin = 20f;               // 大きさ(最小)
    public float sizeMax = 50f;               // 大きさ(最大)
    public float lifeMin = 1f;                // 光っている時間(秒、最短)
    public float lifeMax = 2f;                // 光っている時間(秒、最長)
    public float rise = 30f;                  // 上へ昇る速さ(1秒あたり)
    public Color color = Color.white;         // 色(この2色の間で、ランダムに選ぶ)
    public Color colorB = Color.white;
}
