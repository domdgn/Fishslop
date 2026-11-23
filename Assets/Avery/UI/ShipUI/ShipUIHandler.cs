using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FishSlop
{
    public class ShipUIHandler : MonoBehaviour
    {
        public static ShipUIHandler Instance { get; private set; }

        [SerializeField] private Slider healthBar;
        [SerializeField] private TextMeshProUGUI healthText;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void Start()
        {
            var ship = FindFirstObjectByType<ShipHealth>();
            if (ship != null) SetHealth(ship.currentHealth, ship.maxHealth);
        }

        public void SetHealth(float currentHealth, float maxHealth)
        {
            healthBar.maxValue = maxHealth;
            healthBar.value = currentHealth;
            float healthPercentage = (currentHealth / maxHealth) * 100f;
            healthText.text = $"{Mathf.Round(healthPercentage * 10f) / 10f}%";
        }
    }
}