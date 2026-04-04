using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelButtonsManager : MonoBehaviour
{
    public void OnMoonButton()
    {
        SceneManager.LoadScene("Moon");
    }
    public void OnDesertButton()
    {
        SceneManager.LoadScene("Desert");
    }
    public void OnJungleButton()
    {
        SceneManager.LoadScene("Jungle");
    }
}
