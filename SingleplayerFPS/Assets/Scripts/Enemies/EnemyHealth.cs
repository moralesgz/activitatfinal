using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public float health = 100f;

    public void TakeDamage(float damage)
    {
        health -= damage;
        if (health <= 0f)
        {
            Die();
        }
    }

    void Die()
    {
        // Llamamos a GameManage en lugar de GameManager
        if (GameManage.instance != null)
        {
            GameManage.instance.AddKill();
        }
        Destroy(gameObject);
    }
}