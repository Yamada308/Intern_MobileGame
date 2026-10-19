using UnityEngine;

/// <summary>
/// 付けたオブジェクトを、ずっとゆらゆら動かし続ける担当。どの画面でも使える。
/// 上下にふわふわ(bob)・大きさの脈打ち(pulse)・回転(spin)を、好きな組み合わせで。
/// ・Begin(...) : 動かし始める(元の位置・大きさ・角度を覚える)
/// ・Stop()     : 止めて、元に戻す
/// ゲームの時間が止まっていても動く。
/// </summary>
public class IdleMotion : MonoBehaviour
{
    RectTransform rect;
    Vector2 basePosition;
    Vector3 baseScale;
    Quaternion baseRotation;

    bool running;
    float time;
    float bobAmplitude;
    float bobSeconds;
    float pulseAmount;
    float pulseSeconds;
    float spinSpeed;

    /// 動かし始める。bob: 上下の幅(px)と1往復の秒数 / pulse: 大きさの増え幅(0.05 で 5%)と1回の秒数 / spin: 1秒あたりの回転角度
    public void Begin(float bobAmp, float bobSec, float pulseAmt, float pulseSec, float spin)
    {
        if (rect == null) rect = (RectTransform)transform;

        if (running) Restore();

        basePosition = rect.anchoredPosition;
        baseScale = rect.localScale;
        baseRotation = rect.localRotation;

        bobAmplitude = bobAmp;
        bobSeconds = Mathf.Max(0.01f, bobSec);
        pulseAmount = pulseAmt;
        pulseSeconds = Mathf.Max(0.01f, pulseSec);
        spinSpeed = spin;

        time = 0f;
        running = true;
    }

    /// 止めて、元に戻す
    public void Stop()
    {
        if (!running) return;
        running = false;
        Restore();
    }

    void Restore()
    {
        rect.anchoredPosition = basePosition;
        rect.localScale = baseScale;
        rect.localRotation = baseRotation;
    }

    void Update()
    {
        if (!running) return;

        time += Time.unscaledDeltaTime;

        float bob = Mathf.Sin(time / bobSeconds * Mathf.PI * 2f) * bobAmplitude;
        float pulse = 1f + Mathf.Sin(time / pulseSeconds * Mathf.PI * 2f) * pulseAmount;

        rect.anchoredPosition = basePosition + new Vector2(0f, bob);
        rect.localScale = baseScale * pulse;
        rect.localRotation = baseRotation * Quaternion.Euler(0f, 0f, -spinSpeed * time);
    }

    void OnDisable()
    {
        if (running)
        {
            running = false;
            Restore();
        }
    }
}
