using UnityEngine;

public class Monster : MonoBehaviour
{
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private int zoneNumber = 1;
    [SerializeField] private int experienceReward = 10;
    [SerializeField] private int goldReward = 3;

    private int currentHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (GameManager.Instance != null && !GameManager.Instance.CanHuntZone(zoneNumber))
        {
            GameManager.Instance.ShowLockedZoneMessage(zoneNumber);
            return;
        }

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddMonsterReward(experienceReward, goldReward, zoneNumber);
        }

        Destroy(gameObject);
    }
}
