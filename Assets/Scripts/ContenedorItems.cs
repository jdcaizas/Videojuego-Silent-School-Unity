using UnityEngine;
using UnityEngine.UI;

public class ContenedorItems : MonoBehaviour
{
    [Header("Referencias UI")]
    public GameObject imagenNota;
    public GameObject imagenLlave;
    public Button btnCerrar;

    [Header("Datos")]
    public string mensajeNota = "Nota #3: Los profesores ocultaron algo...";
    public string nombreLlave = "Llave Maestra";

    [Header("Prefabs para inventario")]
    public GameObject prefabNota;   // Arrastra el prefab de la nota (ItemNota)
    public GameObject prefabLlave;  // Arrastra el prefab de la llave (ItemLlave)

    private bool notaTomada = false;
    private bool llaveTomada = false;

    void Start()
    {
        gameObject.SetActive(false);
        // Si prefieres asignar eventos por código, descomenta lo siguiente:
        // if (imagenNota != null && imagenNota.GetComponent<Button>() != null)
        //     imagenNota.GetComponent<Button>().onClick.AddListener(TomarNota);
        // if (imagenLlave != null && imagenLlave.GetComponent<Button>() != null)
        //     imagenLlave.GetComponent<Button>().onClick.AddListener(TomarLlave);
        // if (btnCerrar != null)
        //     btnCerrar.onClick.AddListener(Cerrar);
    }

    public void TomarNota()
    {
        if (notaTomada) return;
        notaTomada = true;

        MensajeUI.Instance?.MostrarTexto(mensajeNota, 4f);
        SoundEffectManager.Play("Nota");

        // Añadir al inventario usando el prefab
        if (InventoryController.Instance != null && prefabNota != null)
            InventoryController.Instance.AddItem(prefabNota);
        else
            Debug.LogWarning("No se pudo añadir nota al inventario: falta prefabNota o InventoryController");

        // Opcional: notificación flotante (si aún la quieres, pero sin sprite)
        // ItemPickupUIController.Instance?.ShowItemPickup("Nota #3", null);

        if (imagenNota != null)
            imagenNota.SetActive(false);
    }

    public void TomarLlave()
    {
        if (llaveTomada) return;
        llaveTomada = true;

        MensajeUI.Instance?.MostrarTexto($"Has encontrado: {nombreLlave}", 2f);
        SoundEffectManager.Play("Pickup");

        // Añadir al inventario
        if (InventoryController.Instance != null && prefabLlave != null)
            InventoryController.Instance.AddItem(prefabLlave);
        else
            Debug.LogWarning("No se pudo añadir llave al inventario: falta prefabLlave o InventoryController");

        if (GameManager.Instance != null)
            GameManager.Instance.llaveMaestra = true;

        if (imagenLlave != null)
            imagenLlave.SetActive(false);
    }

    public void Cerrar()
    {
        SoundEffectManager.Play("DrawerClose");
        gameObject.SetActive(false);
    }
}