using UnityEngine;

public class RoomTrigger : MonoBehaviour
{
    public string roomName;        // Ej: "Aula", "Pasillo", "Biblioteca"
    public RoomNameDisplay display; // Arrastrar el objeto que tiene el script RoomNameDisplay

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            display.ShowRoomName(roomName);
        }
    }

    // Si usas Collider 3D, usa OnTriggerEnter(Collider other)
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            display.ShowRoomName(roomName);
        }
    }
}