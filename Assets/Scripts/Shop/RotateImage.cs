using UnityEngine;

public class RotateImage : MonoBehaviour
{

    private GameObject rotateObject;

    
    [SerializeField][Header("1秒あたりの回転スピード(オイラー角)")] private Vector3 rotateSpeed = new Vector3(0, 0, -100f);

    void Start()
    {
    
        rotateObject = this.gameObject;
 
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
