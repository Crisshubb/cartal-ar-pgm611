using UnityEngine;

public sealed class PreferenciasCartal : MonoBehaviour
{
    private const string ClaveVolumen = "Cartal.Volumen";
    private const string ClaveMovimiento = "Cartal.MovimientoReducido";
    public UnityEngine.UI.Slider volumen;
    public UnityEngine.UI.Text porcentaje, valorMovimiento;
    public static bool MovimientoReducido { get; private set; }

    private void Awake()
    {
        float valor = PlayerPrefs.GetFloat(ClaveVolumen, 0.8f);
        MovimientoReducido = PlayerPrefs.GetInt(ClaveMovimiento, 0) == 1;
        volumen.SetValueWithoutNotify(valor);
        MostrarVolumen(valor);
        ActualizarMovimiento();
    }

    public void CambiarVolumen(float valor)
    {
        MostrarVolumen(valor);
        PlayerPrefs.SetFloat(ClaveVolumen, valor);
    }

    private void MostrarVolumen(float valor)
    {
        AudioListener.volume = valor;
        porcentaje.text = Mathf.RoundToInt(valor * 100) + "%";
    }

    public void CambiarMovimiento()
    {
        MovimientoReducido = !MovimientoReducido;
        PlayerPrefs.SetInt(ClaveMovimiento, MovimientoReducido ? 1 : 0);
        ActualizarMovimiento();
    }

    private void ActualizarMovimiento() => valorMovimiento.text = MovimientoReducido ? "MOVIMIENTO REDUCIDO  ·  SÍ" : "MOVIMIENTO REDUCIDO  ·  NO";
}
