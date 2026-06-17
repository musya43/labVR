using UnityEngine;
using UnityEngine.SceneManagement; // Penting untuk pindah scene

public class MainMenuManager : MonoBehaviour
{
    [Header("Scene Names")]
    public string labSceneName = "LabKimiaScene"; // Ganti sesuai nama scene lab kamu
    public string tutorialSceneName = "TutorialScene";

    public void StartGame()
    {
        Debug.Log("Loading Lab...");
        SceneManager.LoadScene(labSceneName);
    }

    public void OpenTutorial()
    {
        Debug.Log("Loading Tutorial...");
        SceneManager.LoadScene(tutorialSceneName);
    }

    public void ExitGame()
    {
        Debug.Log("Keluar Aplikasi...");
        Application.Quit(); // Hanya bekerja setelah di-build jadi APK/EXE
    }
}