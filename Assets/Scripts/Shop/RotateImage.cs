using UnityEngine;

public class RotateImage : MonoBehaviour
{
    [SerializeField][Header("1秒あたりの回転スピード（オイラー角）")] private Vector3 rotateSpeed = new Vector3(0, 0, -30f);

    private GameObject rotateObject;

    void Start()
    {
        // 自分自身を回転対象にする
        if (rotateObject == null)
        {
            rotateObject = this.gameObject;
        }
    }

    void Update()
    {
        // rotateObject が設定されている場合のみ回転する
        if (rotateObject != null)
        {
            // 毎フレーム、少しずつ回転を足していく
            rotateObject.transform.Rotate(rotateSpeed * Time.deltaTime);
        }
    }
}