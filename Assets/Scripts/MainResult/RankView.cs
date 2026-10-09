using TMPro;
using UnityEngine;

// 表示だけ担当: 評価点・ランク・ランク別コメント・ランク別の色を出す
public class RankView : MonoBehaviour
{
    [SerializeField] TMP_Text pointText;
    [SerializeField] TMP_Text rankText;
    [SerializeField] TMP_Text commentText;
    [SerializeField] RankThemeView themeView;
    [SerializeField] string pointFormat = "評価点 {0}";
    [SerializeField] string rankFormat = "{0}";

    void Start()
    {
        RankSettings settings = RankSettingsLoader.Load();
        int point = RankEvaluator.CalcPoint(
            GameResult.CorrectCount, GameResult.WrongCount, GameResult.BestCombo, settings);
        string rank = RankEvaluator.GetRank(point, settings);

        if (pointText != null)
        {
            pointText.text = pointFormat.Replace("{0}", point.ToString());
        }
        if (rankText != null)
        {
            rankText.text = rankFormat.Replace("{0}", rank);
        }
        if (commentText != null)
        {
            commentText.text = RankCommentPicker.Pick(rank, settings);
        }
        if (themeView != null)
        {
            themeView.Apply(rank, settings);
        }
    }
}
