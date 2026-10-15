using UnityEngine;

// 計算だけ担当
// 評価点 = 正解率 x accuracyWeight + コンボ率 x comboWeight
public static class RankEvaluator
{
    public static int CalcPoint(int correct, int wrong, int bestCombo, RankSettings settings)
    {
        int total = correct + wrong;
        if (total <= 0)
        {
            return 0;
        }

        float accuracy = (float)correct / total;
        float comboRate = (float)bestCombo / total;
        if (comboRate > 1f)
        {
            comboRate = 1f;
        }

        float point = accuracy * settings.accuracyWeight + comboRate * settings.comboWeight;
        return Mathf.RoundToInt(point);
    }

    public static string GetRank(int point, RankSettings settings)
    {
        if (point >= settings.sRank)
        {
            return "S";
        }
        if (point >= settings.aRank)
        {
            return "A";
        }
        if (point >= settings.bRank)
        {
            return "B";
        }
        return "C";
    }
}
