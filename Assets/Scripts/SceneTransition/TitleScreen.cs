using UnityEngine;

public class TitleScreen:MonoBehaviour
{
    public void OnStart()=>SceneFlow.LoadScene(SceneId.SelectScene);
}
