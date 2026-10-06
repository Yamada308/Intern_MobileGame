using UnityEngine;

public class SelectScreen : MonoBehaviour
{
    //メインゲームとミニゲームの選択画面
    //SceneFlowクラスを介してシーン遷移を行う
    public void OnMainGame() => SceneFlow.LoadScene(SceneId.MainGameScene);

    //ミニゲーム選択画面に遷移する
    public void OnMiniGameSelect() => SceneFlow.LoadScene(SceneId.MiniGameSelectScene);
}
