using UnityEngine;
using UnityEngine.SceneManagement;

public class PNGSelectSceneManager : MonoBehaviour
{
    [SerializeField] private new Camera camera;
    public void GoToGenerationScene()
    {
        ScenePersistentScript.instance.bGColor = camera.backgroundColor;
        SceneManager.LoadScene("Generation Scene");
    }
    public void GoToMainMenu()
    {
        ScenePersistentScript.instance.bGColor = camera.backgroundColor;
        SceneManager.LoadScene("Main Menu Scene");
    }
}
