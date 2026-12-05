using UnityEngine;
using UnityEngine.UI;

public class CollectableUI : MonoBehaviour
{
    private Image itemImage;

    void Awake()
    {
        itemImage = GetComponent<Image>();

        if (itemImage == null)
        {
            Debug.LogError("Missing Image component on " + gameObject.name + "! Please add an Image component.");
            return;
        }

        itemImage.color = Color.black;
    }

    public void SetCollected()
    {
        if (itemImage != null)
        {
            itemImage.color = Color.white;
        }
    }
}