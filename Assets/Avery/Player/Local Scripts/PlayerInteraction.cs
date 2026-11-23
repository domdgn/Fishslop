
using UnityEngine;
using Mirror;

namespace FishSlop
{
    public class PlayerInteraction : NetworkBehaviour
    {
        public float interactionDistance = 3f;
        [SerializeField] private LayerMask interactMask;
        private PlayerGrab grab;

        public Transform cameraPivot;

        private IInteractable lookedAt;

        private void Update()
        {
            if (!isOwned) return;

            DoRaycast();

            if (grab.held != null)
            {
                InteractableUIHandler.Instance.ShowInteractableText(grab.held.GetInteractionText() , InteractionModes.Drop);
            }
        }

        public override void OnStartClient()
        {
            grab = GetComponent<PlayerGrab>();
        }

        public void DoRaycast()
        {
            if (cameraPivot == null) return;
            if (InteractableUIHandler.Instance == null) return;
            if (grab != null && grab.held != null) return;

            Ray ray = new Ray(cameraPivot.position, cameraPivot.forward);

            Debug.DrawRay(ray.origin, ray.direction * interactionDistance, Color.green);

            if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance, interactMask))
            {
                IInteractable interactable = hit.collider.GetComponentInParent<IInteractable>();

                if (interactable != null)
                {
                    lookedAt = interactable;
                    InteractableUIHandler.Instance.ShowInteractableText(interactable.GetInteractionText(), interactable.GetInteractionMode());

                    return;
                }
            }

            lookedAt = null;
            InteractableUIHandler.Instance.HideInteractableText();
        }
        private string GetRelativePath(Transform child, Transform parent)
        {
            if (child == parent) return "";

            string path = child.name;
            while (child.parent != parent)
            {
                child = child.parent;
                path = child.name + "/" + path;
            }
            return path;
        }

        public void DoInteract()
        {
            if (!isOwned) return;

            if (grab.held != null)
            {
                grab.CmdDrop();
                return;
            }

            if(lookedAt == null) return;

            NetworkIdentity identity = lookedAt.GetNetworkIdentity();
            if (identity == null) return;

            Transform interactableTransform = ((MonoBehaviour)lookedAt).transform;

            string path = GetRelativePath(interactableTransform, identity.transform);

            CmdInteract(identity, path);
        }

        public void DoPrimary()
        {
            if (!isOwned) return;

            if (grab.held != null)
            {
                NetworkIdentity identity = grab.held.GetNetworkIdentity();
                string path = GetRelativePath(grab.held.gameObject.transform, identity.transform);
                CmdPrimary(identity, path);
                return;
            }
        }

        public void DoSecondary()
        {
            if (!isOwned) return;

            if (grab.held != null)
            {
                NetworkIdentity identity = grab.held.GetNetworkIdentity();
                string path = GetRelativePath(grab.held.gameObject.transform, identity.transform);
                CmdSecondary(identity, path);
                return;
            }
        }

        [Command]
        private void CmdInteract(NetworkIdentity target, string path)
        {
            if (target == null) return;

            Transform child = string.IsNullOrEmpty(path) ? target.transform : target.transform.Find(path);
            if (child == null) return;

            IInteractable interactable = child.GetComponent<IInteractable>();
            if (interactable == null) return;

            if (Vector3.Distance(transform.position, child.position) > interactionDistance + 1f) return;

            interactable.OnInteractStart(transform);
        }

        [Command]
        private void CmdPrimary(NetworkIdentity target, string path)
        {
            if (target == null) return;

            Transform child = string.IsNullOrEmpty(path) ? target.transform : target.transform.Find(path);
            if (child == null) return;

            IInteractable interactable = child.GetComponent<IInteractable>();
            if (interactable == null) return;

            interactable.OnPrimaryInteract(transform);
        }

        [Command]
        private void CmdSecondary(NetworkIdentity target, string path)
        {
            if (target == null) return;

            Transform child = string.IsNullOrEmpty(path) ? target.transform : target.transform.Find(path);
            if (child == null) return;

            IInteractable interactable = child.GetComponent<IInteractable>();
            if (interactable == null) return;

            interactable.OnSecondaryInteract(transform);
        }
    }
}