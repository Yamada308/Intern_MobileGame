using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// 今の画面を1枚の画像として撮る担当。どの画面でも使える。
/// 撮った画像(Texture2D)は呼んだ側のもの。使い終わったら Destroy すること。
/// 画像は透明な部分を持たない(RGB のみ)。撮った直後の画像は、環境によって透明(アルファ 0)になることがあり、
/// そのまま重ねると、後ろの画面が透けて見えてしまうため。
/// </summary>
public static class ScreenSnapshot
{
    /// フレームの描画が終わるのを待って、画面全体(UI込み)を撮り、onDone に渡す
    public static IEnumerator Capture(Action<Texture2D> onDone)
    {
        yield return new WaitForEndOfFrame();

        Texture2D captured = ScreenCapture.CaptureScreenshotAsTexture();

        // アルファを捨てて、必ず不透明にする
        Texture2D opaque = new Texture2D(captured.width, captured.height, TextureFormat.RGB24, false);
        opaque.SetPixels32(captured.GetPixels32());
        opaque.Apply();
        UnityEngine.Object.Destroy(captured);

        if (onDone != null) onDone(opaque);
    }
}
