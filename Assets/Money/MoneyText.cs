using TMPro;
using UnityEngine;

public class MoneyText : MonoBehaviour
{
    [SerializeField] TextMeshPro text;

    void OnEnable()
    {
        MoneyManager.Instance.OnMoneyChanged += Refresh;
        Refresh(MoneyManager.Instance.Money);
    }

    private void OnDisable()
    {
        if (MoneyManager.Instance != null)
        {
            MoneyManager.Instance.OnMoneyChanged -= Refresh;
        }
    }

    void Refresh(int money) => text.text = $"{money:N0} ‰~ ";

}
