using Mirror;
using UnityEngine;

namespace FishSlop
{
    public class ShipWheel : MonoBehaviour, IInteractable
    {
        public string interactionText = "Helm";

        [SerializeField] private InteractionModes interactionMode = InteractionModes.Toggle;
        public InteractionModes GetInteractionMode() => interactionMode;
        public void OnInteractEnd(Transform interactor)
        {
            throw new System.NotImplementedException();
        }

        public void OnInteractStart(Transform interactor)
        {
            PlayerSteerShip playerSteerShip = interactor.GetComponent<PlayerSteerShip>();
            if (playerSteerShip != null)
            {
                ShipMovement shipMovement = GetComponentInParent<ShipMovement>();
                if (shipMovement != null)
                {
                    playerSteerShip.StartSteeringShip(shipMovement);
                }
                else
                {
                    Debug.LogError("ShipMovement component not found in parent of " + gameObject.name);
                }
            }
        }

        public void OnLookAt(Transform interactor)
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