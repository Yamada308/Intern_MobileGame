using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "Game/MiniGameList")]
public class MiniGameList : ScriptableObject
{
    public List<MiniGameData> games;
}
