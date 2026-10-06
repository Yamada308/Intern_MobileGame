using UnityEngine;
using UnityEngine.UI;

public class MiniResultScreen : MonoBehaviour
{
    public void OnToMainGame()=> SceneFlow.LoadScene(SceneId.MainGameScene);
    public void OnToTitle() => SceneFlow.LoadScene(SceneId.TitleScene);
}
