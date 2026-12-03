using UnityEngine;

public sealed class MedidoresCartal : MonoBehaviour
{
    public UnityEngine.UI.Image[] corazones, marcas, segmentos;
    public UnityEngine.UI.Text puntos;
    public Sprite corazonEntero, corazonRoto;
    private int vidaSurco, vidaJugador, carga;
    private Color color;
    private float pulso, pulsoVida;
    private int corazonHerido = -1;

    public void Dibujar(int vida, int total, int corazonesActivos, int marcasActivas, Color tono, bool golpe)
    {
        if (vida < vidaSurco) pulsoVida = 0.26f;
        else if (vida > vidaSurco) pulsoVida = 0;
        if (golpe)
        {
            corazonHerido = corazonesActivos;
            pulso = 0.48f;
        }
        else if (corazonesActivos > vidaJugador)
        {
            corazonHerido = -1;
            pulso = 0;
        }
        vidaSurco = vida;
        vidaJugador = corazonesActivos;
        carga = marcasActivas;
        color = tono;
        puntos.text = vida + " / " + total;
        ActualizarIconos();
    }

    private void Update()
    {
        if (pulso <= 0 && pulsoVida <= 0) return;
        pulso = Mathf.Max(0, pulso - Time.unscaledDeltaTime);
        pulsoVida = Mathf.Max(0, pulsoVida - Time.unscaledDeltaTime);
        ActualizarIconos();
    }

    private void ActualizarIconos()
    {
        Color inactivo = new Color32(84, 65, 102, 255);
        for (int i = 0; i < segmentos.Length; i++)
        {
            float brillo = i == vidaSurco && !PreferenciasCartal.MovimientoReducido ? pulsoVida / 0.26f : 0;
            segmentos[i].color = i < vidaSurco ? Color.Lerp(color, Color.white, (i % 3) * 0.08f)
                : Color.Lerp(inactivo, Color.white, brillo * 0.75f);
        }
        for (int i = 0; i < marcas.Length; i++)
            marcas[i].color = i < carga ? new Color32(243, 169, 122, 255) : inactivo;
        for (int i = 0; i < corazones.Length; i++)
        {
            UnityEngine.UI.Image corazon = corazones[i];
            corazon.sprite = i < vidaJugador ? corazonEntero : corazonRoto;
            corazon.color = Color.Lerp(Color.white, new Color32(255, 115, 144, 255), i == corazonHerido ? pulso / 0.48f : 0);
            float escala = i == corazonHerido && !PreferenciasCartal.MovimientoReducido ? 1 + 0.15f * Mathf.Sin(Mathf.PI * pulso / 0.48f) : 1;
            corazon.rectTransform.localScale = Vector3.one * escala;
        }
    }
}
