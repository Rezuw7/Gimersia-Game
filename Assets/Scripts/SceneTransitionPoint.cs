using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class SceneTransitionPoint : MonoBehaviour
{
    [Header("Scene Destination")]
    [SerializeField] private string targetSceneName;
    [SerializeField] private string spawnPointInTargetScene;

    [Header("Mission Requirement")]
    [SerializeField] private bool requireMissionAccepted;

    [Header("Interaction UI")]
    [SerializeField] private GameObject prompt;
    [SerializeField] private TMP_Text promptText;
    [SerializeField] private string promptMessage = "Interact";

    [Header("Optional Objective Indicator")]
    [SerializeField] private ObjectiveArrow objectiveArrow;

    private bool playerInRange;
    private bool ignoreUntilExit;

    private bool IsTransitionUnlocked =>
        !requireMissionAccepted || GameProgress.HasTalkedToKarto;

    private void Start()
    {
        HidePrompt();
    }

    private void Update()
    {
        if (!playerInRange || ignoreUntilExit || !IsTransitionUnlocked)
        {
            HidePrompt();
            return;
        }

        ShowPrompt();

        if (objectiveArrow != null)
            objectiveArrow.gameObject.SetActive(false);

        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (!string.IsNullOrEmpty(targetSceneName))
            {
                GameProgress.NextSpawnPointName = spawnPointInTargetScene;
                SceneManager.LoadScene(targetSceneName);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (Time.timeSinceLevelLoad < 0.1f)
        {
            ignoreUntilExit = true;
            playerInRange = false;
            HidePrompt();
            return;
        }

        if (ignoreUntilExit)
            return;

        playerInRange = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        ignoreUntilExit = false;
        playerInRange = false;

        HidePrompt();

        if (objectiveArrow != null && IsTransitionUnlocked)
        {
            objectiveArrow.gameObject.SetActive(true);
            objectiveArrow.RefreshVisibilityState();
        }
    }

    private void ShowPrompt()
    {
        if (promptText != null)
            promptText.text = promptMessage;

        if (prompt != null && !prompt.activeSelf)
            prompt.SetActive(true);
    }

    private void HidePrompt()
    {
        if (prompt != null && prompt.activeSelf)
            prompt.SetActive(false);
    }
}