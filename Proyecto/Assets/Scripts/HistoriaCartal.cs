using UnityEngine;

public class HistoriaCartal : MonoBehaviour
{
    public GameObject panel;
    public UnityEngine.UI.Image retrato, luma;
    public UnityEngine.UI.Text dialogo, epilogo, pistaTexto, interlocutor;
    public CanvasGroup voz;
    public UnityEngine.UI.Button pista;
    public Sprite[] personajes;

    private static readonly string[] Entrada = {
        "Perdí mi nombre entre estas cartas. ¿Me ayudas a encontrarlo?",
        "Los libros hablan de un Guardián. Te dejo mirar las cartas antes de empezar.",
        "Este tesoro tiene dueño. Demuéstrame que puedes proteger su sello."
    };
    private static readonly string[] Salida = {
        "Nilo recuerda su nombre. La Cripta te entrega su sello.",
        "Inés abre una página secreta. El dibujo del Guardián lleva tres sellos.",
        "Bruno abre su tapa. Dentro guardaba el sello de la Cámara."
    };
    private static readonly string[] Pistas = {
        "Si dos cartas no coinciden, recuerda en qué fila estaba cada símbolo.",
        "Memoriza los símbolos de una fila antes de pasar a la siguiente.",
        "Recorre el tablero por filas. Es fácil olvidar las cartas de las esquinas."
    };
    private static readonly string[] Personajes = { "Nilo", "Inés", "Bruno" };
    private float celebracion, aparicion;

    public void Entrar(int nivel, bool camara)
    {
        panel.SetActive(true);
        retrato.sprite = personajes[camara ? 3 : nivel];
        retrato.color = camara ? Color.white : Color.Lerp(Color.white, GuardianCartal.Tintes[nivel], 0.35f);
        Hablar(camara ? "Luma" : Personajes[nivel], camara ? "Cada pareja lanza un rayo. Tres errores cargan el ataque del Guardián." : Entrada[nivel]);
        pistaTexto.text = !camara && nivel == 1 ? "VISTAZO" : "PISTA";
        pista.interactable = true;
    }

    public void MostrarPista(int nivel) => Hablar(nivel == 1 ? "Inés" : "Luma", Pistas[nivel]);

    public void Hablar(string nombre, string texto)
    {
        interlocutor.text = nombre.ToUpperInvariant();
        dialogo.text = texto;
        aparicion = PreferenciasCartal.MovimientoReducido ? 1 : 0;
        voz.alpha = Mathf.Lerp(0.45f, 1, aparicion);
        Celebrar();
    }

    public void MostrarEstadoLuma(bool desbloqueada, bool usada)
    {
        pistaTexto.text = usada ? "Sin carga" : desbloqueada ? "Invocar" : "Requisito";
        pista.interactable = !usada;
    }

    public void Celebrar() => celebracion = 0.5f;

    public void MostrarEpilogo(int nivel, bool camara)
    {
        epilogo.text = camara ? "El Guardián reconoce a Luma. Los tres sellos vuelven a brillar juntos."
            : Salida[nivel];
    }

    private void Update()
    {
        if (!panel.activeInHierarchy) return;
        if (aparicion < 1)
        {
            aparicion = PreferenciasCartal.MovimientoReducido ? 1 : Mathf.Min(1, aparicion + Time.unscaledDeltaTime * 5);
            voz.alpha = Mathf.Lerp(0.45f, 1, aparicion);
        }
        celebracion = Mathf.Max(0, celebracion - Time.unscaledDeltaTime);
        float altura = PreferenciasCartal.MovimientoReducido ? 0 : Mathf.Sin(Time.unscaledTime * 3f) * 4 + Mathf.Sin(celebracion * Mathf.PI * 2) * 12;
        luma.rectTransform.localScale = Vector3.one * (1f + (PreferenciasCartal.MovimientoReducido ? 0 : celebracion * 0.25f));
        luma.rectTransform.anchoredPosition = new Vector2(0, altura);
    }
}
