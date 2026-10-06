using UnityEngine;
using UnityEngine.SceneManagement;

// SceneId
//固定シーンのIDを定義する列挙型
public enum SceneId
{
    TitleScene,                 //タイトル
    SelectScene,                //選択
    MainGameScene,              //メインゲーム
    MainResultScene,            //メインゲーム結果
    MiniGameSelectScene,        //ミニゲーム選択
    MiniResultScene             //ミニゲーム結果
}

public static class SceneFlow
{
    //固定の画面へ移動
    public static void LoadScene(SceneId sceneId)
    {
        //enumの値をintに変換してシーンをロードする
        //シーン名が違う場合は、SceneIdの値をシーン名に変換する処理を追加する必要があります
        SceneManager.LoadScene(sceneId.ToString());
    }

    //ミニゲームのデータを渡してシーンをロードする
    public static void StartMiniGame(MiniGameData data)
    {
        //遷移後のシーンでどのミニゲームが選ばれたかをロード後参照できるように
        //GameSessionクラスのSelectedMiniGameにデータを格納する
        GameSession.SelectedMiniGame = data;

        //シーンロード
        SceneManager.LoadScene(data.sceneName);
    }
}