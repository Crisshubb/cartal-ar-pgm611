// Pruebas del editor. Este archivo no se incluye en el APK ni añade scripts al juego.
using System;
using System.Linq;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class PruebasCartal
{
    private static JuegoMemoria juego;
    private static int paso;
    private static double siguiente;
    private static double limite;
    private static Carta fallidaA;
    private static Carta fallidaB;
    private static Carta tercera;
    private const string ClaveRecord = "Cartal.MejorTiempo.4Parejas";
    private static bool habiaRecord;
    private static float recordAnterior;
    private static float tiempoPausado;
    private static int fallosPrueba;
    private static readonly string[] claves = { "Cartal.MejorTiempo.4Parejas", "Cartal.MejorTiempo.Nivel1", "Cartal.MejorTiempo.Nivel2", JuegoMemoria.ClaveTiempoFinal, "Cartal.Sello.Cartal", "Cartal.Sello.Biblioteca", "Cartal.Sello.Tesoro", JuegoMemoria.ClaveFinal, JuegoMemoria.ClaveLuma };
    private static bool[] existian;
    private static float[] valores;
    private static bool opcionesAnteriores;
    private static EnterPlayModeOptions modoAnterior;

    public static void Ejecutar()
    {
        Directory.CreateDirectory("../Entrega");
        PrepararCartal.Preparar();
        existian = claves.Select(PlayerPrefs.HasKey).ToArray();
        valores = claves.Select((c, i) => i < 4 ? PlayerPrefs.GetFloat(c) : PlayerPrefs.GetInt(c)).ToArray();
        foreach (string clave in claves) PlayerPrefs.DeleteKey(clave);
        opcionesAnteriores = EditorSettings.enterPlayModeOptionsEnabled;
        modoAnterior = EditorSettings.enterPlayModeOptions;
        habiaRecord = PlayerPrefs.HasKey(ClaveRecord);
        recordAnterior = PlayerPrefs.GetFloat(ClaveRecord);
        PlayerPrefs.DeleteKey(ClaveRecord);
        EditorSceneManager.OpenScene("Assets/Escenas/Cartal.unity");
        EditorSettings.enterPlayModeOptionsEnabled = true;
        EditorSettings.enterPlayModeOptions = EnterPlayModeOptions.DisableDomainReload;
        paso = 0;
        limite = EditorApplication.timeSinceStartup + 100;
        siguiente = EditorApplication.timeSinceStartup + 1;
        EditorApplication.update += Avanzar;
        EditorApplication.EnterPlaymode();
    }

    private static void Avanzar()
    {
        try
        {
            if (EditorApplication.timeSinceStartup > limite) throw new Exception("Tiempo agotado en las pruebas");
            if (!EditorApplication.isPlaying || EditorApplication.timeSinceStartup < siguiente) return;
            switch (paso)
            {
                case 0:
                    juego = UnityEngine.Object.FindFirstObjectByType<JuegoMemoria>();
                    ComprobarReescaneo();
                    Exigir(juego != null && juego.menu.activeSelf && !juego.jugando, "menú inicial");
                    Exigir(!juego.AyudaLumaDisponible, "ayuda de Luma comienza bloqueada");
                    Exigir(juego.realidadAumentada.paisajes.Length == 4 && juego.realidadAumentada.paisajes.All(arte => arte != null), "cuatro fondos ilustrados disponibles");
                    Exigir(juego.mejorTiempo == 0 && juego.recordMenu.text.Contains("--:--"), "primer inicio sin récord");
                    juego.menu.GetComponentsInChildren<Button>().First(b => b.name == "ACERCA DE").onClick.Invoke();
                    Exigir(juego.acercaDe.activeSelf && !juego.menu.activeSelf, "botón Acerca de");
                    Exigir(juego.acercaDe.GetComponentsInChildren<Text>().Any(t => t.text.Contains("Alex Joel Quispe Ticona")), "cuatro integrantes en Acerca de");
                    Captura("Cartal-AcercaDe.png");
                    juego.acercaDe.GetComponentInChildren<Button>().onClick.Invoke();
                    Exigir(juego.menu.activeSelf && !juego.acercaDe.activeSelf, "volver desde Acerca de");
                    juego.AbrirColeccion();
                    Exigir(juego.coleccion.activeSelf && juego.notasColeccion.All(nota => nota.text.StartsWith("Completa")), "colección muestra sellos pendientes");
                    Captura("Cartal-Sellos.png", 1080, 1920);
                    juego.VolverAlMenu();
                    juego.AbrirAjustes();
                    Exigir(juego.ajustes.activeSelf && !juego.menu.activeSelf, "ajustes accesibles desde el menú");
                    Captura("Cartal-Ajustes.png", 1080, 1920);
                    juego.CerrarAjustes();
                    juego.menu.SetActive(false);
                    juego.modos.SetActive(true);
                    Captura("Cartal-Modos.png");
                    Captura("Cartal-Modos-Vertical.png", 1080, 1920);
                    juego.modos.GetComponentsInChildren<Button>().First(b => b.name == "JUGAR SIN CAMARA").onClick.Invoke();
                    Exigir(juego.selector.activeSelf && !juego.modos.activeSelf && !juego.realidadAumentada.usarAR, "modo sin cámara abre selector sin AR");
                    Exigir(!juego.realidadAumentada.camara.GetComponent<UnityEngine.XR.ARFoundation.ARCameraManager>().enabled, "cámara AR desactivada en modo normal");
                    juego.VolverAlMenu();
                    Captura("Cartal-Menu.png");
                    Captura("Cartal-Portada.png", 1080, 1920);
                    juego.menu.GetComponentsInChildren<Button>().First(b => b.name == "JUGAR").onClick.Invoke();
                    Exigir(juego.selector.activeSelf && !juego.jugando, "Jugar abre selector PC");
                    juego.CamaraDeLosSellos();
                    Exigir(!juego.entrarCamara.interactable && !juego.jugando, "Cámara bloqueada sin los tres sellos");
                    Captura("Cartal-Niveles.png");
                    juego.selector.GetComponentsInChildren<Button>().First(b => b.name == "LA CRIPTA").onClick.Invoke();
                    Exigir(juego.jugando && !juego.menu.activeSelf, "botón Cripta");
                    Exigir(juego.cartas.Length == 8 && juego.cartas.GroupBy(c => c.pareja).Count() == 4 && juego.cartas.GroupBy(c => c.pareja).All(g => g.Count() == 2), "ocho cartas y cuatro parejas");
                    Exigir(juego.cartas.Count(c => c.frente.name == "carta_pocion_azul") == 2, "pareja de pociones azules");
                    Captura("Cartal-Tablero.png");
                    Captura("Cartal-Cripta-Vertical.png", 1080, 1920);
                    juego.AlternarPausa();
                    juego.Seleccionar(juego.cartas[0]);
                    Exigir(juego.pausa.activeSelf && !juego.cartas[0].revelada, "pausa bloquea el tablero");
                    Captura("Cartal-Pausa.png", 1080, 1920);
                    juego.AbrirAjustes();
                    juego.CerrarAjustes();
                    Exigir(juego.pausa.activeSelf, "volver de ajustes restaura la pausa");
                    juego.AlternarPausa();
                    fallidaA = juego.cartas[0];
                    fallidaB = juego.cartas.First(c => c.pareja != fallidaA.pareja);
                    tercera = juego.cartas.First(c => c != fallidaA && c != fallidaB);
                    Tocar(fallidaA);
                    Tocar(fallidaA);
                    Exigir(!juego.resolviendo && juego.cartas.Count(c => c.revelada) == 1, "ignorar doble selección de la misma carta");
                    Tocar(fallidaB);
                    Tocar(tercera);
                    Exigir(juego.resolviendo && !tercera.revelada, "bloqueo de tercera carta durante comparación");
                    siguiente = EditorApplication.timeSinceStartup + 1.3;
                    paso++;
                    break;
                case 1:
                    Exigir(!fallidaA.revelada && !fallidaB.revelada && !juego.resolviendo && juego.parejasEncontradas == 0, "ocultar fallo tras un segundo");
                    juego.realidadAumentada.tablero.SetActive(false);
                    tiempoPausado = juego.tiempoPartida;
                    juego.Seleccionar(fallidaA);
                    Exigir(!fallidaA.revelada, "no seleccionar con tablero oculto");
                    siguiente = EditorApplication.timeSinceStartup + 0.6;
                    paso++;
                    break;
                case 2:
                    Exigir(Mathf.Abs(juego.tiempoPartida - tiempoPausado) < 0.01f, "cronómetro pausado al perder referencia");
                    juego.realidadAumentada.tablero.SetActive(true);
                    juego.SendMessage("OnApplicationPause", true);
                    siguiente = EditorApplication.timeSinceStartup + 0.6;
                    paso++;
                    break;
                case 3:
                    Exigir(Mathf.Abs(juego.tiempoPartida - tiempoPausado) < 0.01f, "cronómetro pausado con aplicación al fondo");
                    juego.SendMessage("OnApplicationPause", false);
                    siguiente = EditorApplication.timeSinceStartup + 0.6;
                    paso++;
                    break;
                case 4:
                    Exigir(juego.tiempoPartida > tiempoPausado + 0.2f, "cronómetro retoma al recuperar referencia");
                    Exigir(!PlayerPrefs.HasKey(ClaveRecord), "un intento incompleto no guarda récord");
                    juego.tiempoPartida = 12.34f;
                    foreach (var grupo in juego.cartas.GroupBy(c => c.pareja))
                    {
                        Carta[] pareja = grupo.ToArray();
                        Tocar(pareja[0]);
                        Tocar(pareja[1]);
                        Tocar(pareja[0]);
                        Exigir(pareja.All(c => c.encontrada && c.revelada), "pareja permanece descubierta");
                    }
                    Exigir(juego.parejasEncontradas == 4 && !juego.jugando, "victoria al completar cuatro parejas");
                    Exigir(juego.ErroresPartida == 1 && juego.AyudaLumaDisponible, "completar la Cripta con un error desbloquea a Luma");
                    Exigir(Mathf.Abs(PlayerPrefs.GetFloat(ClaveRecord) - 12.34f) < 0.001f, "primera victoria guarda tiempo");
                    siguiente = EditorApplication.timeSinceStartup + 1.4;
                    paso++;
                    break;
                case 5:
                    Exigir(juego.victoria.activeSelf && Quaternion.Angle(Quaternion.identity, juego.puerta.localRotation) > 90, "abrir puerta y mostrar victoria");
                    Captura("Cartal-Victoria.png");
                    juego.victoria.GetComponentInChildren<Button>().onClick.Invoke();
                    Exigir(juego.jugando && juego.parejasEncontradas == 0 && juego.cartas.All(c => !c.encontrada && !c.revelada), "volver a jugar reinicia cartas");
                    Exigir(Quaternion.Angle(Quaternion.identity, juego.puerta.localRotation) < 0.1f, "volver a jugar cierra puerta");
                    Exigir(juego.tiempoPartida == 0 && juego.mejorTiempo > 0, "reinicio limpia cronómetro y conserva récord");
                    juego.tiempoPartida = 8.25f;
                    CompletarParejas();
                    Exigir(Mathf.Abs(PlayerPrefs.GetFloat(ClaveRecord) - 8.25f) < 0.001f && juego.resumenVictoria.text.Contains("NUEVO RECORD"), "partida más rápida mejora récord");
                    siguiente = EditorApplication.timeSinceStartup + 1.3;
                    paso++;
                    break;
                case 6:
                    juego.Jugar();
                    juego.tiempoPartida = 30f;
                    CompletarParejas();
                    Exigir(Mathf.Abs(PlayerPrefs.GetFloat(ClaveRecord) - 8.25f) < 0.001f && !juego.resumenVictoria.text.Contains("NUEVO RECORD"), "partida más lenta conserva récord");
                    siguiente = EditorApplication.timeSinceStartup + 1.3;
                    paso++;
                    break;
                case 7:
                    juego.Jugar();
                    Carta uno = juego.cartas[0];
                    Carta dos = juego.cartas.First(c => c.pareja != uno.pareja);
                    Tocar(uno);
                    Tocar(dos);
                    juego.VolverAlMenu();
                    juego.Jugar();
                    siguiente = EditorApplication.timeSinceStartup + 1.3;
                    paso++;
                    break;
                case 8:
                    Exigir(juego.jugando && juego.cartas.All(c => !c.revelada) && !juego.resolviendo, "cancelar espera al regresar al menú");
                    juego.VolverAlMenu();
                    Exigir(juego.menu.activeSelf && !juego.realidadAumentada.tablero.activeSelf, "regresar al menú");
                    juego.Tesoro();
                    Exigir(juego.nivelActual == 2 && juego.TotalParejas == 8 && juego.cartas.Length == 16, "tesoro accesible sin biblioteca");
                    Exigir(juego.cartas.GroupBy(c => c.pareja).All(g => g.Count() == 2), "ocho parejas únicas del tesoro");
                    Captura("Cartal-Tesoro.png");
                    Captura("Cartal-Tesoro-Vertical.png", 1080, 1920);
                    Tocar(juego.cartas[0]);
                    juego.realidadAumentada.FijarTablero();
                    Exigir(juego.realidadAumentada.Fijado && !juego.realidadAumentada.fijar.interactable, "fijar tablero en vista PC");
                    juego.realidadAumentada.Reubicar();
                    Exigir(!juego.realidadAumentada.Fijado && juego.cartas[0].revelada, "reubicar conserva selección");
                    juego.Jugar();
                    juego.tiempoPartida = 25;
                    CompletarParejas();
                    Exigir(juego.Completados == 2 && PlayerPrefs.GetFloat(juego.ClaveTiempo(2)) == 25, "guardar segundo sello y tiempo independiente");
                    siguiente = EditorApplication.timeSinceStartup + 1.4;
                    paso++;
                    break;
                case 9:
                    Exigir(juego.victoria.activeSelf, "victoria tesoro");
                    Captura("Cartal-Tesoro-Victoria.png");
                    juego.Explorar();
                    juego.Biblioteca();
                    Exigir(juego.TotalParejas == 6 && juego.cartas.Length == 12 && juego.cartas.GroupBy(c => c.pareja).All(g => g.Count() == 2), "doce cartas y seis parejas biblioteca");
                    Exigir(juego.realidadAumentada.tablero.GetComponentsInChildren<Carta>().Length == 12, "cartas sobrantes desactivadas");
                    Captura("Cartal-Biblioteca.png");
                    Captura("Cartal-Biblioteca-Vertical.png", 1080, 1920);
                    juego.historia.pista.onClick.Invoke();
                    Exigir(juego.resolviendo && juego.cartas.All(c => c.revelada), "vistazo de Inés muestra las cartas sin seleccionarlas");
                    siguiente = EditorApplication.timeSinceStartup + 1.8;
                    paso = 20;
                    break;
                case 20:
                    Exigir(!juego.resolviendo && juego.cartas.All(c => !c.revelada), "vistazo se cierra sin consumir parejas");
                    juego.tiempoPartida = 18;
                    CompletarParejas();
                    Exigir(juego.Completados == 3 && juego.tituloVictoria.text.Contains("TRES SELLOS"), "final de tres sellos");
                    Exigir(PlayerPrefs.GetFloat(ClaveRecord) == 8.25f && PlayerPrefs.GetFloat(juego.ClaveTiempo(2)) == 25, "récords no se mezclan");
                    siguiente = EditorApplication.timeSinceStartup + 1.4;
                    paso = 10;
                    break;
                case 10:
                    Exigir(juego.premio.color.g > juego.premio.color.r, "libro iluminado al ganar");
                    Captura("Cartal-Tres-Sellos.png");
                    juego.VolverAlMenu();
                    juego.ActualizarProgreso();
                    Exigir(juego.Completados == 3 && juego.resumenNiveles.All(t => t.text.Contains("SELLO RECUPERADO")), "progreso cargado desde almacenamiento");
                    juego.Cripta();
                    Exigir(juego.cartas.Length == 8 && juego.realidadAumentada.tablero.GetComponentsInChildren<Carta>().Length == 8, "volver a cripta después de otros niveles");
                    Exigir(!juego.realidadAumentada.Fijado && juego.cartas.All(c => !c.revelada), "nueva partida limpia anclaje y cartas");
                    juego.realidadAumentada.FijarTablero();
                    juego.VolverAlMenu();
                    Exigir(!juego.realidadAumentada.Fijado && !juego.realidadAumentada.escaneando, "menú libera tablero");
                    Exigir(juego.realidadAumentada.imagenes.referenceLibrary.count == 3, "biblioteca AR contiene tres marcadores");
                    juego.SinCamara();
                    Exigir(juego.entrarCamara.interactable, "tercer sello habilita la Cámara");
                    juego.entrarCamara.onClick.Invoke();
                    Exigir(juego.EsCamara && juego.guardian.Vida == 18 && juego.guardian.Fase == 0 && juego.cartas.Length == 8, "Cámara abre sin AR con primera ronda y vida completa");
                    Exigir(!juego.realidadAumentada.EsAR && !juego.realidadAumentada.sesion.enabled, "Cámara final jugable sin ARCore");
                    Exigir(juego.guardian.Corazones == 3 && juego.guardian.Carga == 0, "el jugador empieza con tres corazones y sin carga enemiga");
                    Captura("Cartal-Camara.png", 1080, 1920);
                    Captura("Cartal-Camara-Angosta.png", 720, 1600);
                    juego.historia.pista.onClick.Invoke();
                    Exigir(juego.resolviendo && juego.cartas.Count(c => c.revelada) == 2 && !juego.historia.pista.interactable, "Luma revela solo una pareja y consume su ayuda");
                    Captura("Cartal-Luma.png", 1080, 1920);
                    siguiente = EditorApplication.timeSinceStartup + 1.8;
                    paso = 22;
                    break;
                case 22:
                    Exigir(!juego.resolviendo && juego.cartas.All(c => !c.revelada) && juego.guardian.Vida == 18, "la pista no concede daño ni deja cartas abiertas");
                    CompletarParejas();
                    Exigir(juego.guardian.Vida == 14 && juego.resolviendo && !juego.JuegoCompletado, "cada pareja quita vida y bloquea mientras cambia de fase");
                    siguiente = EditorApplication.timeSinceStartup + 1.1;
                    paso = 11;
                    break;
                case 11:
                    Exigir(juego.guardian.Fase == 1 && juego.cartas.Length == 12 && juego.parejasEncontradas == 0, "segunda fase reparte seis parejas");
                    foreach (var grupo in juego.cartas.GroupBy(c => c.pareja).Take(2))
                    {
                        Carta[] pareja = grupo.ToArray();
                        Tocar(pareja[0]);
                        Tocar(pareja[1]);
                    }
                    Exigir(juego.guardian.estado.text.Contains("SOMBRA"), "el Guardián avisa antes de oscurecer");
                    siguiente = EditorApplication.timeSinceStartup + 1.05;
                    paso++;
                    break;
                case 12:
                    Carta velada = juego.cartas.First(juego.guardian.Vela);
                    Tocar(velada);
                    Exigir(!velada.revelada && juego.guardian.Vida == 12, "una carta oscurecida queda bloqueada temporalmente");
                    siguiente = EditorApplication.timeSinceStartup + 1.4;
                    paso++;
                    break;
                case 13:
                    Exigir(!juego.cartas.Any(juego.guardian.Vela), "todas las cartas se recuperan después del contraataque");
                    CompletarParejas();
                    siguiente = EditorApplication.timeSinceStartup + 1.15;
                    paso++;
                    break;
                case 14:
                    Exigir(juego.guardian.Fase == 2 && juego.guardian.Vida == 8 && juego.cartas.Length == 16, "última fase expone el núcleo y reparte ocho parejas");
                    Exigir(juego.guardian.Carga == 1, "el último sello comienza con una carga enemiga");
                    Captura("Cartal-Guardian.png");
                    Carta[] golpe = juego.cartas.GroupBy(c => c.pareja).First().ToArray();
                    Tocar(golpe[0]);
                    Tocar(golpe[1]);
                    siguiente = EditorApplication.timeSinceStartup + 0.14;
                    paso = 21;
                    break;
                case 21:
                    Captura("Cartal-Rayitos.png", 1080, 1920);
                    CompletarParejas();
                    Exigir(juego.guardian.Vida == 0 && juego.JuegoCompletado && juego.Completados == 3, "victoria final guarda final y conserva sellos");
                    siguiente = EditorApplication.timeSinceStartup + 1.2;
                    paso = 15;
                    break;
                case 15:
                    Exigir(juego.victoria.activeSelf && juego.tituloVictoria.text == "CARTAL COMPLETADO", "pantalla de final disponible");
                    Captura("Cartal-Final.png", 1080, 1920);
                    juego.victoria.GetComponentInChildren<Button>().onClick.Invoke();
                    Exigir(juego.EsCamara && juego.guardian.Vida == 18 && juego.guardian.Fase == 0, "repetir reinicia las fases sin borrar el final");
                    fallosPrueba = 0;
                    siguiente = EditorApplication.timeSinceStartup + 0.1;
                    paso = 23;
                    break;
                case 23:
                    if (fallosPrueba > 0)
                    {
                        int corazones = 3 - fallosPrueba / 3;
                        Exigir(juego.guardian.Corazones == corazones && juego.guardian.Carga == fallosPrueba % 3,
                            "vida y carga después de " + fallosPrueba + " errores");
                    }
                    if (fallosPrueba == 9)
                    {
                        Exigir(juego.derrota.activeSelf && !juego.jugando && juego.Completados == 3, "perder abre la derrota y conserva los tres sellos");
                        Captura("Cartal-Derrota.png", 1080, 1920);
                        juego.derrota.GetComponentInChildren<Button>().onClick.Invoke();
                        Exigir(juego.jugando && !juego.derrota.activeSelf && juego.ErroresPartida == 0
                            && juego.guardian.Corazones == 3 && juego.guardian.Vida == 18
                            && juego.historia.pista.interactable, "reintentar reinicia vida, cartas y la ayuda de Luma");
                        paso = 24;
                        break;
                    }
                    Carta errorA = juego.cartas[0];
                    Tocar(errorA);
                    Tocar(juego.cartas.First(carta => carta.pareja != errorA.pareja));
                    fallosPrueba++;
                    siguiente = EditorApplication.timeSinceStartup + (fallosPrueba % 3 == 0 ? 2.3 : 1.25);
                    break;
                case 24:
                    juego.VolverAlMenu();
                    Exigir(juego.JuegoCompletado && !juego.guardian.indicador.activeSelf && !juego.historia.panel.activeSelf, "menú conserva final y limpia la interfaz del combate");
                    Debug.Log("CARTAL_PRUEBAS_OK Unity=" + Application.unityVersion);
                    RestaurarRecord();
                    EditorApplication.update -= Avanzar;
                    EditorApplication.ExitPlaymode();
                    EditorApplication.Exit(0);
                    break;
            }
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            Debug.LogError("CARTAL_PRUEBAS_FALLARON");
            RestaurarRecord();
            EditorApplication.update -= Avanzar;
            EditorApplication.Exit(1);
        }
    }

    private static void CompletarParejas()
    {
        foreach (var grupo in juego.cartas.GroupBy(c => c.pareja))
        {
            Carta[] pareja = grupo.ToArray();
            Tocar(pareja[0]);
            Tocar(pareja[1]);
        }
    }

    private static void ComprobarReescaneo()
    {
        var filtro = new FiltroReescaneoCartal();
        filtro.Comenzar(0);
        filtro.ActualizarPresencia(true, 2);
        Exigir(filtro.Bloquea(0) && !filtro.Bloquea(1) && !filtro.Bloquea(2), "tras la Cripta se puede abrir otro marcador sin cerrar la sesión");
        filtro.ActualizarPresencia(false, 0.15f);
        filtro.ActualizarPresencia(true, 0.15f);
        Exigir(filtro.Bloquea(0), "una pérdida breve de seguimiento no reabre el marcador anterior");
        filtro.ActualizarPresencia(false, 0.31f);
        Exigir(!filtro.EsperandoSalida && !filtro.Bloquea(0), "apartar el marcador permite volver a escanearlo");
        filtro.Comenzar(2);
        Exigir(filtro.Bloquea(2) && !filtro.Bloquea(0), "un nuevo escaneo reemplaza el marcador anterior");
    }

    private static void RestaurarRecord()
    {
        for (int i = 0; i < claves.Length; i++)
        {
            if (!existian[i]) PlayerPrefs.DeleteKey(claves[i]);
            else if (i < 4) PlayerPrefs.SetFloat(claves[i], valores[i]);
            else PlayerPrefs.SetInt(claves[i], (int)valores[i]);
        }
        EditorSettings.enterPlayModeOptionsEnabled = opcionesAnteriores;
        EditorSettings.enterPlayModeOptions = modoAnterior;
        PlayerPrefs.Save();
    }

    private static void Tocar(Carta carta)
    {
        Vector3 pantalla = juego.realidadAumentada.camara.WorldToScreenPoint(carta.transform.position);
        juego.realidadAumentada.SeleccionarEn(pantalla);
    }

    private static void Exigir(bool correcto, string caso)
    {
        if (!correcto) throw new Exception("Falló: " + caso);
        Debug.Log("CARTAL_CHECK_OK " + caso);
    }

    private static void Captura(string nombre, int ancho = 1280, int alto = 900)
    {
        Camera camara = juego.realidadAumentada.camara;
        Canvas canvas = UnityEngine.Object.FindFirstObjectByType<Canvas>();
        RenderTexture rt = new RenderTexture(ancho, alto, 24);
        float aspecto = camara.aspect;
        camara.targetTexture = rt;
        camara.aspect = (float)ancho / alto;
        juego.realidadAumentada.EncuadrarVista();
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.sortingOrder = 100;
        canvas.worldCamera = camara;
        canvas.planeDistance = 1;
        Canvas.ForceUpdateCanvases();
        foreach (var pantalla in UnityEngine.Object.FindObjectsByType<PantallaCartal>(FindObjectsSortMode.None))
            pantalla.MostrarAhora();
        if (nombre.StartsWith("Cartal-Camara") || nombre == "Cartal-Guardian.png")
            ComprobarEncuadre(camara, ancho, alto);
        camara.Render();
        RenderTexture.active = rt;
        Texture2D captura = new Texture2D(ancho, alto, TextureFormat.RGB24, false);
        captura.ReadPixels(new Rect(0, 0, ancho, alto), 0, 0);
        captura.Apply();
        File.WriteAllBytes("../Entrega/" + nombre, captura.EncodeToPNG());
        RenderTexture.active = null;
        camara.targetTexture = null;
        camara.aspect = aspecto;
        juego.realidadAumentada.EncuadrarVista();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        UnityEngine.Object.DestroyImmediate(rt);
        UnityEngine.Object.DestroyImmediate(captura);
    }

    private static void ComprobarEncuadre(Camera camara, int ancho, int alto)
    {
        var cajas = new[] { (RectTransform)juego.guardian.indicador.transform, (RectTransform)juego.historia.panel.transform };
        Rect[] bloqueos = cajas.Select(caja =>
        {
            var vertices = new Vector3[4];
            caja.GetWorldCorners(vertices);
            Vector3 minimo = camara.WorldToScreenPoint(vertices[0]);
            Vector3 maximo = camara.WorldToScreenPoint(vertices[2]);
            return Rect.MinMaxRect(minimo.x, minimo.y, maximo.x, maximo.y);
        }).ToArray();
        foreach (Carta carta in juego.cartas)
        {
            Bounds limites = carta.GetComponent<BoxCollider>().bounds;
            Vector3 minimo = camara.WorldToScreenPoint(limites.min);
            Vector3 maximo = camara.WorldToScreenPoint(limites.max);
            Rect rect = Rect.MinMaxRect(minimo.x, minimo.y, maximo.x, maximo.y);
            if (rect.xMin < 0 || rect.xMax > ancho || rect.yMin < 0 || rect.yMax > alto || bloqueos.Any(rect.Overlaps))
                throw new Exception(carta.name + " queda fuera de su área en " + ancho + " × " + alto);
        }
        Exigir(true, "medidores y diálogo no se superponen a las cartas en " + ancho + " × " + alto);
    }
}
