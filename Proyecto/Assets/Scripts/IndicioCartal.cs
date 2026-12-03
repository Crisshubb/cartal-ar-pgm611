using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class IndicioCartal : MonoBehaviour
{
    public UnityEngine.UI.Text texto;
    public Color normal = Color.white;
    public Color acento = Color.white;
    private string anterior;
    private float transcurrido;

    private void OnEnable() => anterior = null;

    private void LateUpdate()
    {
        if (texto.text != anterior)
        {
            anterior = texto.text;
            transcurrido = 0;
        }
        transcurrido += Time.unscaledDeltaTime;
        float fuerza = PreferenciasCartal.MovimientoReducido ? 0 : Mathf.Max(0, 1 - transcurrido * 4);
        texto.color = Color.Lerp(normal, acento, fuerza);
        texto.rectTransform.localScale = Vector3.one * (1 + fuerza * 0.035f);
    }
}
