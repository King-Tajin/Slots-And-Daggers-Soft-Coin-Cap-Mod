using System.Collections;
using UnityEngine;

namespace SoftCoinCap
{
    internal static class CoinVanish
    {
        private const float BaseDuration = 0.5f;
        private const float BaseSpinSpeed = 1440f;
        private const float BaseLift = 46f;

        internal static void Begin(Coin coin)
        {
            coin.StartCoroutine(Run(coin, Mathf.Max(0.05f, Plugin.VanishSpeed.Value)));
        }

        private static IEnumerator Run(Coin coin, float speed)
        {
            Transform body = coin.transform;
            Vector3 startScale = body.localScale;
            Vector3 axis = Random.onUnitSphere;
            Rigidbody physics = coin.Rigidbody;
            float duration = BaseDuration / speed;
            float spin = BaseSpinSpeed * speed;
            float lift = BaseLift * speed * speed;
            float elapsed = 0f;

            if (physics != null)
            {
                physics.freezeRotation = true;
                physics.useGravity = false;
            }

            while (elapsed < duration)
            {
                yield return null;

                if (coin == null)
                {
                    yield break;
                }

                elapsed += Time.deltaTime;

                if (physics != null)
                {
                    physics.linearVelocity += Vector3.up * (lift * Time.deltaTime);
                }

                float progress = Mathf.Clamp01(elapsed / duration);
                body.Rotate(axis, spin * Time.deltaTime, Space.World);
                body.localScale = startScale * (1f - progress * progress);
            }

            if (coin != null)
            {
                Object.Destroy(coin.gameObject);
            }
        }
    }
}
