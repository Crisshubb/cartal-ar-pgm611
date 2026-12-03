using UnityEngine;

public sealed class PantallaCartal : MonoBehaviour
{
    public RectTransform contenido;
    public CanvasGroup grupo;
    private float tiempo;

    private void OnEnable()
    {
        tiempo = PreferenciasCartal.MovimientoReducido ? 1f : 0f;
        Aplicar();
    }

    private void OnDisable()
    {
        tiempo = 1;
        Aplicar();
    }

    public void MostrarAhora()
    {
        tiempo = 1;
        Aplicar();
    }

    private void Update()
    {
        if (tiempo >= 1) return;
        tiempo = PreferenciasCartal.MovimientoReducido ? 1 : Mathf.Min(1, tiempo + Time.unscaledDeltaTime / 0.28f);
        Aplicar();
    }

    private void Aplicar()
    {
        if (grupo == null || contenido == null) return;
        float avance = 1 - (1 - tiempo) * (1 - tiempo) * (1 - tiempo);
        grupo.alpha = avance;
        contenido.localScale = Vector3.one * Mathf.Lerp(0.974f, 1f, avance);
    }
}
