using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// スーパーチャットの4つのランプを、ゲージに合わせて左から順に点灯する担当(ChatRow の Prefab に付ける)。
/// ゲージの長さが 4・6・8 のどれでも、最後のランプが「満タンになる時刻」に点く。
/// タップのルールは知らない。タップ可能なスパチャになったときだけ、ランプを見せる(通常のコメントでは隠れている)。
/// 使い方: Lamp Root(ランプをまとめた親。Prefab では最初から OFF にしておく)と、ランプの Image を左から順に入れる。
/// </summary>
public class SuperChatLamps : MonoBehaviour
{
    [Header("つなぐもの")]
    [SerializeField] SuperChatRow row;           // 空なら、同じオブジェクトから探す
    [SerializeField] BeatGauge gauge;            // 空なら、子から探す
    [SerializeField] GameObject lampRoot;        // ランプをまとめた親(タップできるスパチャのときだけ表示)
    [SerializeField] Image[] lamps;              // 左から順に

    [Header("見た目")]
    [SerializeField] Color litColor = new Color(1f, 0.92f, 0.2f, 1f);
    [SerializeField] Color offColor = new Color(0.2f, 0.05f, 0.1f, 0.8f);
    [SerializeField] Sprite litSprite;           // 任意。点灯用の絵(空なら、色だけ変える)
    [SerializeField] Sprite offSprite;           // 任意。消灯用の絵

    void Awake()
    {
        if (row == null) row = GetComponent<SuperChatRow>();
        if (gauge == null) gauge = GetComponentInChildren<BeatGauge>(true);
        Paint(0);
    }

    void OnEnable()
    {
        if (row != null) row.Activated += Show;
        if (gauge != null)
        {
            gauge.Started += OnStarted;
            gauge.ArrowLit += OnArrowLit;
        }
    }

    void OnDisable()
    {
        if (row != null) row.Activated -= Show;
        if (gauge != null)
        {
            gauge.Started -= OnStarted;
            gauge.ArrowLit -= OnArrowLit;
        }
    }

    void Show()
    {
        if (lampRoot != null) lampRoot.SetActive(true);
        Paint(0);
    }

    void OnStarted(int length)
    {
        Paint(0);
    }

    void OnArrowLit(int litCount)
    {
        if (gauge == null || lamps == null || lamps.Length == 0) return;

        int length = Mathf.Max(1, gauge.Length);
        int lit = (litCount * lamps.Length) / length;
        if (litCount >= length) lit = lamps.Length;   // 満タンのとき、全部点く
        Paint(lit);
    }

    // 左から lit 個を点灯、残りを消灯にする
    void Paint(int lit)
    {
        if (lamps == null) return;

        for (int i = 0; i < lamps.Length; i++)
        {
            if (lamps[i] == null) continue;

            if (i < lit)
            {
                lamps[i].color = litColor;
                if (litSprite != null) lamps[i].sprite = litSprite;
            }
            else
            {
                lamps[i].color = offColor;
                if (offSprite != null) lamps[i].sprite = offSprite;
            }
        }
    }
}
