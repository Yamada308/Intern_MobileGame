using System.Collections.Generic;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance { get; private set; }

    [SerializeField][Header("それぞれで表示するページのスプライト")] private List<Sprite> pageSprite;

    private void Awake()
    {
        // --- シングルトンパターンの初期化処理 ---
        if (Instance == null)
        {
            Instance = this;

        }

    }



}
