using UnityEngine;
using UnityEngine.EventSystems;

public class HomePager : MonoBehaviour,IBeginDragHandler,IDragHandler,IEndDragHandler
{
    [Header("éQè∆")]
    [SerializeField] RectTransform viewport;
    [SerializeField] RectTransform container;
    [SerializeField] PageDots dots;


}
