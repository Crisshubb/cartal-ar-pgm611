using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public sealed class ZonaSeguraCartal : MonoBehaviour
{
    private RectTransform area;
    private Rect ultimo;
    private Vector2Int pantalla;

    private void Awake() => area = GetComponent<RectTransform>();

    private void LateUpdate()
    {
        Vector2Int dimensiones = new Vector2Int(Screen.width, Screen.height);
        Rect segura = Screen.safeArea;
        if (dimensiones.x <= 0 || dimensiones.y <= 0 || segura.width <= 0 || segura.height <= 0
            || (dimensiones == pantalla && segura == ultimo)) return;
        pantalla = dimensiones;
        ultimo = segura;
        area.anchorMin = new Vector2(segura.xMin / dimensiones.x, segura.yMin / dimensiones.y);
        area.anchorMax = new Vector2(segura.xMax / dimensiones.x, segura.yMax / dimensiones.y);
        area.offsetMin = area.offsetMax = Vector2.zero;
    }
}
