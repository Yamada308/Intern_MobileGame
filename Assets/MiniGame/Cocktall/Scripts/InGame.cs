using UnityEngine;

public class InGame : MonoBehaviour
{
    // タスクの目標
    private TaskData taskData;
    // 現在の合計パラメータ
    ResultTextController resultTextController;

    bool isSweetness = false;
    bool isStimulus = false;
    bool isRefreshness = false;

    void Awake()
    {
        // タスクデータ取得
        taskData = GetComponent<TaskData>();

        resultTextController = GetComponent<ResultTextController>();
    }
        // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // 甘さの目標値が現在の合計を超えていればTrueに
        if (taskData.RequestSweetness <= resultTextController.AddSweetness)
        {
            isSweetness = true;
        }

        // 刺激の目標値が現在の合計を超えていればTrueに
        if (taskData.RequestStimulation <= resultTextController.AddStimulus)
        {
            isStimulus = true;
        }

        // 爽やかさの目標値が現在の合計を超えていればTrueに
        if ( taskData.RequestRefreshness <= resultTextController.AddRefreshness)
        {
            isRefreshness = true;
        }

        if ( isSweetness && isStimulus && isRefreshness)
        {
            
        }


    }
}
