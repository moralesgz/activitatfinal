using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    private Transform player;
    private NavMeshAgent navMeshAgent;
    [SerializeField] private int health = 100;
    private Animator animator;

    private float detectionDistance = 5f;
    private bool isDead = false;

    // AFEGIT:
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float attackRate = 1f;
    [SerializeField] private int damage = 10;
    private float nextAttack;

    void Start()
    {
        player = PlayerController.Instance.transform;
        navMeshAgent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
    }

    public void TakeDamage(int damage, Vector3 hitPosition, Quaternion hitRotation)
    {
        BloodParticlesManager.Instance.PlayParticlesAt(hitPosition, hitRotation);

        health -= damage;
        if (health <= 0)
        {
            Die();
        }
    }

    void Update()
    {
        if (isDead) return;

        if (player != null)
        {
            float distance = Vector3.Distance(transform.position, player.transform.position);

            if (distance < detectionDistance)
            {
                navMeshAgent.SetDestination(new Vector3(player.position.x, transform.position.y, player.position.z));
            }

            // AFEGIT:
            if (distance < attackRange && Time.time > nextAttack)
            {
                nextAttack = Time.time + attackRate;
                PlayerController.Instance.GetComponentInParent<PlayerHealth>().TakeDamage(damage);
            }
        }

        animator.SetFloat("Speed", navMeshAgent.velocity.magnitude);
    }

    private void Die()
    {
        navMeshAgent.SetDestination(transform.position);
        isDead = true;
        animator.Play("Die");
        Destroy(gameObject, 5f);
    }
}
