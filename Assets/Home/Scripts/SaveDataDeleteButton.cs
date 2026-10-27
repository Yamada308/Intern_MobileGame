using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


/// <summary>
/// セーブデータ削除ボタン
/// </summary>
[RequireComponent(typeof(Button))]
public class SaveDataDeleteButton : MonoBehaviour
{
    [Header("指定したシーンのみでボタンを押せる")]
    [SerializeField] private string enableSceneName = "TitleScene";

    [Header("押せないシーンでグレーアルトにするか")]
    [SerializeField] private bool hideDisabled = false;

    [Header("削除前の確認パネル")]
    [SerializeField] private GameObject confirmPanel = null;

    [Header("削除後に更新するUI")]
    [SerializeField] private MembershipRankDisplay membershipRankDisplay = null;
    [SerializeField] private MembershipButtonFunction membershipButton = null;

    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OnClickDelete);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        RefreshInteractable();
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if(button != null)
        {
            button.onClick.RemoveListener(OnClickDelete);
        }
    }

    private void OnSceneLoaded(Scene scene,LoadSceneMode mode)
    {
        RefreshInteractable();
    }

    //現在のシーンに応じてボタンの押せる押せないを切り替える
    private void RefreshInteractable()
    {
        bool isEnabledScene = SceneManager.GetActiveScene().name == enableSceneName;

        if(hideDisabled)
        {
            gameObject.SetActive(isEnabledScene);
        }
        else 
        {
            button.interactable = isEnabledScene;
        }
    }

    //ボタンが押されたとき確認パネルを開く処理
    private void OnClickDelete()
    {
        //念のため、押せないシーンでは何もしない
        if(SceneManager.GetActiveScene().name != enableSceneName)
        {
            return;
        }

        if(confirmPanel != null)
        {
            confirmPanel.SetActive(true);
        }
        else
        {
            DeleteSaveData();
        }
    }

   //実際の削除処理
   public void DeleteSaveData()
    {
        if(SceneManager.GetActiveScene().name != enableSceneName)
        {
            return;
        }

        PlayerSaveDataManager.Instance.Clear();
        ItemDataSaveManager.Instance.Clear();
        OutFitSaveStore.Clear();

        if(MoneyText.Instance != null)
        {
            MoneyText.Instance.UpdateMoneyText();
        }

        if(membershipRankDisplay != null)
        {
            membershipRankDisplay.UpdateMembershipRank();
        }

        if(membershipButton != null)
        {
            membershipButton.UpdateMembershipButton();
        }

        if(confirmPanel != null)
        {
            confirmPanel.SetActive(false);
        }

        Debug.Log("セーブデータを削除しました");
    }
}
