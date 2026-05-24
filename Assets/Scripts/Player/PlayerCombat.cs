using UnityEngine;

namespace ShadowRemnants.Player
{
    /// <summary>
    /// Manages the player's combat actions: light/heavy attacks, dodging, parrying, etc.
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class PlayerCombat : MonoBehaviour
    {
        [Header("Combat Settings")]
        [SerializeField] private float attackRange = 2.5f;
        [SerializeField] private float heavyAttackMultiplier = 1.5f;
        [SerializeField] private float dodgeIFramesDuration = 0.3f;
        [SerializeField] private float parryWindowDuration = 0.2f;
        [SerializeField] private Transform attackPoint;
        [SerializeField] private LayerMask enemyLayer;

        private Animator _animator;
        private Combat.ComboSystem _comboSystem;
        private bool _isDodging = false;
        private bool _isParrying = false;
        private float _baseDamage = 20f;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _comboSystem = GetComponent<Combat.ComboSystem>();
        }

        private void Update()
        {
            if (_isDodging) return;

            if (Input.GetMouseButtonDown(0))
            {
                LightAttack();
            }
            else if (Input.GetMouseButtonDown(1))
            {
                HeavyAttack();
            }
            else if (Input.GetKeyDown(KeyCode.Space))
            {
                Dodge();
            }
            else if (Input.GetKeyDown(KeyCode.F))
            {
                Parry();
            }
        }

        private void LightAttack()
        {
            _animator.SetTrigger("LightAttack");
            _comboSystem?.RegisterAttack(false);
            PerformHitDetection(false);
        }

        private void HeavyAttack()
        {
            _animator.SetTrigger("HeavyAttack");
            _comboSystem?.RegisterAttack(true);
            PerformHitDetection(true);
            
            // Hit stop effect for heavy hits
            Combat.HitStop.Trigger(0.1f);
        }

        private void PerformHitDetection(bool isHeavy)
        {
            Collider[] hitEnemies = Physics.OverlapSphere(attackPoint.position, attackRange, enemyLayer);
            float damage = _baseDamage * (isHeavy ? heavyAttackMultiplier : 1f);
            
            if (_comboSystem != null)
            {
                damage *= _comboSystem.CurrentMultiplier;
            }

            foreach (var enemy in hitEnemies)
            {
                // Call enemy damage interface (assuming IEnemyHealth exists)
                enemy.SendMessage("TakeDamage", damage, SendMessageOptions.DontRequireReceiver);
            }
        }

        private void Dodge()
        {
            _isDodging = true;
            _animator.SetTrigger("Dodge");
            Invoke(nameof(EndDodge), dodgeIFramesDuration);
        }

        private void EndDodge()
        {
            _isDodging = false;
        }

        private void Parry()
        {
            _isParrying = true;
            _animator.SetTrigger("Parry");
            Invoke(nameof(EndParry), parryWindowDuration);
        }

        private void EndParry()
        {
            _isParrying = false;
        }

        public bool IsInvulnerable => _isDodging;
        public bool IsParryActive => _isParrying;
        
        private void OnDrawGizmosSelected()
        {
            if (attackPoint != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(attackPoint.position, attackRange);
            }
        }
    }
}
