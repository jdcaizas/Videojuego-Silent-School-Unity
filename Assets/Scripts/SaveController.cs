using UnityEngine;
using System.IO;
using Cinemachine;

public class SaveController : MonoBehaviour
{
    private string saveLocation;
    private HotbarController hotbarController;
    private Transform playerTransform;
    private CinemachineConfiner2D confiner;

    void Start()
    {
        saveLocation = Path.Combine(Application.persistentDataPath, "saveData.json");
        Debug.Log("Ruta de guardado: " + saveLocation);

        // Buscar referencias necesarias
        hotbarController = FindObjectOfType<HotbarController>();
        if (hotbarController == null)
            Debug.LogError("SaveController: No se encontró HotbarController en la escena.");

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            playerTransform = player.transform;
        else
            Debug.LogError("SaveController: No hay GameObject con tag 'Player'.");

        confiner = FindObjectOfType<CinemachineConfiner2D>();
        if (confiner == null)
            Debug.LogError("SaveController: No se encontró CinemachineConfiner2D en la escena.");

        LoadGame();
    }

    public void SaveGame()
    {
        if (playerTransform == null || confiner == null || hotbarController == null)
        {
            Debug.LogWarning("SaveController: No se puede guardar porque faltan referencias.");
            return;
        }

        SaveData saveData = new SaveData
        {
            playerPosition = playerTransform.position,
            mapBoundary = confiner.m_BoundingShape2D != null ? confiner.m_BoundingShape2D.gameObject.name : "",
            hotbarSaveData = hotbarController.GetHotbarItems()
        };

        string json = JsonUtility.ToJson(saveData);
        File.WriteAllText(saveLocation, json);
        Debug.Log("Juego guardado correctamente.");
    }

    public void LoadGame()
    {
        if (File.Exists(saveLocation))
        {
            SaveData saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(saveLocation));

            GameObject.FindGameObjectWithTag("Player").transform.position = saveData.playerPosition;

            PolygonCollider2D savedMapBoundary = GameObject.Find(saveData.mapBoundary).GetComponent<PolygonCollider2D>();
            FindObjectOfType<CinemachineConfiner2D>().m_BoundingShape2D = savedMapBoundary;

            MapController_Manual.Instance?.HighlightArea(saveData.mapBoundary);
            MapController_Dynamic.Instance?.GenerateMap(savedMapBoundary);

            hotbarController.SetHotbarItems(saveData.hotbarSaveData);
        }
        else
        {
            SaveGame();
        }

        MapController_Dynamic.Instance?.GenerateMap();
    }
}