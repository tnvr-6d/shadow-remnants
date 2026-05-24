using System.Collections;
using UnityEngine;

namespace ShadowRemnants.Combat
{
    /// <summary>
    /// Utility for triggering hit stop (briefly pausing time to emphasize heavy hits).
    /// </summary>
    public class HitStop : MonoBehaviour
    {
        private static HitStop _instance;
        private bool _isWaiting = false;

        private void Awake()
        {
            if (_instance == null) _instance = this;
            else Destroy(gameObject);
        }

        public static void Trigger(float duration)
        {
            if (_instance != null && !_instance._isWaiting)
            {
                _instance.StartCoroutine(_instance.DoHitStop(duration));
            }
        }

        private IEnumerator DoHitStop(float duration)
        {
            _isWaiting = true;
            Time.timeScale = 0.05f;
            yield return new WaitForSecondsRealtime(duration);
            Time.timeScale = 1.0f;
            _isWaiting = false;
        }
    }
}
