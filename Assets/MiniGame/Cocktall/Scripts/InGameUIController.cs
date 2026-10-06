using UnityEngine;

public class InGameUIController : MonoBehaviour
{

    // インスペクターで使用するキャラクターを登録する
    [SerializeField][Header("ランダムで出てくるキャラクターのリスト")] public GameObject[] characterPrefabs;
    // インスペクターで使用する注文表を登録する
    [SerializeField][Header("ランダムで出てくる注文票のリスト")] public GameObject[] taskTextPrefabs;

    // キャラクターを生成する初期位置
    private Vector3 spawnCharacterPosition = new Vector3(-7.0f, 1.0f, 0.0f);

    // 注文票を生成する初期位置
    private Vector3 spawnTaskTextPosition = new Vector3(-7.0f, -3.0f, 0.0f);

    // 生成されたキャラクターの情報を保持
    private GameObject currentCharacterPrefabs;

    // 生成されたオブジェクトとデータの参照を保持
    private GameObject currentTaskText;

    // 現在生成されているキャラクターのインデックス番号 (0で初期化すると一つ目になってしまうため-1で初期化する)
    public int currentCharacterIndex { get; private set; } = -1;

    // 現在生成されている注文票のインデックス番号 (0で初期化すると一つ目になってしまうため-1で初期化する)
    public int currentTaskTextIndex { get; private set; } = -1;

    // 次に生成するキャラクターのインデックス番号 (0で初期化すると一つ目になってしまうため-1で初期化する)
    public int nextCharacterIndex { get; private set; } = -1;

    // 次に生成する注文票のインデックス番号 (0で初期化すると一つ目になってしまうため-1で初期化する)
    public int nextTaskTextIndex { get; private set; } = -1;

    // 現在有効な注文データ
    public TaskData currentTaskData { get; private set; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // ランダムなキャラクターを生成
        SpawnRandomCharacter();
        // ランダムな注文票を生成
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
        if (characterPrefabs != null && characterPrefabs.Length > 0)
        {
            do
            {
                // 0 ～ (要素数 - 1) の範囲でランダムなインデックスを取得
                nextCharacterIndex = Random.Range(0, characterPrefabs.Length);


            } while (nextCharacterIndex == currentCharacterIndex); // 直前のキャラクターと同じインデックスが出た場合は再度ランダム値を取得する

            // 決まったランダム値を currentCharacterIndex に保存
            currentCharacterIndex = nextCharacterIndex;

            // 現在表示中のキャラクターを削除
            if (currentCharacterPrefabs != null)
            {
                Destroy(currentCharacterPrefabs);
            }

            // 指定した位置に生成
            currentCharacterPrefabs = Instantiate(characterPrefabs[currentCharacterIndex], spawnCharacterPosition, Quaternion.identity);
        }
    }

    // ランダムな注文票を生成する処理
    private void SpawnRandomTaskText()
    {
        // 配列が空でないか確認
        if (taskTextPrefabs != null && taskTextPrefabs.Length > 0)
        {
            do
            {
                // 決まったランダム値を CurrentTaskTextIndex に保存
                nextTaskTextIndex = Random.Range(0, taskTextPrefabs.Length);

            } while (nextTaskTextIndex == currentTaskTextIndex);

            currentTaskTextIndex = nextTaskTextIndex;

            // 現在表示中の注文票を削除
            if (currentTaskText != null)
            {
                Destroy(currentTaskText);
            }

            // 決定した注文票を生成
            currentTaskText = Instantiate(taskTextPrefabs[currentTaskTextIndex], spawnTaskTextPosition, Quaternion.identity);

            // 生成された実体（currentTaskText）から TaskData を取得
            currentTaskData = currentTaskText.GetComponent<TaskData>();
        }
    }

    // 注文票とキャラクターを変える処理
    public void ChangeTaskAndCharacter()
    {
           

        // ランダムなキャラクターを生成
        SpawnRandomCharacter();
        // ランダムな注文票を生成
        SpawnRandomTaskText();


    }

}
