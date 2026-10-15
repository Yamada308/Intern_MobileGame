using UnityEngine;
using UnityEngine.InputSystem;

public class DebugKeyboard : MonoBehaviour
{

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
            MoneyManager.Instance.Clear();
            ItemDataSaveManager.Instance.Clear();

            MoneyText.Instance.UpdateMoneyText();


        }

    }


}
