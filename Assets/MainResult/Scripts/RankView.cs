using TMPro;
using UnityEngine;

// 表示だけ担当: 詳細画面の評価点・ランク・ランク別コメント・ランク別の色を出す
// (ランクを回して発表する演出は RankReveal の担当。ここは、発表のあとに見える詳細画面側)
// ランクごとのきらめきなどの演出は RankEffect の担当(つなぐと、ランクを渡して始めさせる)
public class RankView : MonoBehaviour
{
    [SerializeField] TMP_Text pointText;
    [SerializeField] TMP_Text rankText;          // 任意。ランクを文字で見せるなら
    [SerializeField] RankFace rankFace;          // 任意。ランクを画像で見せるなら(回さず、そのまま表示)
    [SerializeField] TMP_Text commentText;
    [SerializeField] RankThemeView themeView;
    [SerializeField] RankEffect effect;          // 任意。ランクごとの演出(きらめき・ゆれ)
    [SerializeField] bool playEffectAtStart = true;   // OFF にすると、演出は PlayEffect() を呼ばれたときに始まる(ResultSequence が呼ぶ)
    RankOutcome current;
    bool hasOutcome;

    [SerializeField] string pointFormat = "評価点 {0}";
    [SerializeField] string rankFormat = "{0}";

    void Start()
    {
        RankOutcome outcome = RankOutcome.Create();
        current = outcome;
        hasOutcome = true;

        if (pointText != null)
        {
            pointText.text = pointFormat.Replace("{0}", outcome.Point.ToString());
        }
        if (rankText != null)
        {
            rankText.text = rankFormat.Replace("{0}", outcome.Rank);
        }
        if (rankFace != null)
        {
            rankFace.Show(outcome.Rank);
        }
        if (commentText != null)
        {
            commentText.text = RankCommentPicker.Pick(outcome.Rank, outcome.Settings);
        }
        if (themeView != null)
        {
            themeView.Apply(outcome.Rank, outcome.Settings);
        }
        if (effect != null && playEffectAtStart)
        {
            effect.Play(outcome.Rank);
        }
    }

    /// ランクごとの演出(揺れ・光る輪など)を始める(スタンプが着地した瞬間に呼ぶ)
    public void PlayEffect()
    {
        if (effect == null || !hasOutcome) return;
        effect.Play(current.Rank);
    }
}
