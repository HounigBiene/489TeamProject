using UnityEngine;
using UnityEngine.UI;

public class ControlsMenu : MonoBehaviour
{
    [Header("UI References")]
    public GameObject controlsPanel;
    public Button openControlsButton;
    public Button closeControlsButton;

    void Start()
    {
        if (controlsPanel != null)
            controlsPanel.SetActive(false);

        // if (openControlsButton != null)
        //     openControlsButton.onClick.AddListener(OpenMenu);

        // if (closeControlsButton != null)
        //     closeControlsButton.onClick.AddListener(CloseMenu);
    }

    public void OpenMenu()
    {
        if (controlsPanel != null)
        {
            controlsPanel.SetActive(true);
            
            // Hide the Open Button
            if (openControlsButton != null)
                openControlsButton.gameObject.SetActive(false);

            // Pause the game
            Time.timeScale = 0f; 
        }
    }

    public void CloseMenu()
    {
        if (controlsPanel != null)
        {
            controlsPanel.SetActive(false);
            
            // Show the Open Button again
            if (openControlsButton != null)
                openControlsButton.gameObject.SetActive(true);

            // Unpause the game
            Time.timeScale = 1f; 
        }
    }
}