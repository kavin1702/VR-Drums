using UnityEngine;

// This script manages the state of the VR experience
public class GameManager : MonoBehaviour
{
    // Assign your drum sticks (the child objects under the controllers) here in the Inspector
    [Tooltip("Drag the actual drum stick GameObjects (the children of the controllers) here.")]
    public GameObject leftDrumStick;
    public GameObject rightDrumStick;

    [Tooltip("Drag the Start Panel/Canvas here to hide it on start.")]
    public GameObject startPanel;

    // Static property so other scripts (like DrumHit) can check the state
    public static bool IsGameActive { get; private set; } = false;

    void Start()
    {
        // Start in the inactive state
        SetDrumSticksActive(false);
        // Ensure the start panel is visible initially
        if (startPanel != null)
        {
            startPanel.SetActive(true);
        }
    }

    // Public function called when the UI button is pressed
    public void StartGame()
    {
        IsGameActive = true;
        SetDrumSticksActive(true);

        // Hide the UI panel
        if (startPanel != null)
        {
            startPanel.SetActive(false);
        }

        Debug.Log("VR Drum Session Started!");
    }

    // Controls the visual and physical presence of the sticks
    private void SetDrumSticksActive(bool isActive)
    {
        if (leftDrumStick != null)
        {
            leftDrumStick.SetActive(isActive);
        }
        if (rightDrumStick != null)
        {
            rightDrumStick.SetActive(isActive);
        }
    }

    // Optional: Call this to stop the game
    public void StopGame()
    {
        IsGameActive = false;
        SetDrumSticksActive(false);
        if (startPanel != null)
        {
            startPanel.SetActive(true);
        }
        Debug.Log("VR Drum Session Stopped.");
    }
}