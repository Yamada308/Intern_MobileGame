using UnityEngine;
using UnityEngine.UI;

public class PageDots : MonoBehaviour
{
    [SerializeField] Image[] dots;
    [SerializeField] Color activeColor = Color.black;
    [SerializeField] Color inactiveColor = new Color(0.6f, 0.6f, 0.6f);

    public void Set(int index)
    {
        for(int i = 0; i < dots.Length; i++)
        {
            dots[i].color = (i == index) ? activeColor : inactiveColor;
        }
    }
}
