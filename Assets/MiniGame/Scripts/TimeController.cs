using System.Collections;
using UnityEngine;

public class TimeController : MonoBehaviour
{
    // どこからでも TimeController.Instance でアクセスできるようにする
    public static TimeController Instance { get; private set; }

    // ゲーム停止中フラグ
    public static bool isGameStopped { get; private set; } = false; 

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject); // 重複生成を防ぐ
        }
    }

    // 指定した秒数だけゲームを停止させる関数
    public void StopGameForSeconds(float seconds)
    {
        // 時間を止める処理
        StartCoroutine(FreezeGameRoutine(seconds));
    }

    // コルーチンで時間を止める
    private IEnumerator FreezeGameRoutine(float seconds)
    {
        isGameStopped = true;
        // ゲームの時間を強制停止
        Time.timeScale = 0f;
        // 指定した時間待機(リアルタイム秒数)
        yield return new WaitForSecondsRealtime(seconds);
        // ゲームの時間を再開
        Time.timeScale = 1f;
        isGameStopped = false;
    }

}
