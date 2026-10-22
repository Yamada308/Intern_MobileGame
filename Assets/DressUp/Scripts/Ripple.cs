using UnityEngine;
using UnityEngine.InputSystem;

public class Ripple : MonoBehaviour
{
    [Header("設定")]
    [Tooltip("波紋を適用するマテリアル")]
    [SerializeField] private Material rippleMaterial;

    [Tooltip("タッチ座標からUV座標への変換に使用するメインカメラを指定")]
    [SerializeField] private Camera mainCamera;

    [Header("波紋の基本パラメータ")]
    [Tooltip("波の密度（周波数）を設定します。数値が大きいほど波が細かくなります。")]
    [SerializeField, Range(1f, 100f)] private float frequency = 40.0f;

    [Tooltip("波紋が外側に広がる速度設定")]
    [SerializeField, Range(0.1f, 20f)] private float speed = 5.0f;

    [Tooltip("波紋による歪みの強さ設定")]
    [SerializeField, Range(0f, 0.1f)] private float amplitude = 0.02f;

    [Tooltip("波紋が届く距離")]
    [SerializeField, Range(0.1f, 2f)] private float decay = 0.5f;

    void Start()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        // 初期パラメータをマテリアルへ反映
        UpdateShaderProperties();
    }

    void Update()
    {
        // パラメータ更新
        UpdateShaderProperties();

        // 画面タップ・クリックの検知
        if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame)
        {
            Vector2 touchPos = Pointer.current.position.ReadValue();
            TriggerRipple(touchPos);
        }
    }

    
    // タップ位置から波紋を発生させます
    public void TriggerRipple(Vector3 screenPosition)
    {
        if (rippleMaterial == null) 
        {
            return; 
        }

        // 画面の幅・高さからUV座標に変換
        float uvX = screenPosition.x / Screen.width;
        float uvY = screenPosition.y / Screen.height;

        // シェーダーの _Center プロパティへ座標を伝達
        rippleMaterial.SetVector("_Center", new Vector4(uvX, uvY, 0, 0));
    }

 
    // インスペクターの数値をシェーダーに適用
    // //アスペクト比補正を行う
    private void UpdateShaderProperties()
    {
        if (rippleMaterial == null) 
        { 
            return;
        }

        // 各パラメータをセット
        rippleMaterial.SetFloat("_Frequency", frequency);
        rippleMaterial.SetFloat("_Speed", speed);
        rippleMaterial.SetFloat("_Amplitude", amplitude);
        rippleMaterial.SetFloat("_Decay", decay);

        // 画面のアスペクト比を計算し補正用ベクトルを設定
        float aspectRatio = (float)Screen.width / Screen.height;
        rippleMaterial.SetVector("_AspectCorrection", new Vector4(aspectRatio, 1.0f, 0, 0));
    }
}
