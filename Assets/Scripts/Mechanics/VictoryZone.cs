using Platformer.Gameplay;
using UnityEngine;
using static Platformer.Core.Simulation;

namespace Platformer.Mechanics
{
    /// <summary>
    /// Marks a trigger as a VictoryZone, usually used to end the current game level.
    /// </summary>
    public class VictoryZone : MonoBehaviour
    {
        public ParticleSystem confetti;
        public GameObject confettiPrefab;

        void OnTriggerEnter2D(Collider2D collider)
        {
            var p = collider.gameObject.GetComponent<PlayerController>();
            if (p != null)
            {
                var ev = Schedule<PlayerEnteredVictoryZone>();
                ev.victoryZone = this;
            }
        }

        public void PlayConfetti()
        {
            if (confetti != null)
            {
                confetti.gameObject.SetActive(true);
                confetti.Play();
                return;
            }

            if (confettiPrefab == null)
                return;

            var go = Instantiate(confettiPrefab, transform.position, Quaternion.Euler(-90f, 0f, 0f));
            var ps = go.GetComponentInChildren<ParticleSystem>();
            if (ps != null)
                ps.Play();
        }
    }
}
