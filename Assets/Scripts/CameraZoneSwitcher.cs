using UnityEngine;
using Cinemachine;

public class CameraZoneSwitcher : MonoBehaviour
{
    public CinemachineConfiner2D confiner;
    public Collider2D newBounds;   // El collider que delimita la cámara y da nombre al área

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            confiner.m_BoundingShape2D = newBounds;
            confiner.InvalidateCache();

            // Usamos el nombre del collider de los nuevos límites como identificador del área
            MapController_Dynamic.Instance?.UpdateCurrentArea(newBounds.gameObject.name);
        }
    }
}