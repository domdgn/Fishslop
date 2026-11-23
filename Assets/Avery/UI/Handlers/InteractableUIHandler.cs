using TMPro;
using UnityEngine;

namespace FishSlop
{
    public class InteractableUIHandler : MonoBehaviour
    {
        public static InteractableUIHandler Instance { get; private set; }
        public TextMeshProUGUI InteractableText;
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
            }
            else
            {
                Instance = this;
            }
        }

        public void ShowInteractableText(string text, InteractionModes mode)
        {
            InteractableText.text = mode.ToString() + " " + text;
            InteractableText.gameObject.SetActive(true);
        }


        public void HideInteractableText()
        {
            InteractableText.gameObject.SetActive(false);
        }
    }
}