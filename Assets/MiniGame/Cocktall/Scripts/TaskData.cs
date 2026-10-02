using UnityEngine;

public class TaskData : MonoBehaviour
{
    [Header("カクテルの目標ステータス")]
    [SerializeField][Header("甘さ")] private int requestSweetness = 0;  // 甘さ
    [SerializeField][Header("刺激")] private int requestStimulation = 0; // 刺激
    [SerializeField][Header("爽やかさ")] private int requestRefreshness = 0; // 爽やかさ
    

    // 外部のスクリプト（判定処理など）から数値を参照するためのプロパティ
    // 外部から甘さ読み込み用
    public int RequestSweetness => requestSweetness;
    // 外部から刺激読み込み用
    public int RequestStimulation => requestStimulation;
    // 外部から爽やかさ読み込み用
    public int RequestRefreshness => requestRefreshness;
    
}
