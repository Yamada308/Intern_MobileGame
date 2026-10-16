using UnityEngine;
using UnityEngine.InputSystem;

public class DebugKeyboard : MonoBehaviour
{
    [SerializeField]private MembershipRankDisplay membershipRankDisplay = null;
    [SerializeField]private MembershipButtonFunction membershipButton = null;

    void Update()
    {
        // スペースキーが押されたら実行される
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            MoneyManager.Instance.Add(5000000);

            MoneyText.Instance.UpdateMoneyText();

        }

        // タブキーが押されたら
        if (Keyboard.current.tabKey.wasPressedThisFrame)
        {
            MoneyManager.Instance.Spend(500000);

            MoneyText.Instance.UpdateMoneyText();

        }

        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            PlayerSaveDataManager.Instance.Clear();
            ItemDataSaveManager.Instance.Clear();

            MoneyText.Instance.UpdateMoneyText();

            if (membershipRankDisplay != null)
            {
                membershipRankDisplay.UpdateMembershipRank();
            }

            if (membershipButton != null)
            {
                membershipButton.UpdateMembershipButton();
            }
        }

    }


}
