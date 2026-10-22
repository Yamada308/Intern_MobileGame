using UnityEngine;
using UnityEngine.UI;

public class MembershipButtonFunction : MonoBehaviour
{
    [SerializeField][Header("機能をオンオフさせるブロンズメンバーシップボタン")] private GameObject bronzeButton;
    [SerializeField][Header("機能をオンオフさせるシルバーメンバーシップボタン")] private GameObject silverButton;
    [SerializeField][Header("機能をオンオフさせるゴールドメンバーシップボタン")] private GameObject goldButton;


    private MembershipRankType currentRankType;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateMembershipButton();
    }

    // Update is called once per frame
    public void UpdateMembershipButton()
    {
        currentRankType = MembershipRankManager.Instance.CurrentMembershipRank;

        switch (currentRankType)
        {
            case MembershipRankType.NotRank:
                // ブロンズボタンを有効化する
                Button btn = bronzeButton.GetComponent<Button>();
                if (btn != null)
                {
                    btn.interactable = true;
                }

                // それ以外の二つは反応しなくする
                btn = silverButton.GetComponent<Button>();
                if (btn != null)
                {
                    // ボタンのカラー設定を取得
                    ColorBlock colors = btn.colors;

                    // 無効時の色をグレーに設定する
                    colors.disabledColor = Color.gray4;

                    // 変更したカラー設定をボタンに戻す
                    btn.colors = colors;

                    btn.interactable = false;
                }
                btn = goldButton.GetComponent<Button>();
                if (btn != null)
                {
                    // ボタンのカラー設定を取得
                    ColorBlock colors = btn.colors;

                    // 無効時の色をグレーに設定する
                    colors.disabledColor = Color.gray4;

                    // 変更したカラー設定をボタンに戻す
                    btn.colors = colors;

                    btn.interactable = false;
                }
                break;

            case MembershipRankType.BronzeRank:
                // ブロンズボタンを無効化する
                btn = bronzeButton.GetComponent<Button>();
                if (btn != null)
                {
                    // ボタンのカラー設定を取得
                    ColorBlock colors = btn.colors;

                    // 無効時の色を白に設定する
                    colors.disabledColor = Color.white;

                    // 変更したカラー設定をボタンに戻す
                    btn.colors = colors;

                    btn.interactable = false;
                }

                // シルバーが反応するようにする
                btn = silverButton.GetComponent<Button>();
                if (btn != null)
                {
                    btn.interactable = true;
                }

                // ゴールドは反応させない
                btn = goldButton.GetComponent<Button>();
                if (btn != null)
                {
                    // ボタンのカラー設定を取得
                    ColorBlock colors = btn.colors;

                    // 無効時の色をグレーに設定する
                    colors.disabledColor = Color.gray4;

                    // 変更したカラー設定をボタンに戻す
                    btn.colors = colors;

                    btn.interactable = false;
                }
                break;

            case MembershipRankType.SilverRank:
                // ゴールド以外の二つをを無効化する
                btn = bronzeButton.GetComponent<Button>();
                if (btn != null)
                {
                    // ボタンのカラー設定を取得
                    ColorBlock colors = btn.colors;

                    // 無効時の色を白に設定する
                    colors.disabledColor = Color.white;

                    // 変更したカラー設定をボタンに戻す
                    btn.colors = colors;

                    btn.interactable = false;
                }
                btn = silverButton.GetComponent<Button>();
                if (btn != null)
                {
                    // ボタンのカラー設定を取得
                    ColorBlock colors = btn.colors;

                    // 無効時の色を白に設定する
                    colors.disabledColor = Color.white;

                    // 変更したカラー設定をボタンに戻す
                    btn.colors = colors;

                    btn.interactable = false;
                }
                btn = goldButton.GetComponent<Button>();

                // ゴールドボタンを有効にする
                btn = goldButton.GetComponent<Button>();
                if (btn != null)
                {
                    btn.interactable = true;
                }
                break;

            case MembershipRankType.GoldRank:
                // すべてのボタンを無効化する
                btn = bronzeButton.GetComponent<Button>();
                if (btn != null)
                {
                    // ボタンのカラー設定を取得
                    ColorBlock colors = btn.colors;

                    // 無効時の色を白に設定する
                    colors.disabledColor = Color.white;

                    // 変更したカラー設定をボタンに戻す
                    btn.colors = colors;
                    btn.interactable = false;
                }
                btn = silverButton.GetComponent<Button>();
                if (btn != null)
                {
                    // ボタンのカラー設定を取得
                    ColorBlock colors = btn.colors;

                    // 無効時の色を白に設定する
                    colors.disabledColor = Color.white;

                    // 変更したカラー設定をボタンに戻す
                    btn.colors = colors;

                    btn.interactable = false;
                }
                btn = goldButton.GetComponent<Button>();
                if (btn != null)
                {
                    // ボタンのカラー設定を取得
                    ColorBlock colors = btn.colors;

                    // 無効時の色を白に設定する
                    colors.disabledColor = Color.white;

                    // 変更したカラー設定をボタンに戻す
                    btn.colors = colors;

                    btn.interactable = false;
                }
                break;
        }


    }


}
