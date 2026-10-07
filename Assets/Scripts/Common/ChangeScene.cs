using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeScene : MonoBehaviour
{

    // ƒV[ƒ“‚Ì‘JˆÚ
    public void SceneChange(string sceneName)
    {
        SceneManager.LoadScene(sceneName);

    }


}
