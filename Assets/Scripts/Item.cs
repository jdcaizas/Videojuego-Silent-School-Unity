using UnityEngine;
using UnityEngine.UI;

public class Item : MonoBehaviour
{
    public int ID;
    public string Name;
    public string pickupSound = "Pickup";

    public virtual void UseItem()
    {
        Debug.Log($"Using item: {Name}");
    }

    public virtual void PickUp()
    {
        PickupGlow glow = GetComponent<PickupGlow>();
        if (glow != null)
        {
            glow.StopGlow();
            Destroy(glow);
        }
        // Reproducir sonido de recogida
        if (!string.IsNullOrEmpty(pickupSound))
        {
            SoundEffectManager.Play(pickupSound);
        }

        // Mostrar UI de recogida (si existe)
        Sprite itemIcon = GetComponent<Image>().sprite;
        if (ItemPickupUIController.Instance != null)
        {
            ItemPickupUIController.Instance.ShowItemPickup(Name, itemIcon);
        }

        if (!string.IsNullOrEmpty(pickupSound))
            SoundEffectManager.Play(pickupSound);
    }
}