using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Canvas Scaler の Match を、画面の縦横比に合わせて自動で切り替える担当(Canvas に付ける)。
/// 基準の解像度(Reference Resolution)の範囲が、どの画面でも切れずに全部入るようにする。
/// ・基準より横長の画面 → 高さに合わせる(左右に余白ができる)
/// ・基準より縦長の画面 → 幅に合わせる(上下に余白ができる)
/// ※ Canvas Scaler は Scale With Screen Size、Reference Resolution は 1080 x 2160 にしておく。
/// </summary>
[RequireComponent(typeof(CanvasScaler))]
public class CanvasScalerFit : MonoBehaviour
{
    CanvasScaler scaler;
    int lastWidth;
    int lastHeight;

    void Awake()
    {
        scaler = GetComponent<CanvasScaler>();
        Apply();
    }

    // 画面サイズ(エディタのGameビューの解像度切り替えなど)が変わったときだけ更新する
    void Update()
    {
        if (Screen.width == lastWidth && Screen.height == lastHeight) return;
        Apply();
    }

    void Apply()
    {
        lastWidth = Screen.width;
        lastHeight = Screen.height;
        if (lastWidth <= 0 || lastHeight <= 0) return;

        float referenceAspect = scaler.referenceResolution.x / scaler.referenceResolution.y; // 幅 ÷ 高さ
        float screenAspect = (float)lastWidth / lastHeight;

        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;

        if (screenAspect >= referenceAspect)
            scaler.matchWidthOrHeight = 1f; // 横長 → 高さに合わせる
        else
            scaler.matchWidthOrHeight = 0f; // 縦長 → 幅に合わせる
    }
}
