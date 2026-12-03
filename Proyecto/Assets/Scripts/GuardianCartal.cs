using UnityEngine;

public class GuardianCartal : MonoBehaviour
{
    public const int Fases = 3;
    public const int CorazonesMaximos = 3;
    public const int CargaMaxima = 3;
    public Sprite[] poses;
    public Sprite trazo;
    public SpriteRenderer figura;
    public GameObject indicador;
    public MedidoresCartal medidores;
    public UnityEngine.UI.Text estado;
    public AudioClip impacto, onda, final;
    public AudioSource musica;

    public static readonly Color[] Tintes = {
        new Color32(190, 146, 246, 255), new Color32(109, 215, 230, 255), new Color32(250, 201, 111, 255)
    };
    private static readonly string[] Nombres = { "EL DESPERTAR", "EL CONTRAATAQUE", "EL ÚLTIMO SELLO" };
    private const int TrazosPorRayo = 5;
    private const float DuracionRayo = 0.4f;
    private readonly SpriteRenderer[] rayos = new SpriteRenderer[2 * TrazosPorRayo];
    private readonly Carta[] amenazadas = new Carta[2];
    private AudioSource efectos;
    private Vector3 centro;
    private float tiempoRayo, tiempoOnda, aparicion, derrota;
    private int vidaMaxima;
    private Vector3 escala;
    private bool liberado;
    private bool contraatacando;
    public int Vida { get; private set; }
    public int Fase { get; private set; }
    public int Corazones { get; private set; }
    public int Carga { get; private set; }

    private void Awake()
    {
        centro = figura.transform.localPosition;
        escala = figura.transform.localScale;
        for (int i = 0; i < rayos.Length; i++)
        {
            var segmento = new GameObject("Trazo del sello");
            segmento.transform.SetParent(figura.transform.parent, false);
            rayos[i] = segmento.AddComponent<SpriteRenderer>();
            rayos[i].sprite = trazo;
            rayos[i].sortingOrder = 9;
            rayos[i].enabled = false;
        }
    }

    public void Empezar(int parejas, AudioSource sonido)
    {
        efectos = sonido;
        vidaMaxima = parejas;
        Vida = parejas;
        Corazones = CorazonesMaximos;
        liberado = false;
        derrota = 0;
        musica.Play();
        figura.gameObject.SetActive(true);
        indicador.SetActive(true);
        PrepararFase(0);
    }

    public void PrepararFase(int fase)
    {
        Fase = fase;
        Carga = fase == Fases - 1 ? 1 : 0;
        if (fase > 0) Corazones = Mathf.Min(CorazonesMaximos, Corazones + 1);
        contraatacando = false;
        figura.sprite = poses[fase];
        figura.color = Color.white;
        figura.transform.localPosition = centro;
        aparicion = 0.42f;
        figura.transform.localScale = escala * 0.86f;
        musica.pitch = 1 + fase * 0.06f;
        LimpiarOnda();
        ActualizarIndicador();
    }

    public bool Vela(Carta carta)
    {
        return tiempoOnda > 0 && tiempoOnda <= 1.35f && (amenazadas[0] == carta || amenazadas[1] == carta)
            && !carta.revelada;
    }

    public bool EnSombra(Carta carta) => tiempoOnda > 0 && (amenazadas[0] == carta || amenazadas[1] == carta);

    public bool RegistrarError()
    {
        Carga++;
        contraatacando = Carga >= CargaMaxima;
        if (contraatacando) efectos.PlayOneShot(onda);
        ActualizarIndicador();
        return contraatacando;
    }

    public void DescargarAtaque()
    {
        Corazones = Mathf.Max(0, Corazones - 1);
        Carga = 0;
        contraatacando = false;
        Trazar(centro, new Vector3(-0.88f, -1.75f, -0.28f), 0, new Color32(242, 105, 151, 255));
        Trazar(centro, new Vector3(0.88f, -1.75f, -0.28f), TrazosPorRayo, new Color32(242, 105, 151, 255));
        tiempoRayo = DuracionRayo;
        efectos.PlayOneShot(impacto);
        ActualizarIndicador(true);
    }

    public void Golpear(Carta primera, Carta segunda, Carta[] cartas, int parejasEnFase)
    {
        Vida--;
        Lanzar(primera.transform.localPosition, 0);
        Lanzar(segunda.transform.localPosition, TrazosPorRayo);
        tiempoRayo = DuracionRayo;
        efectos.PlayOneShot(impacto);
        if (Fase == 1 && parejasEnFase == 2)
        {
            int cantidad = 0;
            foreach (Carta carta in cartas)
            {
                if (carta.revelada) continue;
                amenazadas[cantidad++] = carta;
                carta.Amenazar();
                if (cantidad == amenazadas.Length) break;
            }
            tiempoOnda = 2.1f;
            efectos.PlayOneShot(onda);
        }
        ActualizarIndicador();
    }

    private void Lanzar(Vector3 inicio, int indice)
    {
        Vector3 fin = centro + new Vector3(0, -0.12f, 0);
        Trazar(inicio, fin, indice, Tintes[Fase]);
    }

    private void Trazar(Vector3 inicio, Vector3 fin, int indice, Color color)
    {
        inicio.z = fin.z = -0.28f;
        Vector3 normal = Vector3.Cross(fin - inicio, Vector3.forward).normalized;
        Vector3 previo = inicio;
        for (int i = 0; i < TrazosPorRayo; i++)
        {
            float t = (i + 1f) / TrazosPorRayo;
            Vector3 punto = Vector3.Lerp(inicio, fin, t);
            if (i + 1 < TrazosPorRayo) punto += normal * (i % 2 == 0 ? 0.11f : -0.11f);
            Vector3 tramo = punto - previo;
            SpriteRenderer segmento = rayos[indice + i];
            segmento.transform.localPosition = (previo + punto) * 0.5f;
            segmento.transform.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(tramo.y, tramo.x) * Mathf.Rad2Deg);
            segmento.transform.localScale = new Vector3((tramo.magnitude + 0.035f) / trazo.bounds.size.x, 1.65f, 1);
            segmento.color = color;
            segmento.enabled = true;
            previo = punto;
        }
    }

    public void Avanzar(float delta)
    {
        if (aparicion > 0)
        {
            aparicion = Mathf.Max(0, aparicion - delta);
            figura.transform.localScale = PreferenciasCartal.MovimientoReducido ? escala : escala * Mathf.Lerp(0.86f, 1, 1 - aparicion / 0.42f);
        }
        if (liberado)
        {
            derrota = Mathf.Min(1, derrota + delta * 1.65f);
            figura.transform.localScale = PreferenciasCartal.MovimientoReducido ? escala : escala * Mathf.Lerp(1, 0.83f, derrota);
            figura.color = new Color(1, 0.93f, 0.76f, Mathf.Lerp(1, 0.45f, derrota));
            return;
        }
        if (tiempoRayo > 0)
        {
            tiempoRayo = Mathf.Max(0, tiempoRayo - delta);
            float fuerza = tiempoRayo / DuracionRayo;
            foreach (SpriteRenderer rayo in rayos)
            {
                Color color = rayo.color;
                color.a = fuerza;
                rayo.color = color;
                rayo.enabled = fuerza > 0;
            }
            figura.color = Color.Lerp(Color.white, Tintes[Fase], fuerza);
            figura.transform.localPosition = PreferenciasCartal.MovimientoReducido ? centro : centro + Vector3.right * Mathf.Sin(fuerza * 28) * fuerza * 0.10f;
        }
        else
            figura.transform.localPosition = PreferenciasCartal.MovimientoReducido ? centro : centro + Vector3.up * Mathf.Sin(Time.unscaledTime * 2f) * 0.034f;

        if (tiempoOnda <= 0) return;
        float anterior = tiempoOnda;
        tiempoOnda = Mathf.Max(0, tiempoOnda - delta);
        if (anterior > 1.35f && tiempoOnda <= 1.35f)
        {
            foreach (Carta carta in amenazadas)
                if (carta != null && !carta.revelada) carta.Oscurecer();
            ActualizarIndicador();
        }
        if (tiempoOnda == 0)
        {
            LimpiarOnda();
            ActualizarIndicador();
        }
    }

    private void LimpiarOnda()
    {
        for (int i = 0; i < amenazadas.Length; i++)
        {
            if (amenazadas[i] != null) amenazadas[i].QuitarAmenaza();
            amenazadas[i] = null;
        }
        tiempoOnda = 0;
    }

    private void ActualizarIndicador(bool golpe = false)
    {
        string nombre = tiempoOnda <= 0 ? Nombres[Fase] : tiempoOnda > 1.35f ? "SE ACERCA UNA SOMBRA" : "CARTAS OSCURECIDAS";
        estado.text = contraatacando ? "EL GUARDIÁN ATACA" : nombre;
        medidores.Dibujar(Vida, vidaMaxima, Corazones, Carga, Tintes[Fase], golpe);
    }

    public void DerrotoJugador()
    {
        musica.Stop();
        LimpiarOnda();
        estado.text = "EL GUARDIÁN RESISTE";
    }

    public void Vencido()
    {
        liberado = true;
        musica.Stop();
        ApagarRayos();
        estado.text = "GUARDIÁN LIBERADO";
        efectos.PlayOneShot(final);
    }

    public void Detener()
    {
        musica.Stop();
        LimpiarOnda();
        ApagarRayos();
        figura.gameObject.SetActive(false);
        indicador.SetActive(false);
    }

    private void ApagarRayos()
    {
        tiempoRayo = 0;
        foreach (SpriteRenderer rayo in rayos) rayo.enabled = false;
    }
}
