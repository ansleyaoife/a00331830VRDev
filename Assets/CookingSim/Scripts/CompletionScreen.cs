
using UnityEngine;
using UnityEngine.SceneManagement;

public class CompletionScreen : MonoBehaviour
{
    //completion UI
    [SerializeField] private GameObject completionCanvas;

    private void Start()
    {
        //hide completion screen at start
        if (completionCanvas != null)
            completionCanvas.SetActive(false);
    }

    public void ShowCompletion()
    {
        //show completion screen
        if (completionCanvas != null)
            completionCanvas.SetActive(true);
    }

    public void RestartLevel()
    {
        //reload the current scene
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
