using UnityEngine;
using UnityEngine.InputSystem;
using Mirror;

namespace FishSlop
{
    [RequireComponent(typeof(PlayerInput))]
    public class PlayerInputHandler : NetworkBehaviour
    {
        [SerializeField] private PlayerMovementHandler movement;
        [SerializeField] private PlayerLookHandler look;
        [SerializeField] private PlayerInteraction interaction;
        [SerializeField] private PlayerSteerShip steering;
        [SerializeField] private PLAYTEST_PlayerRepairShip repair;
        [SerializeField] private GameObject boop;

        private PlayerInput playerInput;

        private void Awake()
        {
            playerInput = GetComponent<PlayerInput>();

            if (look == null) look = GetComponent<PlayerLookHandler>();
            if (movement == null) movement = GetComponent<PlayerMovementHandler>();
            if (interaction == null) interaction = GetComponent<PlayerInteraction>();
            if (steering == null) steering = GetComponent<PlayerSteerShip>();
            if (boop != null) boop.SetActive(true);
            if (repair == null) repair = GetComponent<PLAYTEST_PlayerRepairShip>();

            foreach (var actionMap in playerInput.actions.actionMaps)
            {
                actionMap.Disable();
            }

            playerInput.enabled = false;
        }

        public override void OnStartAuthority()
        {
            playerInput.enabled = true;

            if (look != null) look.EnableLook();
            if (movement != null) movement.enabled = true;
            if (steering != null) steering.enabled = true;
            if (interaction != null) interaction.enabled = true;
            if (repair != null) repair.enabled = true;
            if (boop != null) boop.SetActive(false);

            playerInput.actions.FindActionMap("Player").Enable();
            SwitchToPlayer();
        }

        public override void OnStopAuthority()
        {
            playerInput.enabled = false;

            if (look != null) look.DisableLook();
        }

        public void SwitchToUI()
        {
            if (!isOwned) return;
            playerInput.SwitchCurrentActionMap("UI");
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void SwitchToPlayer()
        {
            if (!isOwned) return;
            playerInput.SwitchCurrentActionMap("Player");
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        public void OnMove(InputValue value)
        {
            if (!isOwned) return;
            movement.SetMoveInput(value.Get<Vector2>());
        }

        public void OnSprint(InputValue value)
        {
            if (!isOwned) return;
            movement.SetSprint(value.isPressed);
        }

        public void OnJump(InputValue value)
        {
            if (!isOwned || !value.isPressed) return;
            movement.Jump();
        }

        public void OnLook(InputValue value)
        {
            if (!isOwned || look == null) return;
            look.HandleLook(value.Get<Vector2>());
        }

        public void OnInteract(InputValue value)
        {
            if (!isOwned || !value.isPressed) return;
            
            if (repair.canAttemptRepair)
            {
                repair.AttemptRepair();
                return;
            }

            if (interaction != null) interaction.DoInteract();
        }

        public void OnPrimary(InputValue value)
        {
            if (!isOwned || !value.isPressed) return;
            interaction.DoPrimary();
        }

        public void OnSecondary(InputValue value)
        {
            if (!isOwned || !value.isPressed) return;
            interaction.DoSecondary();
        }

        public void OnDebugToggle(InputValue value)
        {
            if (!isOwned || !value.isPressed) return;
            Debug.Log("Debug Toggle Input called");
            DebugMenuSingleton.Instance.ToggleDebugMenu();

            if (playerInput.currentActionMap.name == "UI")
            {
                SwitchToPlayer();
            }
            else
            {
                SwitchToUI();
            }
        }

        public override void OnStopServer()
        {
            Destroy(gameObject);
        }
    }
}
