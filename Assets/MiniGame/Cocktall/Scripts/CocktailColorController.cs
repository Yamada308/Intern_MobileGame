using UnityEngine;

public class CocktailColorController : MonoBehaviour
{
    private Material targetMaterial;

    void Start()
    {
        // Sprite Renderer からインスタンス化されたマテリアルを取得
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            targetMaterial = spriteRenderer.material;
        }
    }

    // 下層・中層・上層の色を個別に変えるメソッド
    public void SetBottomColor(Color color)
    {
        // Reference 名を指定して色を変更
        targetMaterial.SetColor("Shader_ColorBottom", color);
    }

    public void SetMiddleColor(Color color)
    {
        targetMaterial.SetColor("Shader_ColorMiddle", color);
    }

    public void SetTopColor(Color color)
    {
        targetMaterial.SetColor("Shader_ColorTop", color);
    }

    // テスト用（スペースキーを押したら下層の色を赤に変える例）
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SetBottomColor(Color.red);
        }
    }
}