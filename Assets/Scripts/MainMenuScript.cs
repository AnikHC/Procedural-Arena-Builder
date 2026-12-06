using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuScript : MonoBehaviour
{
    [SerializeField] private GameObject aboutScreen;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0)&&aboutScreen.activeSelf)
        {
            aboutScreen.SetActive(false);
        }
    }
    public void GoToPNGSelect()
    {
        SceneManager.LoadScene("PNG Select Scene");
    }
    public void ExitTool()
    {
        Application.Quit();
    }
}
