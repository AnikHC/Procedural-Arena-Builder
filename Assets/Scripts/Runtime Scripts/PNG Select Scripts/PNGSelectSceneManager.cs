using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PNGSelectSceneManager : MonoBehaviour
{
    public void GoToGenerationScene()
    {
        SceneManager.LoadScene(1);
    }
}
