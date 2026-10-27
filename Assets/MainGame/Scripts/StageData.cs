using System;

/// <summary>ステージ1つ分の設定(stages.json の1件)</summary>
[Serializable]
public class StageEntry
{
    public string id;               // ステージID(重複しない名前)
    public string name;             // 表示名
    public float duration = 60f;    // 制限時間(秒)
    public string songId = "";      // 流す曲のID(SongCatalog に登録した曲。空なら、SongStarter の標準の曲)
    public float commentSpeed = 1f; // コメントの流れる速さの倍率(1 = ふつう、2 = 2倍)
    public float trollRate = 0.2f;  // 悪いコメント(troll)の割合(0〜1)
    public int correctPoint = 100;  // 正解の点数
    public int wrongPoint = -50;    // 不正解の点数(マイナスでも、プラスで書いてもよい。必ず減点になる)

    // 失敗して難易度が最大まで上がったときの、上乗せ分
    public float maxExtraSpeed = 1f;    // 速さの倍率が +1(= 2倍)まで上がる
    public float maxExtraTroll = 0.2f;  // troll の割合が +0.2 まで上がる
}

/// <summary>stages.json 全体</summary>
[Serializable]
public class StageList
{
    public StageEntry[] stages = new StageEntry[0];
}
