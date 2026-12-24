using UnityEngine;

namespace _LveLessons.Interaction
{
    public class AttackInteractable : MonoBehaviour, IAttackInteractable
    {
        private Health health;

        public void Interact(int damage)
        {
            health ??= GetComponent<Health>();
            
            if (health.IsAlive())
            {
                health.TakeDamage(damage);
            }
        }
    }
}