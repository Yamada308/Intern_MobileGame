using TMPro;
using UnityEngine;

public class MoneyText : MonoBehaviour
{
    //外部からアクセスできるようにするためのシングルトンインスタンス
    public static MoneyText Instance { get; private set; }


    [SerializeField][Header("所持金額を表示させるテキスト")] private TextMeshProUGUI text;

    void Awake()
    {
        // シングルトンの初期化
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        UpdateMoneyText();
    }


    void OnEnable()
    {
        UpdateMoneyText();
    }



    /// <summary>
    /// 現在の所持金をMoneyManagerを参考に更新する
    /// </summary>
    public void UpdateMoneyText()
    {
        if (text != null && MoneyManager.Instance != null)
        {
            text.text = $"{MoneyManager.Instance.Money:N0}円";

        }

    }
}
