using System.Collections; // Permite usar IEnumerator para esperar entre acciones.
using System.Linq;
using UnityEngine; // Permite usar componentes, colores y transformaciones.
using UnityEngine.UI; // Permite actualizar textos y botones del menú.

// Controla el menú, compara cuatro parejas y guarda el mejor tiempo en este dispositivo.
[System.Serializable]
public class NivelCartal
{
    public string nombre, marcador, resultado;
    public Sprite[] dibujos;
    public Sprite fondo, premio;
}

public class JuegoMemoria : MonoBehaviour
{
    public NivelCartal[] niveles;
    public int nivelActual;
    public GameObject selector;
    public GameObject modos;
    public Text estadoAR;
    public Button botonAR;
    public Text progreso, tituloNivel, tituloVictoria;
    public Text[] resumenNiveles;
    public SpriteRenderer fondoTablero, premio;
    public Sprite fondoCamara;
    public GameObject interiorSalida;
    public GuardianCartal guardian;
    public HistoriaCartal historia;
    public AmbienteCartal ambiente;
    public GameObject pausa, ajustes, coleccion, derrota;
    public UnityEngine.UI.Text resumenDerrota, estadoLumaColeccion;
    private bool pausado;
    private bool ajustesDesdePausa;
    public UnityEngine.UI.Button entrarCamara, entrarCamaraAR;
    public UnityEngine.UI.Button cambiarImagen;
    public UnityEngine.UI.Text estadoCamara, siguienteVictoria;
    public UnityEngine.UI.Image[] iconosSellos, ranurasSellos, sellosInicio;
    public UnityEngine.UI.Image[] sellosColeccion;
    public UnityEngine.UI.Text[] notasColeccion;
    public const string ClaveFinal = "Cartal.Guardian.Vencido";
    public const string ClaveTiempoFinal = "Cartal.Guardian.MejorTiempo";
    public const string ClaveLuma = "Cartal.Luma.Ayuda";
    public const int MaxErroresParaLuma = 3;
    public int ErroresPartida { get; private set; }
    public bool AyudaLumaDisponible => PlayerPrefs.GetInt(ClaveLuma, 0) == 1;
    public bool EsCamara { get; private set; }
    public bool CamaraDisponible => Completados == niveles.Length;
    public bool JuegoCompletado => PlayerPrefs.GetInt(ClaveFinal, 0) == 1;
    public int TotalParejas => dibujos.Length;
    public string ClaveTiempo(int nivel) => nivel == 0 ? "Cartal.MejorTiempo.4Parejas" : "Cartal.MejorTiempo.Nivel" + nivel;
    public int Completados => System.Linq.Enumerable.Count(niveles, n => PlayerPrefs.GetInt("Cartal.Sello." + n.marcador, 0) == 1);
    private string ClaveRecord => EsCamara ? ClaveTiempoFinal : ClaveTiempo(nivelActual);
    public Carta[] cartas; // Las ocho cartas colocadas en la escena.
    public Sprite[] dibujos; // Los cuatro dibujos disponibles, en el orden de sus identificadores.
    public MostrarTableroAR realidadAumentada; // Componente que muestra y selecciona el tablero.
    public GameObject menu; // Panel de inicio con Jugar, Acerca de y Salir.
    public GameObject acercaDe; // Panel que presenta al grupo, sus roles y su institución.
    public GameObject victoria; // Panel que aparece cuando se completa la partida.
    public GameObject hud; // Panel con las instrucciones y el contador durante el juego.
    public Text contador; // Texto que muestra cuántas parejas se encontraron.
    public Text mensaje; // Texto con el estado de la partida o de la cámara.
    public Text reloj; // Muestra el tiempo de la partida actual.
    public Text recordMenu; // Muestra el mejor tiempo en el menú.
    public Text recordHud; // Muestra el mejor tiempo durante la partida.
    public Text resumenVictoria; // Muestra el tiempo final y si se consiguió un récord.
    public Transform puerta; // Bisagra de la puerta que girará al ganar.
    public AudioSource sonido; // Componente que reproduce los efectos cortos.
    public AudioClip voltear; // Efecto al descubrir una carta.
    public AudioClip acierto; // Efecto al encontrar una pareja.
    public AudioClip ganar; // Efecto al completar las cuatro parejas.
    public bool jugando; // Indica si hay una partida activa.
    public bool resolviendo; // Bloquea la selección mientras se comparan dos cartas.
    public int parejasEncontradas; // Cuenta los aciertos, de cero a cuatro.
    public float tiempoPartida; // Acumula los segundos durante los que el tablero es visible.
    public float mejorTiempo; // Conserva el menor tiempo de una partida completada.
    private bool aplicacionPausada; // Impide contar tiempo cuando Android pausa el juego.
    private Carta primera; // Guarda la primera carta seleccionada.
    private Carta segunda; // Guarda la segunda carta seleccionada.
    private bool VistaTablero => realidadAumentada.tablero.activeSelf && !aplicacionPausada && !pausado;
    public bool PuedeBuscarImagen => !aplicacionPausada && !pausado;
    private bool vistazoUsado;
    private bool ayudaUsada;

    private void Start() // Unity llama a este método al iniciar la escena.
    {
        Application.targetFrameRate = Application.isMobilePlatform ? 30 : 60; // Reduce el consumo en celulares.
        mejorTiempo = PlayerPrefs.GetFloat(ClaveRecord, 0f); // Lee el récord guardado; cero significa que todavía no hay uno.
        VolverAlMenu(); // El juego comienza mostrando el menú.
    }

    private void Update() // Unity llama a este método una vez por fotograma.
    {
        if (EsCamara && VistaTablero)
            guardian.Avanzar(Time.unscaledDeltaTime);
        if (jugando && VistaTablero) // Cuenta tiempo solo mientras se puede observar el tablero.
        {
            tiempoPartida += Time.unscaledDeltaTime; // Añade segundos reales, incluidos los intentos fallidos.
            reloj.text = "TIEMPO " + FormatearTiempo(tiempoPartida); // Actualiza el cronómetro visible.
        }
    }

    private void OnApplicationPause(bool pausa) // Android avisa cuando la aplicación pasa al fondo o regresa.
    {
        aplicacionPausada = pausa; // Guarda si el cronómetro debe detenerse temporalmente.
    }

    public static string FormatearTiempo(float valor) // Convierte segundos en minutos, segundos y centésimas.
    {
        int centesimas = Mathf.FloorToInt(valor * 100f); // Descarta fracciones menores que una centésima.
        int minutos = centesimas / 6000; // Cada minuto contiene seis mil centésimas.
        int segundos = centesimas / 100 % 60; // Obtiene los segundos que quedan dentro del minuto.
        int fraccion = centesimas % 100; // Obtiene las centésimas restantes.
        return minutos.ToString("00") + ":" + segundos.ToString("00") + "." + fraccion.ToString("00"); // Devuelve un formato como 01:24.35.
    }

    private void ActualizarRecord() // Mantiene el mismo récord visible en el menú y en la partida.
    {
        string texto = mejorTiempo > 0f ? FormatearTiempo(mejorTiempo) : "--:--.--"; // Distingue un tiempo guardado de un récord todavía inexistente.
        recordMenu.text = "MEJOR TIEMPO " + texto; // Actualiza el menú.
        recordHud.text = "MEJOR " + texto;
        if (!EsCamara && nivelActual == 0 && !AyudaLumaDisponible)
            recordHud.text += "   ·   RETO DE LUMA " + ErroresPartida + " / " + MaxErroresParaLuma + " ERRORES";
    }

    public void Explorar()
    {
        VolverAlMenu();
        menu.SetActive(false);
        if (Application.platform == RuntimePlatform.Android)
        {
            modos.SetActive(true);
            estadoAR.text = "";
            botonAR.interactable = true;
        }
        else selector.SetActive(true);
    }

    public void SinCamara()
    {
        realidadAumentada.Detener();
        realidadAumentada.usarAR = false;
        modos.SetActive(false);
        menu.SetActive(false);
        selector.SetActive(true);
        ActualizarProgreso();
    }

    public void IniciarExploracionAR()
    {
        modos.SetActive(false);
        realidadAumentada.usarAR = true;
        hud.SetActive(true);
        tituloNivel.text = "BUSCA LOS TRES SELLOS";
        contador.text = "SELLOS " + Completados + " / 3";
        realidadAumentada.BuscarNivel();
    }

    public void EscanearOtraImagen()
    {
        if (!realidadAumentada.EsAR || EsCamara || realidadAumentada.buscandoNivel) return;
        StopAllCoroutines();
        jugando = resolviendo = pausado = false;
        primera = segunda = null;
        pausa.SetActive(false);
        victoria.SetActive(false);
        historia.panel.SetActive(false);
        hud.SetActive(true);
        tituloNivel.text = "BUSCA LOS TRES SELLOS";
        contador.text = "SELLOS " + Completados + " / " + niveles.Length;
        realidadAumentada.BuscarNivel(nivelActual);
    }

    public void Cripta() => ElegirNivel(0);
    public void Biblioteca() => ElegirNivel(1);
    public void Tesoro() => ElegirNivel(2);

    public void CamaraDeLosSellos()
    {
        if (!CamaraDisponible) return;
        realidadAumentada.usarAR = false;
        ComenzarCamara();
    }

    public void CamaraDeLosSellosAR()
    {
        if (CamaraDisponible) realidadAumentada.ComprobarCompatibilidadCamara();
    }

    public void IniciarCamaraAR()
    {
        if (!CamaraDisponible) return;
        realidadAumentada.usarAR = true;
        ComenzarCamara();
    }

    private void ComenzarCamara()
    {
        EsCamara = true;
        modos.SetActive(false);
        Jugar();
    }

    public void ElegirNivel(int indice)
    {
        if (indice < 0 || indice >= niveles.Length) return;
        EsCamara = false;
        nivelActual = indice;
        Jugar();
    }

    private void PrepararNivel(int fase)
    {
        NivelCartal nivel = niveles[EsCamara ? fase : nivelActual];
        dibujos = nivel.dibujos;
        tituloNivel.text = EsCamara ? "CÁMARA DE LOS SELLOS" : nivel.nombre.ToUpperInvariant();
        fondoTablero.sprite = EsCamara ? fondoCamara : nivel.fondo;
        premio.sprite = nivel.premio;
        premio.color = Color.white;
        premio.gameObject.SetActive(!EsCamara);
        interiorSalida.SetActive(!EsCamara);
        ambiente.CambiarSala(EsCamara ? fase : nivelActual);
        int cantidad = dibujos.Length * 2;
        var disponibles = realidadAumentada.tablero.GetComponentsInChildren<Carta>(true);
        var lista = new System.Collections.Generic.List<Carta>(disponibles);
        while (lista.Count < cantidad)
            lista.Add(Instantiate(disponibles[0], realidadAumentada.tablero.transform));
        cartas = lista.GetRange(0, cantidad).ToArray();
        int filas = cantidad / 4;
        for (int i = 0; i < lista.Count; i++)
        {
            Carta carta = lista[i];
            carta.gameObject.SetActive(i < cantidad);
            if (i >= cantidad) continue;
            carta.name = "Carta " + (i + 1);
            float escala = filas == 2 ? 1.1f : filas == 3 ? 0.87f : 0.68f;
            float alto = filas == 2 ? 1.32f : filas == 3 ? 0.93f : 0.72f;
            carta.transform.localPosition = new Vector3((i % 4 - 1.5f) * 0.9f, (filas == 2 ? 0.12f : 0.55f) - (i / 4) * alto, -0.12f);
            carta.transform.localScale = Vector3.one * escala;
        }
        Physics.SyncTransforms();
        selector.SetActive(false);
    }

    public void Jugar() // Se ejecuta cuando se pulsa Jugar o Volver a jugar.
    {
        StopAllCoroutines();
        pausado = false;
        pausa.SetActive(false);
        derrota.SetActive(false);
        PrepararNivel(0);
        mejorTiempo = PlayerPrefs.GetFloat(ClaveRecord, 0);
        if (EsCamara) guardian.Empezar(System.Linq.Enumerable.Sum(niveles, nivel => nivel.dibujos.Length), sonido);
        else guardian.Detener();
        vistazoUsado = false;
        ayudaUsada = false;
        ErroresPartida = 0;
        historia.Entrar(nivelActual, EsCamara);
        if (EsCamara) historia.MostrarEstadoLuma(AyudaLumaDisponible, ayudaUsada);
        primera = null; // Elimina la selección anterior de la primera carta.
        segunda = null; // Elimina la selección anterior de la segunda carta.
        parejasEncontradas = 0; // Reinicia el número de parejas completadas.
        resolviendo = false; // Permite seleccionar cartas.
        jugando = true; // Activa la partida.
        tiempoPartida = 0f; // Reinicia el cronómetro sin borrar el récord.
        reloj.text = "TIEMPO 00:00.00"; // Muestra el tiempo inicial antes de reconocer la imagen.
        ActualizarRecord(); // Conserva visible el récord de partidas anteriores.
        puerta.localRotation = Quaternion.identity; // Cierra la puerta.
        RepartirCartas();
        menu.SetActive(false); // Oculta el menú inicial.
        acercaDe.SetActive(false); // Cierra la información del grupo si estaba abierta.
        victoria.SetActive(false); // Oculta el panel de victoria.
        hud.SetActive(true); // Muestra las instrucciones de la partida.
        realidadAumentada.Comenzar(); // Activa la cámara AR o la vista de prueba en PC.
        Debug.Log("CARTAL_PARTIDA_INICIADA"); // Deja constancia del inicio para comprobar la aplicación.
    }

    private void RepartirCartas()
    {
        int[] orden = new int[TotalParejas * 2];
        for (int i = 0; i < orden.Length; i++) orden[i] = i / 2; // Crea dos cartas de cada dibujo, incluida la poción azul.
        for (int i = orden.Length - 1; i > 0; i--) // Mezcla la lista desde el final hacia el inicio.
        {
            int otra = Random.Range(0, i + 1); // Escoge una posición entre cero e i, incluidos.
            int guardado = orden[i]; // Conserva temporalmente el valor que vamos a intercambiar.
            orden[i] = orden[otra]; // Coloca el valor aleatorio en la posición actual.
            orden[otra] = guardado; // Completa el intercambio sin perder ningún valor.
        }
        for (int i = 0; i < cartas.Length; i++) // Recorre las ocho cartas de la escena.
        {
            cartas[i].Preparar(orden[i], dibujos[orden[i]]); // Asigna el dibujo mezclado y oculta la carta.
        }
        contador.text = "PAREJAS  0 / " + TotalParejas; // Reinicia el texto del contador.
    }

    public void PedirPista()
    {
        if (!jugando || pausado) return;
        if (EsCamara)
        {
            PedirAyudaLuma();
            return;
        }
        if (nivelActual == 0 && !AyudaLumaDisponible)
            historia.Hablar("Luma", "Completa la Cripta con 3 errores o menos y podré ayudarte contra el Guardián.");
        else historia.MostrarPista(nivelActual);
        if (nivelActual != 1 || vistazoUsado || resolviendo || primera != null || parejasEncontradas != 0 || !VistaTablero) return;
        vistazoUsado = true;
        historia.pista.interactable = false;
        StartCoroutine(Vistazo());
    }

    private void PedirAyudaLuma()
    {
        if (!AyudaLumaDisponible)
        {
            historia.Hablar("Luma", "Gánate mi ayuda en la Cripta. Complétala con 3 errores o menos.");
            return;
        }
        if (ayudaUsada || !VistaTablero || resolviendo || primera != null) return;
        Carta[] pareja = cartas.Where(carta => !carta.revelada && !guardian.EnSombra(carta))
            .GroupBy(carta => carta.pareja).FirstOrDefault(grupo => grupo.Count() == 2)?.ToArray();
        if (pareja == null)
        {
            historia.Hablar("Luma", "Espera a que pase la sombra. Te mostraré una pareja disponible.");
            return;
        }
        ayudaUsada = true;
        historia.MostrarEstadoLuma(true, ayudaUsada);
        historia.Hablar("Luma", "¡Mira estas dos cartas! Te dejo la pareja a ti.");
        StartCoroutine(MostrarParejaDeLuma(pareja));
    }

    private IEnumerator MostrarParejaDeLuma(Carta[] pareja)
    {
        resolviendo = true;
        foreach (Carta carta in pareja) carta.Revelar();
        ambiente.Celebrar(pareja[0].transform.localPosition, pareja[1].transform.localPosition);
        yield return EsperarTablero(1.45f);
        foreach (Carta carta in pareja) carta.Ocultar();
        resolviendo = false;
    }

    private IEnumerator Vistazo()
    {
        resolviendo = true;
        foreach (Carta carta in cartas) carta.Revelar();
        yield return EsperarTablero(1.4f);
        foreach (Carta carta in cartas) carta.Ocultar();
        historia.pistaTexto.text = "PISTA";
        historia.pista.interactable = true;
        resolviendo = false;
    }

    private IEnumerator EsperarTablero(float segundos)
    {
        while (segundos > 0)
        {
            if (VistaTablero) segundos -= Time.unscaledDeltaTime;
            yield return null;
        }
    }

    public void Seleccionar(Carta carta) // Recibe la carta que se tocó o se pulsó con el mouse.
    {
        if (!jugando || resolviendo || !VistaTablero || carta == null || carta.revelada || carta.encontrada) // Rechaza selecciones no válidas.
        {
            return; // Termina sin modificar la partida.
        }
        if (EsCamara && guardian.Vela(carta))
        {
            mensaje.text = "ELIGE OTRA CARTA MIENTRAS PASA LA SOMBRA";
            return;
        }
        if (!EsCamara && nivelActual == 1 && !vistazoUsado)
        {
            vistazoUsado = true;
            historia.pistaTexto.text = "PISTA";
        }
        carta.Revelar(); // Muestra el dibujo seleccionado.
        sonido.PlayOneShot(voltear); // Reproduce un sonido de selección.
        if (primera == null) // Comprueba si todavía falta elegir la primera carta.
        {
            primera = carta; // Guarda la primera carta para compararla más tarde.
            mensaje.text = "ELIGE LA SEGUNDA CARTA"; // Indica el siguiente paso al jugador.
            return; // Espera una segunda selección.
        }
        segunda = carta; // Guarda la segunda carta.
        resolviendo = true; // Evita que se pueda descubrir una tercera carta.
        StartCoroutine(Comparar()); // Comienza la comparación de las dos cartas.
    }

    private IEnumerator Comparar() // Compara las dos cartas y espera si son diferentes.
    {
        if (primera.pareja == segunda.pareja) // Dos identificadores iguales forman una pareja.
        {
            primera.MarcarPareja(); // Deja descubierta la primera carta.
            segunda.MarcarPareja(); // Deja descubierta la segunda carta.
            parejasEncontradas++; // Añade una pareja al contador.
            contador.text = "PAREJAS  " + parejasEncontradas + " / " + TotalParejas; // Actualiza el contador visible.
            historia.Celebrar();
            ambiente.Celebrar(primera.transform.localPosition, segunda.transform.localPosition);
            mensaje.text = EsCamara ? "RAYO DEL SELLO" : "PAREJA ENCONTRADA";
            if (EsCamara) guardian.Golpear(primera, segunda, cartas, parejasEncontradas);
            else sonido.PlayOneShot(acierto);
            Debug.Log("CARTAL_PAREJA " + parejasEncontradas); // Registra el acierto durante las pruebas.
        }
        else // Las cartas tienen dibujos diferentes.
        {
            ErroresPartida++;
            if (!EsCamara && nivelActual == 0 && !AyudaLumaDisponible) ActualizarRecord();
            mensaje.text = "RECUERDA LOS SIMBOLOS..."; // Invita a recordar las posiciones.
            yield return EsperarTablero(1f);
            primera.Ocultar(); // Oculta la primera carta fallida.
            segunda.Ocultar(); // Oculta la segunda carta fallida.
            mensaje.text = "ENCUENTRA LAS " + TotalParejas + " PAREJAS"; // Permite intentarlo de nuevo.
            if (EsCamara && guardian.RegistrarError())
            {
                mensaje.text = "EL GUARDIÁN PREPARA SU RAYO";
                yield return EsperarTablero(0.55f);
                guardian.DescargarAtaque();
                mensaje.text = "HAS PERDIDO UN CORAZÓN";
                if (guardian.Corazones == 0)
                {
                    jugando = false;
                    yield return EsperarTablero(0.4f);
                    primera = segunda = null;
                    resolviendo = false;
                    guardian.DerrotoJugador();
                    historia.panel.SetActive(false);
                    hud.SetActive(false);
                    resumenDerrota.text = "Luma te ayuda a levantarte. Conservas tus tres sellos.\nLlegaste a la fase " + (guardian.Fase + 1) + " de 3.";
                    derrota.SetActive(true);
                    yield break;
                }
            }
        }
        primera = null; // Limpia la primera selección.
        segunda = null; // Limpia la segunda selección.
        if (parejasEncontradas < TotalParejas)
        {
            resolviendo = false;
            yield break;
        }
        if (EsCamara && guardian.Fase + 1 < GuardianCartal.Fases)
        {
            mensaje.text = "EL GUARDIÁN CAMBIA DE FASE";
            yield return EsperarTablero(0.85f);
            int fase = guardian.Fase + 1;
            guardian.PrepararFase(fase);
            PrepararNivel(fase);
            parejasEncontradas = 0;
            RepartirCartas();
            mensaje.text = "ENCUENTRA LAS NUEVAS PAREJAS";
            historia.Hablar("Luma", fase == 1 ? "El Guardián puede oscurecer cartas. Fíjate en las que marca."
                : "El núcleo está expuesto. Ya tiene una carga. Tómate tu tiempo.");
            resolviendo = false;
            yield break;
        }
        resolviendo = false;
        FinalizarNivel();
    }

    private void FinalizarNivel()
    {
        jugando = false;
        reloj.text = "TIEMPO " + FormatearTiempo(tiempoPartida);
        bool nuevoRecord = mejorTiempo <= 0f || tiempoPartida < mejorTiempo;
        if (nuevoRecord)
        {
            mejorTiempo = tiempoPartida;
            PlayerPrefs.SetFloat(ClaveRecord, mejorTiempo);
            ActualizarRecord();
        }
        if (EsCamara) PlayerPrefs.SetInt(ClaveFinal, 1);
        else PlayerPrefs.SetInt("Cartal.Sello." + niveles[nivelActual].marcador, 1);
        bool nuevaAyuda = !EsCamara && nivelActual == 0 && ErroresPartida <= MaxErroresParaLuma && !AyudaLumaDisponible;
        if (nuevaAyuda) PlayerPrefs.SetInt(ClaveLuma, 1);
        PlayerPrefs.Save();
        ActualizarProgreso();
        tituloVictoria.text = EsCamara ? "CARTAL COMPLETADO" : CamaraDisponible ? "LOS TRES SELLOS RECUPERADOS" : niveles[nivelActual].resultado;
        resumenVictoria.text = "TIEMPO " + FormatearTiempo(tiempoPartida)
            + (nuevoRecord ? "\nNUEVO RECORD" : "\nMEJOR " + FormatearTiempo(mejorTiempo));
        historia.MostrarEpilogo(nivelActual, EsCamara);
        if (nuevaAyuda) historia.epilogo.text = "Nilo recuperó su nombre. Luma podrá mostrarte una pareja durante el combate final.";
        siguienteVictoria.text = EsCamara ? "MENÚ" : realidadAumentada.EsAR ? "ESCANEAR OTRA IMAGEN"
            : CamaraDisponible ? "IR A LA CÁMARA" : "BUSCAR OTRO SELLO";
        Debug.Log("CARTAL_TIEMPO_FINAL " + tiempoPartida + " MEJOR " + mejorTiempo);
        StartCoroutine(AbrirPuerta());
    }

    public void ContinuarVictoria()
    {
        if (EsCamara) VolverAlMenu();
        else if (realidadAumentada.EsAR) EscanearOtraImagen();
        else if (CamaraDisponible)
        {
            VolverAlMenu();
            menu.SetActive(false);
            if (Application.platform == RuntimePlatform.Android) modos.SetActive(true);
            else SinCamara();
            estadoAR.text = "LA CÁMARA DE LOS SELLOS ESTÁ ABIERTA";
        }
        else Explorar();
    }

    private IEnumerator AbrirPuerta() // Anima la bisagra de la puerta.
    {
        if (EsCamara)
        {
            yield return new WaitForSecondsRealtime(0.4f);
            guardian.Vencido();
            mensaje.text = "LOS TRES SELLOS VUELVEN A BRILLAR";
            hud.SetActive(false);
            victoria.SetActive(true);
            for (int i = 0; i < iconosSellos.Length; i++)
            {
                UnityEngine.UI.Image sello = iconosSellos[i];
                sello.color = Color.white;
                sello.transform.localScale = Vector3.one * 1.13f;
                yield return new WaitForSecondsRealtime(0.16f);
                sello.color = GuardianCartal.Tintes[i];
                sello.transform.localScale = Vector3.one;
            }
            Debug.Log("CARTAL_VICTORIA_FINAL");
            yield break;
        }
        sonido.PlayOneShot(ganar); // Reproduce el efecto de victoria.
        mensaje.text = niveles[nivelActual].resultado; // Muestra el resultado de completar los sellos.
        float tiempo = 0f; // Guarda el tiempo transcurrido de la animación.
        while (tiempo < 1f) // Mantiene la animación durante un segundo.
        {
            tiempo += Time.unscaledDeltaTime; // Suma el tiempo real del último fotograma.
            if (nivelActual == 1)
                premio.color = Color.Lerp(Color.white, new Color(0.45f, 1f, 0.85f), Mathf.Clamp01(tiempo));
            else puerta.localRotation = Quaternion.Euler(0f, Mathf.Lerp(0f, -100f, Mathf.Clamp01(tiempo)), 0f); // Gira la puerta progresivamente.
            yield return null; // Espera el siguiente fotograma.
        }
        hud.SetActive(false);
        victoria.SetActive(true); // Muestra Volver a jugar y Menú.
        Debug.Log("CARTAL_VICTORIA"); // Registra que la partida terminó correctamente.
    }

    public void VolverAlMenu() // Permite cancelar la partida y regresar al inicio.
    {
        StopAllCoroutines(); // Cancela comparaciones y animaciones pendientes.
        jugando = false; // Desactiva la selección de cartas.
        resolviendo = false; // Limpia el bloqueo de selección.
        primera = null; // Descarta cualquier selección incompleta.
        segunda = null; // Descarta la segunda carta, si existía.
        guardian.Detener();
        historia.panel.SetActive(false);
        EsCamara = false;
        pausado = false;
        pausa.SetActive(false);
        ajustes.SetActive(false);
        coleccion.SetActive(false);
        realidadAumentada.Detener(); // Oculta el tablero y detiene la cámara AR.
        hud.SetActive(false); // Oculta las instrucciones de partida.
        acercaDe.SetActive(false); // Cierra Acerca de al regresar o usar el botón Atrás.
        victoria.SetActive(false); // Oculta la pantalla de victoria.
        derrota.SetActive(false);
        ActualizarRecord(); // Muestra el récord incluso después de cancelar una partida.
        selector.SetActive(false);
        ActualizarProgreso();
        modos.SetActive(false);
        menu.SetActive(true); // Muestra Jugar y Salir.
    }

    public void ActualizarProgreso()
    {
        estadoLumaColeccion.text = AyudaLumaDisponible ? "Ayuda de Luma disponible en el combate final"
            : "Ayuda de Luma · Completa la Cripta con 3 errores o menos";
        progreso.text = JuegoCompletado ? "CARTAL COMPLETADO" : "SELLOS RECUPERADOS  " + Completados + " / " + niveles.Length;
        entrarCamara.interactable = CamaraDisponible;
        entrarCamaraAR.interactable = CamaraDisponible && !realidadAumentada.Consultando;
        estadoCamara.text = JuegoCompletado ? "GUARDIÁN VENCIDO  ·  REPETIR COMBATE"
            : CamaraDisponible ? "LOS TRES SELLOS ABREN LA PUERTA" : "RECUPERA LOS TRES SELLOS PARA ENTRAR";
        for (int i = 0; i < niveles.Length; i++)
        {
            float record = PlayerPrefs.GetFloat(ClaveTiempo(i), 0);
            bool completo = PlayerPrefs.GetInt("Cartal.Sello." + niveles[i].marcador, 0) == 1;
            iconosSellos[i].color = completo ? GuardianCartal.Tintes[i] : new Color32(112, 105, 129, 255);
            ranurasSellos[i].color = iconosSellos[i].color;
            sellosInicio[i].color = iconosSellos[i].color;
            sellosColeccion[i].color = iconosSellos[i].color;
            notasColeccion[i].text = completo ? "Recuperado" : "Completa " + niveles[i].nombre.ToLowerInvariant();
            iconosSellos[i].transform.localScale = Vector3.one;
            resumenNiveles[i].text = (completo ? "SELLO RECUPERADO" : "POR DESCUBRIR") + "  /  " + (record > 0 ? FormatearTiempo(record) : "--:--.--");
        }
    }


    public void AbrirAcercaDe() // Se ejecuta al pulsar Acerca de en el menú.
    {
        menu.SetActive(false); // Oculta el menú detrás de la información del grupo.
        acercaDe.SetActive(true); // Muestra los integrantes, sus roles, la carrera y la universidad.
    }

    public void AbrirColeccion()
    {
        ActualizarProgreso();
        menu.SetActive(false);
        coleccion.SetActive(true);
    }

    public void AlternarPausa()
    {
        if (ajustes.activeSelf) { CerrarAjustes(); return; }
        if (!hud.activeSelf || victoria.activeSelf || (!jugando && !realidadAumentada.buscandoNivel))
        {
            VolverAlMenu();
            return;
        }
        pausado = !pausado;
        cambiarImagen.gameObject.SetActive(realidadAumentada.EsAR && !EsCamara && !realidadAumentada.buscandoNivel);
        pausa.SetActive(pausado);
        if (EsCamara)
        {
            if (pausado) guardian.musica.Pause();
            else guardian.musica.UnPause();
        }
    }

    public void AbrirAjustes()
    {
        ajustesDesdePausa = pausado;
        pausa.SetActive(false);
        menu.SetActive(false);
        ajustes.SetActive(true);
    }

    public void CerrarAjustes()
    {
        PlayerPrefs.Save();
        ajustes.SetActive(false);
        if (ajustesDesdePausa) pausa.SetActive(true);
        else menu.SetActive(true);
    }

    public void Salir() // Se ejecuta al pulsar Salir.
    {
        Application.Quit(); // Cierra la aplicación compilada; el editor ignora esta llamada.
    }
}
