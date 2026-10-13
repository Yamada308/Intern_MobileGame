using System;
using UnityEngine;

/// <summary>
/// コメントのタグを判定する担当の「入口」。
/// 判定の方法(キーワード・AI)はこれを継承して別スクリプトにする。
/// 結果はコールバックで返す(AI判定のように時間がかかる方法でも同じ形で使える)。
/// </summary>
public abstract class CommentClassifier : MonoBehaviour
{
    /// text のタグを判定し、結果を onResult で返す。判定できなければ null を渡す
    public abstract void Classify(string text, Action<string> onResult);
}
