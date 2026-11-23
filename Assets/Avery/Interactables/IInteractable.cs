using Mirror;
using UnityEngine;

namespace FishSlop
{
    public interface IInteractable
    {
        InteractionModes GetInteractionMode();
        void OnInteractEnd(Transform interactor);
        void OnInteractStart(Transform interactor);
        void OnLookAt(Transform interactor);

        void OnPrimaryInteract(Transform interactor);

        void OnSecondaryInteract(Transform interactor);

        NetworkIdentity GetNetworkIdentity();
        string GetInteractionText();
    }
}