// using UnityEngine;
// using UnityEngine.UI;

// public class CollectableUI : MonoBehaviour
// {
//     private Image itemImage;
//     private bool isCollected = false;

//     void Awake()
//     {
//         itemImage = GetComponent<Image>();

//         if (itemImage == null)
//         {
//             Debug.LogError("Missing Image component on " + gameObject.name + "! Please add an Image component.");
//             return;
//         }
//         if (!isCollected){
//             itemImage.color = Color.black;
//         }
//     }

//     public void SetCollected()
//     {
//         if (itemImage != null)
//         {
//             isCollected = true;
//             itemImage.color = Color.white;
//         }
//     }
// }

using UnityEngine;
using UnityEngine.UI;

public class CollectableUI : MonoBehaviour
{
    private Image itemImage;

    void OnEnable()
    {
        itemImage = GetComponent<Image>();

        if (itemImage == null)
        {
            Debug.LogError("Missing Image component on " + gameObject.name);
            return;
        }

        // If it's already collected, keep it white. Otherwise, black.
        if (isCollected)
        {
            itemImage.color = Color.white;
        }
        else
        {
            itemImage.color = Color.black;
        }
    }
    
    // We need a variable that remembers if THIS specific icon is collected.
    private bool isCollected = false;

    public void SetCollected()
    {
        if (itemImage != null)
        {
            isCollected = true; 
            itemImage.color = Color.white;
        }
    }
}