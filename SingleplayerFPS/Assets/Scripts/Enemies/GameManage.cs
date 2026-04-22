using UnityEngine;
using TMPro; // Asegúrate de tener importado TextMeshPro

public class GameManage : MonoBehaviour
{
    public static GameManage instance;
    
    [Header("Ajustes de Puntuación")]
    public int kills = 0;
    public TextMeshProUGUI killText; // Arrastra aquí tu texto de la UI (TMP)

    void Awake()
    {
        // Esto crea el Singleton para que otros scripts lo encuentren fácilmente
        if (instance == null)
        {
            instance = this;
        }
    }

    public void AddKill()
    {
        kills++;
        if (killText != null)
        {
            killText.text = "Kills: " + kills;
        }
    }
}