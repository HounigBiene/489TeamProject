using UnityEngine;

public class SparkStoryTrigger : MonoBehaviour
{
    [Header("Dialogue Settings")]
    public Sprite characterProfile;

    [Header("UI Reveal")]
    public GameObject sparkSlotsUI;

    // even if the object is destroyed!
    private bool hasSeenSparkDialogue = false;

    // void Start()
    // {
    //     // Reset the static variable so we can test it again!
    //     //hasSeenSparkDialogue = false; 
    // }

    // [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    // static void ResetStatic() 
    // { 
    //     hasSeenSparkDialogue = false; 
    // }

    public void TriggerSparkDialogue()
    {
        // If we've already seen it, don't do anything
        if (hasSeenSparkDialogue) return;

        hasSeenSparkDialogue = true;

        // turn on the sparks items list
        if (sparkSlotsUI != null)
        {
            sparkSlotsUI.SetActive(true);
        }

        if (DialogueManager.Instance != null)
        {
            string[] lines = {
                "Wow... my creator's drawings used to be so colorful!",
                "That spark just now...",
                "Maybe I can take them back home along with my flowers."
            };

            DialogueManager.Instance.ShowDialogue("Hero", characterProfile, lines);
        }
    }
}