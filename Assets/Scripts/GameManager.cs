using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public bool notaRecogida = false;
    public bool Llave = false;   // ← NUEVO
    public bool llaveMaestra = false;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}