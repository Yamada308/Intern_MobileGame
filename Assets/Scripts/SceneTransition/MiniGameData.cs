//ミニゲーム1つ分のマスターデータを格納するクラス

using UnityEngine;

[CreateAssetMenu(menuName = "Game/MiniGameData")]
public class MiniGameData : ScriptableObject
{
    public string id;             //ミニゲームのID
    public string displayName;    //ミニゲームの表示名
    [TextArea] public string description; //ミニゲームの説明
    public Sprite thumbnail;      //ミニゲームのサムネイル画像
    public string sceneName;      //ミニゲームのシーン名  
}
