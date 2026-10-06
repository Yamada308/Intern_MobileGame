//ミニゲーム終了処理

public static class MiniGameFinisher
{
    //ミニゲーム終了処理して、結果画面に遷移する
    public static void Finish(int score,bool cleared)
    {
        //ミニゲームのIDを取得する
        //今選択中のミニゲームがnullの場合は、デバッグ用に"debug"を返す
        string id = GameSession.SelectedMiniGame != null
            ? GameSession.SelectedMiniGame.id : "debug";

        //ミニゲームの結果を保存する
        GameSession.LastMiniResult = new MiniGameResult
        {
            gameId = id,        //ミニゲームのID
            score = score,      //スコア
            cleared = cleared   //クリアしたかどうか
        };

        //結果画面に遷移する
        SceneFlow.LoadScene(SceneId.MiniResultScene);
    }
}