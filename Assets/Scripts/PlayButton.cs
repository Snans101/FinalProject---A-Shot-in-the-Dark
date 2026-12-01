using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayButton : MonoBehaviour
{
    public void LoadSceneByName(string Gameplay)
    {
        SceneManager.LoadScene(Gameplay);
    }
}
