using UnityEngine;

public class MainResultScreen : MonoBehaviour
{
   public void OnNext() => SceneFlow.LoadScene(SceneId.TitleScene);
}
