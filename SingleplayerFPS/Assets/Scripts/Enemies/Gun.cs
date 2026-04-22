using UnityEngine;

public class Gun : MonoBehaviour
{
    [Header("Configuracion de Daño")]
    public float damage = 50f;
    public float range = 100f;

    [Header("Referencias")]
    public Camera fpsCam; // Arrastra aqui tu Main Camera

    void Update()
    {
        // Detecta el clic izquierdo del ratón
        if (Input.GetButtonDown("Fire1"))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        RaycastHit hit;
        
        // Lanzamos el rayo desde el centro de la cámara hacia adelante
        if (Physics.Raycast(fpsCam.transform.position, fpsCam.transform.forward, out hit, range))
        {
            Debug.Log("Le diste a: " + hit.transform.name);

            // Buscamos si el objeto tiene el script de vida
            EnemyHealth enemy = hit.transform.GetComponent<EnemyHealth>();

            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
        }
    }
}