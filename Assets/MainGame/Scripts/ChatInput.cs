using TMPro;
using UnityEngine;

/// <summary>
/// プレイヤーの入力担当。コメント送信と、スパチャの金額ボタン。
/// ボタンの OnClick からこのスクリプトの関数を呼ぶ。
/// 送った文章は、判定担当(Classifier)に渡してタグを判定し、雰囲気(Mood)を一時的に変える。
/// </summary>
public class ChatInput : MonoBehaviour
{
    [Header("つなぐもの")]
    [SerializeField] ChatView view;                // チャット欄の表示
    [SerializeField] SuperChatManager superChats;  // スパチャ
    [SerializeField] TMP_InputField input;         // 入力欄
    [SerializeField] GameObject superPanel;        // エディタでは表示のままでOK(再生時に閉じる)

    [Header("雰囲気への反映(任意)")]
    [SerializeField] CommentClassifier classifier; // 未登録なら判定しない
    [SerializeField] MoodController mood;
    [SerializeField] float moodSeconds = 8f;       // 雰囲気を変える秒数

    [Header("設定")]
    [SerializeField] string playerName = "あなた"; // 自分の名前

    void Start()
    {
        if (superPanel) superPanel.SetActive(false); // 再生時に閉じる
    }

    /// 送信ボタンから呼ぶ
    public void OnSendButton()
    {
        string s = input.text.Trim(); // 前後の空白を除去
        if (s.Length == 0) return;    // 空文字なら何もしない
        view.AddMessage(playerName, s);
        ReflectMood(s);
        input.text = "";
        input.ActivateInputField();
    }

    /// スパチャパネルの開閉ボタンから呼ぶ
    public void ToggleSuperPanel()
    {
        superPanel.SetActive(!superPanel.activeSelf);
    }

    /// 金額ボタン(OnClickの引数に 100 / 500 などを入れる)
    public void SendSuper(int yen)
    {
        string s = input.text.Trim();
        superChats.Post(playerName, yen, s);
        if (s.Length > 0) ReflectMood(s);
        input.text = "";
        superPanel.SetActive(false);
    }

    // 送った文章を判定して、雰囲気を一時的に変える
    void ReflectMood(string text)
    {
        if (classifier == null || mood == null) return;
        classifier.Classify(text, OnClassified);
    }

    void OnClassified(string tag)
    {
        if (tag == null) return; // 判定できなければ何もしない
        mood.Override(tag, moodSeconds);
    }
}