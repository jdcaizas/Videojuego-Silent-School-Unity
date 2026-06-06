using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// using UnityScript 0 references
public class MapController_Dynamic : MonoBehaviour
{
    [Header("UI References")]
    public RectTransform mapParent;
    public GameObject areaPrefab;
    public RectTransform playerIcon;

    [Header("Colours")]
    public Color defaultColour = Color.gray; //Areas on our map that we're not in
    public Color currentAreaColor = Color.green; //Active area colour

    [Header("Map Settings")]
    public GameObject mapBounds; //Parent of area colliders
    public PolygonCollider2D initialArea; //Initial starting area
    public float mapScale = 10f; //Adjust map size on UI
    private RectTransform mapRectTransform;

    private PolygonCollider2D[] mapAreas; //Children of MapBounds
    private Dictionary<string, RectTransform> uiAreas = new Dictionary<string, RectTransform>();

    public static MapController_Dynamic Instance { get; set; }

private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        mapAreas = mapBounds.GetComponentsInChildren<PolygonCollider2D>();
    }
    public void GenerateMap(PolygonCollider2D newCurrentArea = null)
    {
        ClearMap(); // Limpia los hijos anteriores
        PolygonCollider2D currentArea = newCurrentArea != null ? newCurrentArea : initialArea;

        foreach (PolygonCollider2D area in mapAreas)
        {
            bool isCurrent = (area == currentArea);
            CreateAreaUI(area, isCurrent);
        }

        // ✅ Centrar el mapa después de generarlo
        CenterMapOnParent();

        // Mover el icono del jugador al área actual
        MovePlayerIcon(currentArea.name);


    }

    private void CenterMapOnParent()
    {
        if (mapParent == null) return;

        RectTransform parentRect = mapParent.GetComponent<RectTransform>();
        if (parentRect == null) return;

        // Anclas al centro
        parentRect.anchorMin = new Vector2(0.5f, 0.5f);
        parentRect.anchorMax = new Vector2(0.5f, 0.5f);
        parentRect.pivot = new Vector2(0.5f, 0.5f);
        parentRect.anchoredPosition = Vector2.zero;

        // Opcional: ajustar tamaño (comenta si ya lo tienes)
        // parentRect.sizeDelta = new Vector2(800, 600);
    }


    private void ClearMap()
    {
        foreach (Transform child in mapParent)
        {
            Destroy(child.gameObject);
        }
        uiAreas.Clear(); 
    }

    private void CreateAreaUI(PolygonCollider2D area, bool isCurrent)
    {
        //Instatiate prefab for image
        GameObject areaImage = Instantiate(areaPrefab, mapParent);
        RectTransform rectTransform = areaImage.GetComponent<RectTransform>();

        //Get bounds
        Bounds bounds = area.bounds;

        //Scale UI image fit map and bounds
        rectTransform.sizeDelta = new Vector2(bounds.size.x * mapScale, bounds.size.y * mapScale);
        rectTransform.anchoredPosition = bounds.center * mapScale;

        //Set colour based on current or not
        areaImage.GetComponent<Image>().color = isCurrent ? currentAreaColor : defaultColour;

        //Add to dictionary
        uiAreas[area.name] = rectTransform;
    }

    public void UpdateCurrentArea(string newCurrentArea)
    {
        //Update Colour
        foreach (KeyValuePair<string, RectTransform> area in uiAreas)
        {
            area.Value.GetComponent<Image>().color = area.Key == newCurrentArea ? currentAreaColor : defaultColour;
        }


        MovePlayerIcon(newCurrentArea);
    }

    private void MovePlayerIcon(string newCurrentArea)
    {
        if (uiAreas.TryGetValue(newCurrentArea, out RectTransform areaUI))
        {
            // If current area was found set the icon position to center of area
            playerIcon.anchoredPosition = areaUI.anchoredPosition;
        }
    }

    internal void UpdateCurrentArea(PolygonCollider2D mapBoundry, string name)
    {
        throw new NotImplementedException();
    }
}   