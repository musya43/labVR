using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class TutorialManager : MonoBehaviour
{
    [Header("UI Tutorial Elements")]
    public GameObject[] tutorialImages;

    [Header("Spesifik Objek Tutor 2 (Jalan)")]
    [Tooltip("Masukkan objek Trigger_MoveTutorial ke sini")]
    public GameObject moveTutorialTrigger;

    [Header("Spesifik Objek Tutor 3 (Genggam)")]
    public XRGrabInteractable beakerInteractable;

    [Header("Pengaturan Pindah Scene")]
    public string mainGameSceneName = "LabUtama";

    private int currentStep = 0;

    void Start()
    {
        // Kunci Beaker di awal
        if (beakerInteractable != null)
        {
            beakerInteractable.enabled = false;
        }

        // Pastikan Trigger jalan mati di awal game (Tutor 1)
        if (moveTutorialTrigger != null)
        {
            moveTutorialTrigger.SetActive(false);
        }

        UpdateTutorialUI();
    }

    void UpdateTutorialUI()
    {
        for (int i = 0; i < tutorialImages.Length; i++)
        {
            if (tutorialImages[i] != null)
            {
                tutorialImages[i].SetActive(i == currentStep);
            }
        }

        // JIKA MASUK TUTOR 2 (Index 1): Nyalakan tanda lantai dan triggernya!
        if (currentStep == 1 && moveTutorialTrigger != null)
        {
            moveTutorialTrigger.SetActive(true);
        }

        // JIKA MASUK TUTOR 3 (Index 2): Aktifkan interaksi Beaker
        if (currentStep == 2 && beakerInteractable != null)
        {
            beakerInteractable.enabled = true;
        }
    }

    public void NextTutorial()
    {
        if (currentStep < tutorialImages.Length - 1)
        {
            currentStep++;
            UpdateTutorialUI();
        }
        else
        {
            LoadMainGame();
        }
    }

    private void LoadMainGame()
    {
        Debug.Log("Memuat Scene Utama...");
        SceneManager.LoadScene(mainGameSceneName);
    }
}