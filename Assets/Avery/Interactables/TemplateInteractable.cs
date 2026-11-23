using Mirror;
using UnityEngine;

namespace FishSlop
{
    public class TemplateInteractable : MonoBehaviour, IInteractable
    {
        public string interactionText = "Interactable";

        [SerializeField] private InteractionModes interactionMode = InteractionModes.Toggle;
        public InteractionModes GetInteractionMode() => interactionMode;
        public void OnInteractEnd(Transform interactor)
        {
            throw new System.NotImplementedException();
        }

        public void OnInteractStart(Transform interactor)
        {
            throw new System.NotImplementedException();
        }

        public void OnLookAt(Transform interactor)
        {
            throw new System.NotImplementedException();
        }

        public NetworkIdentity GetNetworkIdentity()
        {
            NetworkIdentity identity = GetComponentInParent<NetworkIdentity>();
            if (identity == null)
            {
                Debug.LogError("TemplateInteractable does not have a NetworkIdentity component.");
                return null;
            }

            return identity;
        }

        public string GetInteractionText()
        {
            return interactionText;
        }

        void Start()
        {

        }

        void Update()
        {

        }

        public void OnPrimaryInteract(Transform interactor)
        {
            throw new System.NotImplementedException();
        }

        public void OnSecondaryInteract(Transform interactor)
        {
            throw new System.NotImplementedException();
        }
    }
}