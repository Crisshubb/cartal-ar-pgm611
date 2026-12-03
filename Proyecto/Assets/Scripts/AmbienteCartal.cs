using UnityEngine;

public sealed class AmbienteCartal : MonoBehaviour
{
    public SpriteRenderer brilloIzquierdo, brilloDerecho;
    public Sprite mota;
    private readonly SpriteRenderer[] motas = new SpriteRenderer[14];
    private readonly SpriteRenderer[] destellos = new SpriteRenderer[8];
    private readonly Vector3[] origenes = new Vector3[2];
    private Color color;
    private float tiempo;
    private float destelloRestante;
    private int sala;

    private void Awake() => PrepararMotas();

    private void PrepararMotas()
    {
        if (motas[0] != null) return;
        for (int i = 0; i < motas.Length; i++) motas[i] = CrearMota("Mota ambiental", -4);
        for (int i = 0; i < destellos.Length; i++)
        {
            destellos[i] = CrearMota("Destello de pareja", 7);
            destellos[i].enabled = false;
        }
    }

    private SpriteRenderer CrearMota(string nombre, int orden)
    {
        var objeto = new GameObject(nombre);
        objeto.transform.SetParent(transform, false);
        var renderer = objeto.AddComponent<SpriteRenderer>();
        renderer.sprite = mota;
        renderer.sortingOrder = orden;
        return renderer;
    }

    public void CambiarSala(int nivel)
    {
        PrepararMotas();
        sala = nivel;
        color = GuardianCartal.Tintes[nivel];
        tiempo = 0;
        destelloRestante = 0;
        foreach (SpriteRenderer destello in destellos) destello.enabled = false;
        Dibujar();
    }

    public void Celebrar(Vector3 primera, Vector3 segunda)
    {
        if (PreferenciasCartal.MovimientoReducido) return;
        origenes[0] = primera;
        origenes[1] = segunda;
        destelloRestante = 0.42f;
        DibujarDestellos();
    }

    private void Update()
    {
        if (!PreferenciasCartal.MovimientoReducido) tiempo += Time.unscaledDeltaTime;
        Dibujar();
        if (destelloRestante <= 0) return;
        destelloRestante = Mathf.Max(0, destelloRestante - Time.unscaledDeltaTime);
        DibujarDestellos();
    }

    private void Dibujar()
    {
        Color luz = color;
        luz.a = 0.20f + Mathf.Sin(tiempo * 1.9f) * 0.055f;
        brilloIzquierdo.color = luz;
        luz.a = 0.20f + Mathf.Sin(tiempo * 2.4f + 1.8f) * 0.055f;
        brilloDerecho.color = luz;
        for (int i = 0; i < motas.Length; i++)
        {
            float velocidad = sala == 0 ? 0.14f : sala == 1 ? 0.08f : 0.052f;
            float t = Mathf.Repeat(tiempo * (velocidad + (i % 4) * 0.021f) + i * 0.137f, 1);
            float x = (i % 2 == 0 ? -1 : 1) * (1.63f + (i % 5) * 0.075f);
            float y = sala == 0 ? -1.9f + t * 3.85f : sala == 1 ? 1.95f - t * 3.85f : -1.85f + Mathf.Repeat(i * 0.37f, 1) * 3.7f;
            motas[i].transform.localPosition = new Vector3(x + Mathf.Sin(t * 6.28f + i) * 0.09f, y, -0.07f);
            motas[i].transform.localScale = Vector3.one * (0.6f + (i % 4) * 0.20f);
            luz.a = Mathf.Sin(t * Mathf.PI) * 0.68f;
            motas[i].color = luz;
        }
    }

    private void DibujarDestellos()
    {
        float vida = destelloRestante / 0.42f;
        for (int i = 0; i < destellos.Length; i++)
        {
            SpriteRenderer destello = destellos[i];
            float angulo = (i % 4 + 0.5f) * Mathf.PI * 0.5f;
            Vector3 radial = new Vector3(Mathf.Cos(angulo), Mathf.Sin(angulo), 0);
            destello.transform.localPosition = origenes[i / 4] + radial * Mathf.Lerp(0.46f, 0.1f, vida);
            destello.transform.localScale = Vector3.one * Mathf.Lerp(0.3f, 1, vida);
            destello.color = new Color(color.r, color.g, color.b, vida);
            destello.enabled = vida > 0 && !PreferenciasCartal.MovimientoReducido;
        }
    }
}
