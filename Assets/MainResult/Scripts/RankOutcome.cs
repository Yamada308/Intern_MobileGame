// 今回のプレイの評価点とランクを計算して、まとめて持つだけの入れ物
// (RankView と RankReveal が、同じ結果を使うために共有する)
public class RankOutcome
{
    public int Point;
    public string Rank;
    public RankSettings Settings;

    public static RankOutcome Create()
    {
        RankOutcome outcome = new RankOutcome();
        outcome.Settings = RankSettingsLoader.Load();
        outcome.Point = RankEvaluator.CalcPoint(
            GameResult.CorrectCount, GameResult.WrongCount, GameResult.BestCombo, outcome.Settings);
        outcome.Rank = RankEvaluator.GetRank(outcome.Point, outcome.Settings);
        return outcome;
    }
}
