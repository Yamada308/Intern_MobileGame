using UnityEngine;

public class CocktailColorController : MonoBehaviour
{
    private SpriteRenderer targetSpriteRenderer;

    private Material targetMaterial;

    private InGame inGame;

    void Awake()
    {
        // InGame スクリプトを取得
        inGame = FindFirstObjectByType<InGame>();
    }

    void Start()
    {
        // もしインスペクターで未設定なら自身から取得を試みる
        if (targetSpriteRenderer == null)
        {
            targetSpriteRenderer = GetComponent<SpriteRenderer>();
        }

        // それでも無ければ子オブジェクトから探す
        if (targetSpriteRenderer == null)
        {
            targetSpriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        // Sprite Renderer からインスタンス化されたマテリアルを取得
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            targetMaterial = spriteRenderer.material;
        }

        // マテリアルインスタンスを取得
        if (targetSpriteRenderer != null)
        {
            targetMaterial = targetSpriteRenderer.material;
        }
        else
        {
            Debug.LogError("SpriteRenderer が見つかりませんでした！Cocktail オブジェクトまたはその子オブジェクトを確認してください。");
        }

    }

    public void SetCoktall(Color color)
    {
        switch (inGame.GetDrinkCount())
        {
            case 0:
                SetTopColor(color);
                
                break;
            case 1:
                SetMiddleColor(color);
                break;
            case 2:
                SetBottomColor(color);
                break;
            default:
                break;
        }
    }

    // カクテルの色リセット
    public void ResetCoktall()
    {
        Color clearColor = new Color(1, 1, 1, 1); // 白色を定義
        SetBottomColor(clearColor);
        SetMiddleColor(clearColor);
        SetTopColor(clearColor);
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

    
}