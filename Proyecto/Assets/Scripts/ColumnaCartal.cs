using UnityEngine;

[ExecuteAlways]
public sealed class ColumnaCartal : MonoBehaviour
{
    private void OnEnable() => Ajustar();
    private void OnRectTransformDimensionsChange() => Ajustar();

    private void Ajustar()
    {
        if (transform is not RectTransform columna || transform.parent is not RectTransform marco) return;
        float ancho = Mathf.Max(0, Mathf.Min(marco.rect.width, marco.rect.height * 0.72f));
        if (Mathf.Abs(columna.sizeDelta.x - ancho) > 0.1f) columna.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, ancho);
    }
}
