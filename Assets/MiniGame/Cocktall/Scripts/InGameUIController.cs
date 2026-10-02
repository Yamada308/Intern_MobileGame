using UnityEngine;

public class InGameUIController : MonoBehaviour
{

    // インスペクターで使用するキャラクターを登録する
    [SerializeField] public GameObject[] CharacterPrefabs;
    // インスペクターで使用する注文表を登録する
    [SerializeField] public GameObject[] TaskTextPrefabs;

    // キャラクターを生成する初期位置
    private Vector3 spawnCharacterPosition = new Vector3(-7.0f, 1.0f, 0.0f);

    // 注文票を生成する初期位置
    private Vector3 spawnTaskTextPosition = new Vector3(-7.0f, -3.0f, 0.0f);

    // 生成されたオブジェクトとデータの参照を保持
    private GameObject currentTaskText;
    
    // 現在生成されている注文票のインデックス番号
    public int CurrentTaskTextIndex { get; private set; }

    // 現在有効な注文データ
    public TaskData CurrentTaskData { get; private set; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnRandomCharacter();
        SpawnRandomTaskText();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // ランダムなキャラクターを生成する処理
    private void SpawnRandomCharacter()
    {
        // 配列が空でないか確認
        if (CharacterPrefabs != null && CharacterPrefabs.Length > 0)
        {
            // 0 ～ (要素数 - 1) の範囲でランダムなインデックスを取得
            int randomIndex = Random.Range(0, CharacterPrefabs.Length);

            // 指定した位置に生成
            Instantiate(CharacterPrefabs[randomIndex], spawnCharacterPosition, Quaternion.identity);
        }
    }

    // ランダムな注文票を生成する処理
    private void SpawnRandomTaskText()
    {
        // 配列が空でないか確認
        if (TaskTextPrefabs != null && TaskTextPrefabs.Length > 0)
        {
            // 0 ～ (要素数 - 1) の範囲でランダムなインデックスを取得
            int randomIndex = Random.Range(0, TaskTextPrefabs.Length);

            // 決まったランダム値を CurrentTaskTextIndex に保存
            CurrentTaskTextIndex = Random.Range(0, TaskTextPrefabs.Length);

            // 決定した注文票を生成
            currentTaskText = Instantiate(TaskTextPrefabs[CurrentTaskTextIndex], spawnTaskTextPosition, Quaternion.identity);

            // 生成された実体（currentTaskText）から TaskData を取得
            CurrentTaskData = currentTaskText.GetComponent<TaskData>();
        }
    }
}
