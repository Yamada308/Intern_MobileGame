public struct MiniGameResult
{
    public string gameId;
    public int score;
    public bool cleared;
}

public static class GameSession
{
    public static MiniGameData SelectedMiniGame;
    public static MiniGameResult LastMiniResult;
}