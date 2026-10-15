using UnityEngine;
using UnityEngine.UI;


public class PageDots : MonoBehaviour
{
    [Tooltip("ページ点のImage。ページ番号の順(左から)に登録")]
    [SerializeField] private Image[] dots;

    [Header("見た目")]
    [Tooltip("選択中の色")]
    [SerializeField] private Color activeColor = Color.white;

    [Tooltip("非選択の色(少し透明にすると見やすいヨ)")]
    [SerializeField] private Color inactiveColor = new Color(1f, 1f, 1f, 0.4f);

    [Tooltip("選択中の大きさ(1 = 通常)")]
    [SerializeField] private float activeScale = 1.3f;

    [Header("画像で切り替える場合(両方設定すると、色と大きさの切り替えより優先)")]
    [Tooltip("選択中のページ点の画像")]
    [SerializeField] private Sprite activeSprite;

    [Tooltip("選択中ではないページ点の画像")]
    [SerializeField] private Sprite inactiveSprite;

    /// <summary>指定ページの点を強調し、他は通常表示に戻す</summary>
    public void SetPage(int page)
    {
        // 2つとも設定されているときだけ、画像で切り替える
        bool useSprites = activeSprite != null && inactiveSprite != null;

        for (int i = 0; i < dots.Length; i++)
        {
            bool isActive = (i == page);

            if (useSprites)
            {
                // 画像を差し替え
                dots[i].sprite = isActive ? activeSprite : inactiveSprite;
                dots[i].color = Color.white;
                dots[i].rectTransform.localScale = Vector3.one;
            }
            else
            {
                // 画像が未設定なら、今までどおり色と大きさで切り替える
                dots[i].color = isActive ? activeColor : inactiveColor;

                float scale = isActive ? activeScale : 1f;
                dots[i].rectTransform.localScale = new Vector3(scale, scale, 1f);
            }
        }
    }

    /// <summary>進めるページの数だけ点をひょじ</summary>
    public void SetCount(int count)
    {
        for(int i = 0;i < dots.Length;i++)
        {
            dots[i].gameObject.SetActive(i < count);
        }
    }
}