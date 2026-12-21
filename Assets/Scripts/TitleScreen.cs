using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleScreen : MonoBehaviour
{
    public void LoadSceneByName(string Title)
    {
        SceneManager.LoadScene(Title);
    }
}
