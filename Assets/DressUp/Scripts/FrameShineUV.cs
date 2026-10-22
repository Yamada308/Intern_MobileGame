using UnityEngine;
using UnityEngine.UI;

// FrameShine シェーダー用: 各頂点に「画像の中での位置(0-1)」を入れる
[RequireComponent(typeof(Graphic))]
public class FrameShineUV : BaseMeshEffect
{
    protected override void OnEnable()
    {
        base.OnEnable();

        // Canvas が TexCoord1 をシェーダーへ渡すようにする
        if (graphic != null && graphic.canvas != null)
        {
            var root = graphic.canvas.rootCanvas;
            root.additionalShaderChannels |= AdditionalCanvasShaderChannels.TexCoord1;
            graphic.SetVerticesDirty();
        }
    }

    public override void ModifyMesh(VertexHelper vh)
    {
        if (!IsActive() || vh.currentVertCount == 0) return;

        Rect rect = graphic.rectTransform.rect;
        if (rect.width <= 0f || rect.height <= 0f) return;

        var vert = new UIVertex();
        for (int i = 0; i < vh.currentVertCount; i++)
        {
            vh.PopulateUIVertex(ref vert, i);

            float nx = Mathf.InverseLerp(rect.xMin, rect.xMax, vert.position.x);
            float ny = Mathf.InverseLerp(rect.yMin, rect.yMax, vert.position.y);
            vert.uv1 = new Vector4(nx, ny, 0f, 0f);

            vh.SetUIVertex(vert, i);
        }
    }
}