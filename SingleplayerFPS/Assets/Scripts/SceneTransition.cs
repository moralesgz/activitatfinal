using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    [Header("Configuración de Cambio de Escena")]
    public string nextSceneName = "juego"; 
    public float delayInSeconds = 5f;

    private float timer = 0f;

    void Update()
    {
        // Usamos unscaledDeltaTime para asegurar que cuenta incluso si el tiempo del juego está pausado.
        timer += Time.unscaledDeltaTime;

        if (timer >= delayInSeconds)
        {
            // Solo lo llamamos una vez
            timer = -9999f;
            
            Debug.Log("<color=cyan>¡Los 5 segundos han pasado! Intentando cargar escena: " + nextSceneName + "</color>");

            // Comprobar si la escena es válida antes de que falle y no veamos nada
            if (Application.CanStreamedLevelBeLoaded(nextSceneName))
            {
                SceneManager.LoadScene(nextSceneName);
            }
            else
            {
                Debug.LogError("<color=red><b>¡ERROR CRÍTICO!</b></color> La escena '" + nextSceneName + "' no existe o no está en File > Build Settings. Añádela allí para que funcione.");
            }
        }
    }
}