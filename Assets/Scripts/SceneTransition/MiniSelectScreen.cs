//ミニゲーム選択画面のボタンを生成するスクリプト

using UnityEngine;

public class MiniSelectScreen : MonoBehaviour
{
    [Header("参照データ")]
    [SerializeField] MiniGameList list;     //生成するミニゲームのデータ一覧

    [Header("UIコンポーネント配置用")]
    [SerializeField] Transform buttonParent;    //生成したボタンを並べる親オブジェクト
    [SerializeField] MiniGameButton buttonPrefab;   //生成するボタンのPrefab

    void Start()
    {
        foreach (var data in list.games)
        {
            //ボタンを生成して、ボタンにデータとクリック時の処理を設定する
            var button = Instantiate(buttonPrefab, buttonParent);
            button.Setup(data, () => SceneFlow.StartMiniGame(data));
        }
    }
}