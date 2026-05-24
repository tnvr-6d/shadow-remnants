using UnityEngine;

namespace ShadowRemnants.Combat
{
    /// <summary>
    /// Tracks combat combo chains and multipliers.
    /// </summary>
    public class ComboSystem : MonoBehaviour
    {
        [SerializeField] private float comboResetTime = 1.5f;
        [SerializeField] private float maxMultiplier = 3.0f;
        [SerializeField] private float multiplierIncrement = 0.2f;

        private int _currentComboCount = 0;
        private float _currentMultiplier = 1.0f;
        private float _lastAttackTime = 0f;

        public float CurrentMultiplier => _currentMultiplier;

        private void Update()
        {
            if (_currentComboCount > 0 && Time.time - _lastAttackTime > comboResetTime)
            {
                ResetCombo();
            }
        }

        public void RegisterAttack(bool isHeavy)
        {
            _currentComboCount++;
            _currentMultiplier = Mathf.Min(_currentMultiplier + multiplierIncrement, maxMultiplier);
            _lastAttackTime = Time.time;
            
            // Notify UI
            Core.EventBus.Publish(new ComboUpdatedEvent { Count = _currentComboCount, Multiplier = _currentMultiplier });
        }

        private void ResetCombo()
        {
            _currentComboCount = 0;
            _currentMultiplier = 1.0f;
            Core.EventBus.Publish(new ComboUpdatedEvent { Count = 0, Multiplier = 1.0f });
        }
    }

    public struct ComboUpdatedEvent
    {
        public int Count;
        public float Multiplier;
    }
}
