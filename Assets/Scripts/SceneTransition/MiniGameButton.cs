using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MiniGameButton : MonoBehaviour
{
    [Header("TextMeshProゲーム名表示")]
    [SerializeField] TMP_Text nameText;

    [Header("ゲームサムネイル")]
    [SerializeField] Image thumbnail;

    [Header("ボタン")]
    [SerializeField] Button button; 

    public void Setup(MiniGameData data,Action onClick)
    {
        // ゲーム名とサムネイルを設定
        nameText.text = data.displayName;
        thumbnail.sprite = data.thumbnail;
        button.onClick.AddListener(() => onClick());
    }
}
