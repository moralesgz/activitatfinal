using UnityEngine;
using UnityEngine.AI; // <--- OBLIGATORIO para usar NavMesh

public class EnemyAI : MonoBehaviour
{
    private NavMeshAgent agent;
    private Transform player;

    [Header("Configuracion")]
    public float updateRate = 0.2f; // Cada cuánto tiempo recalcula la ruta (para ahorrar procesador)

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        // Busca al jugador por su Tag
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
        {
            player = playerObj.transform;
            // Iniciamos la persecución repetitiva
            InvokeRepeating("UpdateDestination", 0f, updateRate);
        }
        else
        {
            Debug.LogError("¡No se encontró ningún objeto con el Tag 'Player'! Asegúrate de asignarlo en el Inspector.");
        }
    }

    void UpdateDestination()
    {
        if (player != null && agent.enabled)
        {
            // Le dice al NavMeshAgent que su destino es la posición del jugador
            agent.SetDestination(player.position);
        }
    }

    // Opcional: Si el enemigo muere, desactivamos el agente para evitar errores
    public void StopMoving()
    {
        if (agent != null)
        {
            agent.enabled = false;
        }
    }
}