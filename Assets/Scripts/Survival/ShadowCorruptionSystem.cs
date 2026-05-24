using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace ShadowRemnants.Survival
{
    /// <summary>
    /// Core survival mechanic: Shadow Corruption meter.
    /// Increases in darkness/damage, decreases in light.
    /// Drives post-processing visual feedback.
    /// </summary>
    public class ShadowCorruptionSystem : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float maxCorruption = 100f;
        [SerializeField] private float passiveIncreaseRate = 1f;
        [SerializeField] private float lightDecreaseRate = 5f;
        [SerializeField] private Volume postProcessVolume;

        private float _currentCorruption = 0f;
        private bool _isInLight = false;

        private ChromaticAberration _chromaticAberration;
        private Vignette _vignette;
        private ColorAdjustments _colorAdjustments;

        public float CurrentCorruption => _currentCorruption;

        private void Awake()
        {
            if (postProcessVolume != null)
            {
                postProcessVolume.profile.TryGet(out _chromaticAberration);
                postProcessVolume.profile.TryGet(out _vignette);
                postProcessVolume.profile.TryGet(out _colorAdjustments);
            }
        }

        private void Update()
        {
            if (_isInLight)
            {
                ModifyCorruption(-lightDecreaseRate * Time.deltaTime);
            }
            else
            {
                ModifyCorruption(passiveIncreaseRate * Time.deltaTime);
            }

            UpdateVisuals();
            CheckFrenzy();
        }

        public void AddCorruption(float amount)
        {
            ModifyCorruption(amount);
        }

        public void SetInLight(bool inLight)
        {
            _isInLight = inLight;
        }

        private void ModifyCorruption(float amount)
        {
            _currentCorruption = Mathf.Clamp(_currentCorruption + amount, 0f, maxCorruption);
            Core.EventBus.Publish(new CorruptionUpdatedEvent { Current = _currentCorruption, Max = maxCorruption });
        }

        private void UpdateVisuals()
        {
            float intensity = _currentCorruption / maxCorruption;

            if (_chromaticAberration != null)
                _chromaticAberration.intensity.value = intensity;

            if (_vignette != null)
                _vignette.intensity.value = Mathf.Lerp(0.2f, 0.6f, intensity);

            if (_colorAdjustments != null)
                _colorAdjustments.saturation.value = Mathf.Lerp(0f, -50f, intensity);
        }

        private void CheckFrenzy()
        {
            if (_currentCorruption >= maxCorruption)
            {
                // Trigger frenzy state
                Core.EventBus.Publish(new CorruptionFrenzyEvent());
            }
        }
    }

    public struct CorruptionUpdatedEvent
    {
        public float Current;
        public float Max;
    }

    public struct CorruptionFrenzyEvent { }
}
