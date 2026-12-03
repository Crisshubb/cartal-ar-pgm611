using UnityEngine; // Permite utilizar los objetos y componentes de Unity.

// Representa una carta: su pareja, su dibujo y su estado actual.
public class Carta : MonoBehaviour
{
    public SpriteRenderer dibujo; // Componente que muestra el dibujo de la carta.
    public Sprite reverso; // Imagen visible cuando la carta está oculta.
    public Sprite frente; // Imagen que identifica a la pareja de la carta.
    public int pareja; // Número de pareja: 0 = calavera, 1 = poción roja, 2 = espada, 3 = poción azul.
    public bool revelada; // Indica si actualmente podemos ver el frente.
    public bool encontrada; // Indica si su pareja ya fue completada.
    private float giro, brillo;
    private static readonly Color Acierto = new Color(0.76f, 1f, 0.85f);

    public void Preparar(int numero, Sprite imagen) // Asigna una pareja al empezar una partida.
    {
        pareja = numero; // Guarda el identificador recibido.
        frente = imagen; // Guarda el dibujo recibido.
        encontrada = false; // La carta todavía no pertenece a una pareja completada.
        revelada = false;
        giro = brillo = 0;
        dibujo.color = Color.white;
        dibujo.sprite = reverso;
        dibujo.transform.localScale = Vector3.one;
    }

    public void Revelar() // Muestra el símbolo de esta carta.
    {
        revelada = true; // Marca la carta como descubierta.
        Girar();
        dibujo.color = Color.white;
    }

    public void Ocultar() // Vuelve a mostrar el reverso.
    {
        revelada = false; // Marca la carta como oculta.
        Girar();
    }

    public void MarcarPareja() // Conserva descubierta una carta acertada.
    {
        encontrada = true; // Impide volver a seleccionar esta carta.
        brillo = PreferenciasCartal.MovimientoReducido ? 0f : 0.32f;
        dibujo.color = Acierto;
    }

    public void Amenazar() => dibujo.color = new Color32(239, 161, 105, 255);
    public void Oscurecer() => dibujo.color = new Color32(105, 89, 134, 255);
    public void QuitarAmenaza() => dibujo.color = encontrada ? Acierto : Color.white;

    private void Girar()
    {
        if (PreferenciasCartal.MovimientoReducido)
        {
            dibujo.sprite = revelada ? frente : reverso;
            dibujo.transform.localScale = Vector3.one;
            giro = 0;
        }
        else giro = 0.18f;
    }

    private void Update()
    {
        if (giro <= 0 && brillo <= 0) return;
        float dt = Time.unscaledDeltaTime;
        giro = Mathf.Max(0, giro - dt);
        brillo = Mathf.Max(0, brillo - dt);
        if (giro <= 0.09f) dibujo.sprite = revelada ? frente : reverso;
        float ancho = Mathf.Max(0.08f, Mathf.Abs(giro - 0.09f) / 0.09f);
        float pulso = 1 + Mathf.Sin(brillo / 0.32f * Mathf.PI) * 0.12f;
        dibujo.transform.localScale = new Vector3(ancho * pulso, pulso, 1);
    }
}
