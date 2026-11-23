using Mirror;
using UnityEngine;
using UnityEngine.Events;

namespace FishSlop
{
    public class EventInteractable : MonoBehaviour, IInteractable
    {
        public string interactionText = "Interactable";

        public UnityEvent onInteractStart;
        public UnityEvent onInteractEnd;

        [SerializeField] private InteractionModes interactionMode = InteractionModes.Toggle;
        public InteractionModes GetInteractionMode() => interactionMode;
        public void OnInteractEnd(Transform interactor)
        {
            onInteractEnd?.Invoke();
        }

        public void OnInteractStart(Transform interactor)
        {
            onInteractStart?.Invoke();
        }

        public void OnLookAt(Transform interactor)
        {
            throw new System.NotImplementedException();
        }

        public void OnPrimaryInteract(Transform interactor)
        {
            throw new System.NotImplementedException();
        }

        public void OnSecondaryInteract(Transform interactor)
        {
            throw new System.NotImplementedException();
        }

        public string GetInteractionText()
        {
            return interactionText;
        }

        public NetworkIdentity GetNetworkIdentity()
        {
            NetworkIdentity identity = GetComponent<NetworkIdentity>();
            if (identity == null)
            {
                identity = GetComponentInParent<NetworkIdentity>();
            }
            if (identity == null)
            {
                Debug.LogError("TemplateInteractable does not have a NetworkIdentity component.");
                return null;
            }

            return identity;
        }
    }
}