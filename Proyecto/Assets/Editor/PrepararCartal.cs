// Herramienta del editor: crea la escena y compila; no forma parte del código ejecutado en el celular.
using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.SpatialTracking;
using Unity.XR.CoreUtils;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.XR.ARSubsystems;
using UnityEditor.XR.ARCore;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine.XR.Management;

public static class PrepararCartal
{
    private const string Escena = "Assets/Escenas/Cartal.unity";
    private static readonly Color Fondo = new Color32(21, 20, 29, 255);
    private static readonly Color Oro = new Color32(203, 167, 107, 255);
    private static Font fuente, lectura, botones;
    private static Sprite panelPiel, botonPiel, principalPiel, vineta, portada;

    [MenuItem("Cartal/Preparar escena")]
    public static void Preparar()
    {
        Directory.CreateDirectory("Assets/Escenas");
        Directory.CreateDirectory("Assets/Configuracion");
        foreach (string ruta in Directory.GetFiles("Assets/Arte", "*.png"))
        {
            TextureImporter importador = (TextureImporter)AssetImporter.GetAtPath(ruta.Replace('\\', '/'));
            importador.textureType = TextureImporterType.Sprite;
            importador.spriteImportMode = SpriteImportMode.Single;
            importador.spritePixelsPerUnit = 100;
            importador.filterMode = FilterMode.Point;
            importador.mipmapEnabled = false;
            importador.textureCompression = TextureImporterCompression.Uncompressed;
            importador.isReadable = ruta.Contains("marcador");
            importador.SaveAndReimport();
        }
        fuente = AssetDatabase.LoadAssetAtPath<Font>("Assets/Fuentes/Silkscreen.ttf");
        lectura = AssetDatabase.LoadAssetAtPath<Font>("Assets/Fuentes/AlegreyaSans-Medium.ttf");
        botones = AssetDatabase.LoadAssetAtPath<Font>("Assets/Fuentes/AlegreyaSans-Bold.ttf");
        CargarInterfaz();
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject control = new GameObject("Reglas del juego");
        JuegoMemoria juego = control.AddComponent<JuegoMemoria>();
        juego.guardian = control.AddComponent<GuardianCartal>();
        juego.historia = control.AddComponent<HistoriaCartal>();
        PreferenciasCartal preferencias = control.AddComponent<PreferenciasCartal>();
        MostrarTableroAR ar = control.AddComponent<MostrarTableroAR>();
        juego.realidadAumentada = ar;
        ar.juego = juego;
        juego.dibujos = new[] { Sprite("carta_calavera"), Sprite("carta_pocion"), Sprite("carta_espada"), Sprite("carta_pocion_azul") };
        juego.niveles = new[] {
            new NivelCartal { nombre = "La cripta", marcador = "Cartal", resultado = "CRIPTA ABIERTA", dibujos = juego.dibujos, fondo = Sprite("tablero"), premio = Sprite("puerta") },
            new NivelCartal { nombre = "La biblioteca", marcador = "Biblioteca", resultado = "SELLO DEL CONOCIMIENTO", dibujos = new[] { Sprite("carta_libro"), Sprite("carta_pergamino"), Sprite("carta_pluma"), Sprite("carta_runa"), Sprite("carta_vela"), Sprite("carta_reloj") }, fondo = Sprite("tablero_biblioteca"), premio = Sprite("premio_biblioteca") },
            new NivelCartal { nombre = "El tesoro", marcador = "Tesoro", resultado = "TESORO DESCUBIERTO", dibujos = new[] { Sprite("carta_llave"), Sprite("carta_moneda"), Sprite("carta_gema"), Sprite("carta_corona"), Sprite("carta_caliz"), Sprite("carta_anillo"), Sprite("carta_escudo"), Sprite("carta_amuleto") }, fondo = Sprite("tablero_tesoro"), premio = Sprite("premio_tesoro") }
        };
        juego.sonido = control.AddComponent<AudioSource>();
        juego.sonido.playOnAwake = false;
        juego.sonido.volume = 0.5f;
        juego.voltear = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sonidos/voltear.wav");
        juego.acierto = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sonidos/pareja.wav");
        juego.ganar = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sonidos/victoria.wav");
        juego.guardian.impacto = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sonidos/impacto_sello.wav");
        juego.guardian.onda = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sonidos/onda_guardian.wav");
        juego.guardian.final = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sonidos/sello_final.wav");
        juego.guardian.musica = control.AddComponent<AudioSource>();
        juego.guardian.musica.clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sonidos/musica_camara.wav");
        juego.guardian.musica.playOnAwake = false;
        juego.guardian.musica.loop = true;
        juego.guardian.musica.volume = 0.24f;

        GameObject sessionObject = new GameObject("AR Session");
        ar.sesion = sessionObject.AddComponent<ARSession>();
        ar.sesion.attemptUpdate = true;
        sessionObject.AddComponent<ARInputManager>();
        ar.sesion.enabled = false;
        GameObject originObject = new GameObject("XR Origin");
        XROrigin origin = originObject.AddComponent<XROrigin>();
        origin.CameraYOffset = 0;
        GameObject offset = new GameObject("Camera Offset");
        offset.transform.SetParent(originObject.transform, false);
        origin.CameraFloorOffsetObject = offset;
        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.SetParent(offset.transform, false);
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Fondo;
        camera.nearClipPlane = 0.01f;
        camera.farClipPlane = 30f;
        cameraObject.AddComponent<AudioListener>();
        origin.Camera = camera;
        ar.camara = camera;
        ARCameraManager manager = cameraObject.AddComponent<ARCameraManager>();
        manager.autoFocusRequested = true;
        ARCameraBackground background = cameraObject.AddComponent<ARCameraBackground>();
        // El componente de Unity aplica la posición del visor/celular a la cámara.
        TrackedPoseDriver pose = cameraObject.AddComponent<TrackedPoseDriver>();
        pose.SetPoseSource(TrackedPoseDriver.DeviceType.GenericXRDevice, TrackedPoseDriver.TrackedPose.Center);
        pose.UseRelativeTransform = false;
        bool android = EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android;
        manager.enabled = false;
        background.enabled = false;
        pose.enabled = false;
        if (!android)
        {
            camera.orthographic = true;
            camera.orthographicSize = 2.85f;
            cameraObject.transform.localPosition = new Vector3(0, 0, -8);
        }

        XRReferenceImageLibrary library = AssetDatabase.LoadAssetAtPath<XRReferenceImageLibrary>("Assets/Configuracion/ImagenCartal.asset");
        if (library == null)
        {
            library = ScriptableObject.CreateInstance<XRReferenceImageLibrary>();
            AssetDatabase.CreateAsset(library, "Assets/Configuracion/ImagenCartal.asset");
            library.Add();
        }
        Texture2D marcador = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Arte/marcador_cartal.png");
        library.SetName(0, "Cartal");
        library.SetTexture(0, marcador, true);
        library.SetSpecifySize(0, true);
        library.SetSize(0, new Vector2(0.20f, 0.20f));
        EditorUtility.SetDirty(library);
        while (library.count < 3) library.Add();
        for (int i = 1; i < 3; i++)
        {
            library.SetName(i, juego.niveles[i].marcador);
            library.SetTexture(i, AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Arte/marcador_" + (i == 1 ? "biblioteca" : "tesoro") + ".png"), true);
            library.SetSpecifySize(i, true);
            library.SetSize(i, new Vector2(0.20f, 0.20f));
        }
        ar.anclas = originObject.AddComponent<ARAnchorManager>();
        ar.anclas.enabled = false;
        ar.imagenes = originObject.AddComponent<ARTrackedImageManager>();
        ar.imagenes.referenceLibrary = library;
        ar.imagenes.enabled = false;

        GameObject tablero = new GameObject("Tablero de ocho cartas");
        ar.tablero = tablero;
        ar.paisajes = new[] { SpriteInterfaz("sala_cripta"), SpriteInterfaz("sala_biblioteca"), SpriteInterfaz("sala_tesoro"), SpriteInterfaz("sala_camara") };
        ar.paisaje = Dibujar("Paisaje", ar.paisajes[0], null, new Vector3(0, 0, 10), -30);
        ar.paisaje.color = new Color32(160, 151, 169, 255);
        ar.paisaje.gameObject.SetActive(false);
        juego.fondoTablero = Dibujar("Piedras del tablero", Sprite("tablero"), tablero.transform, Vector3.zero, -10);
        juego.interiorSalida = Dibujar("Interior de la salida", Sprite("salida"), tablero.transform, new Vector3(0, 1.40f, -0.02f), -2).gameObject;
        juego.interiorSalida.transform.localScale = Vector3.one * 1.35f;
        juego.fondoCamara = Sprite("tablero_camara");
        juego.guardian.trazo = Sprite("trazo_rayo");
        juego.guardian.poses = new[] { Sprite("guardian_1"), Sprite("guardian_2"), Sprite("guardian_3") };
        juego.guardian.figura = Dibujar("Guardián", juego.guardian.poses[0], tablero.transform, new Vector3(0, 1.38f, -0.07f), 1);
        juego.guardian.figura.transform.localScale = Vector3.one * 0.72f;
        juego.guardian.figura.gameObject.SetActive(false);
        GameObject ambiente = new GameObject("Luz ambiental");
        ambiente.transform.SetParent(tablero.transform, false);
        juego.ambiente = ambiente.AddComponent<AmbienteCartal>();
        juego.ambiente.mota = SpriteInterfaz("mota");
        Sprite halo = SpriteInterfaz("halo");
        juego.ambiente.brilloIzquierdo = Dibujar("Halo izquierdo", halo, ambiente.transform, new Vector3(-1.62f, 1.27f, -0.06f), -7);
        juego.ambiente.brilloDerecho = Dibujar("Halo derecho", halo, ambiente.transform, new Vector3(1.62f, 1.27f, -0.06f), -7);
        juego.ambiente.brilloIzquierdo.transform.localScale = Vector3.one * 1.78f;
        juego.ambiente.brilloDerecho.transform.localScale = Vector3.one * 1.78f;
        GameObject bisagra = new GameObject("Bisagra de la puerta");
        bisagra.transform.SetParent(tablero.transform, false);
        bisagra.transform.localPosition = new Vector3(-0.43f, 1.40f, -0.06f);
        juego.premio = Dibujar("Puerta", Sprite("puerta"), bisagra.transform, new Vector3(0.43f, 0, 0), -1);
        juego.premio.transform.localScale = Vector3.one * 1.35f;
        juego.puerta = bisagra.transform;
        juego.cartas = new Carta[8];
        for (int i = 0; i < 8; i++)
        {
            Vector3 posicion = new Vector3((i % 4 - 1.5f) * 0.90f, i < 4 ? 0.12f : -1.20f, -0.12f);
            GameObject objetoCarta = new GameObject("Carta " + (i + 1));
            objetoCarta.transform.SetParent(tablero.transform, false);
            objetoCarta.transform.localPosition = posicion;
            objetoCarta.transform.localScale = Vector3.one * 1.10f;
            SpriteRenderer renderer = Dibujar("Cara", Sprite("reverso"), objetoCarta.transform, Vector3.zero, 2);
            Carta carta = objetoCarta.AddComponent<Carta>();
            carta.dibujo = renderer;
            carta.reverso = Sprite("reverso");
            BoxCollider collider = objetoCarta.AddComponent<BoxCollider>();
            collider.size = new Vector3(0.64f, 0.88f, 0.08f);
            juego.cartas[i] = carta;
        }

        GameObject ui = new GameObject("Interfaz", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = ui.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        CanvasScaler scaler = ui.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 1;
        GameObject events = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        juego.hud = Panel("Indicaciones", ui.transform, new Vector2(0, 0), Vector2.one, Color.clear);
        Vestir(Panel("Fondo superior", juego.hud.transform, new Vector2(0.025f, 0.84f), new Vector2(0.975f, 0.995f), Color.white), panelPiel, false);
        juego.tituloNivel = Texto("Titulo pequeño", "CARTAL", juego.hud.transform, new Vector2(0.10f, 0.943f), new Vector2(0.9f, 0.987f), 38, Oro);
        juego.contador = Texto("Contador", "PAREJAS  0 / 4", juego.hud.transform, new Vector2(0.04f, 0.905f), new Vector2(0.47f, 0.94f), 27, Color.white);
        juego.reloj = Texto("Cronometro", "TIEMPO 00:00.00", juego.hud.transform, new Vector2(0.50f, 0.905f), new Vector2(0.96f, 0.94f), 27, Color.white);
        juego.recordHud = Texto("Record HUD", "MEJOR --:--.--", juego.hud.transform, new Vector2(0.05f, 0.875f), new Vector2(0.95f, 0.902f), 24, Oro);
        juego.mensaje = Texto("Instruccion", "APUNTA A LA IMAGEN DE LA CRIPTA", juego.hud.transform, new Vector2(0.04f, 0.843f), new Vector2(0.96f, 0.874f), 23, Oro);
        ar.fijar = Boton("FIJAR TABLERO", juego.hud.transform, new Vector2(0.04f, 0.10f), new Vector2(0.48f, 0.16f), ar.FijarTablero);
        ar.reubicar = Boton("REUBICAR", juego.hud.transform, new Vector2(0.52f, 0.10f), new Vector2(0.96f, 0.16f), ar.Reubicar);
        Boton("PAUSA", juego.hud.transform, new Vector2(0.32f, 0.025f), new Vector2(0.68f, 0.085f), juego.AlternarPausa);
        AnimarTexto(juego.mensaje, Oro, new Color32(255, 232, 181, 255));
        AnimarTexto(juego.contador, Color.white, new Color32(151, 235, 205, 255));
        PrepararHudHistoria(juego);

        juego.menu = Panel("Menu inicial", ui.transform, Vector2.zero, Vector2.one, Fondo);
        Transform inicio = Marco(juego.menu, true);
        Texto("Nombre", "CARTAL", inicio, new Vector2(0.06f, 0.81f), new Vector2(0.94f, 0.94f), 125, new Color32(255, 229, 179, 255)).font = fuente;
        Texto("Lema", "LOS TRES SELLOS", inicio, new Vector2(0.08f, 0.763f), new Vector2(0.92f, 0.82f), 36, Oro);
        Vestir(Panel("Fondo de progreso", inicio, new Vector2(0.19f, 0.307f), new Vector2(0.81f, 0.38f), Color.white), panelPiel, false);
        string[] sellos = { "carta_calavera", "carta_libro", "carta_gema" };
        juego.sellosInicio = new UnityEngine.UI.Image[3];
        for (int i = 0; i < sellos.Length; i++)
            juego.sellosInicio[i] = Icono(sellos[i], Sprite(sellos[i]), inicio, new Vector2(0.215f + i * 0.049f, 0.32f),
                new Vector2(0.258f + i * 0.049f, 0.367f));
        juego.progreso = Texto("Progreso", "SELLOS RECUPERADOS 0 / 3", inicio, new Vector2(0.38f, 0.334f), new Vector2(0.79f, 0.375f), 33, new Color32(255, 226, 175, 255));
        juego.recordMenu = Texto("Record menu", "", inicio, new Vector2(0.38f, 0.307f), new Vector2(0.79f, 0.337f), 25, Color.white);
        MarcarPrincipal(Boton("JUGAR", inicio, new Vector2(0.12f, 0.219f), new Vector2(0.88f, 0.299f), juego.Explorar));
        Boton("SELLOS", inicio, new Vector2(0.12f, 0.142f), new Vector2(0.485f, 0.207f), juego.AbrirColeccion);
        Boton("AJUSTES", inicio, new Vector2(0.515f, 0.142f), new Vector2(0.88f, 0.207f), juego.AbrirAjustes);
        Boton("ACERCA DE", inicio, new Vector2(0.12f, 0.058f), new Vector2(0.485f, 0.121f), juego.AbrirAcercaDe);
        Boton("SALIR", inicio, new Vector2(0.515f, 0.058f), new Vector2(0.88f, 0.121f), juego.Salir);

        juego.modos = Panel("Modo de juego", ui.transform, Vector2.zero, Vector2.one, Fondo);
        Transform modos = Marco(juego.modos, false);
        Texto("Título modos", "¿CÓMO QUIERES JUGAR?", modos, new Vector2(0.05f, 0.84f), new Vector2(0.95f, 0.94f), 62, Oro);
        juego.estadoAR = Texto("Estado AR", "", modos, new Vector2(0.08f, 0.748f), new Vector2(0.92f, 0.824f), 32, Color.white);
        AnimarTexto(juego.estadoAR, Color.white, new Color32(159, 220, 233, 255));
        juego.botonAR = TarjetaModo("EXPLORAR CON CAMARA", "Explorar con cámara", "Encuentra las imágenes y juega sobre ellas. Requiere ARCore.",
            "modo_ar", modos, 0.56f, ar.ComprobarCompatibilidad);
        TarjetaModo("JUGAR SIN CAMARA", "Jugar sin cámara", "Elige un nivel y juega con el tablero en pantalla.",
            "modo_tablero", modos, 0.375f, juego.SinCamara);
        juego.entrarCamaraAR = TarjetaModo("CÁMARA FINAL EN AR", "Cámara final en AR", "Reúne los tres sellos para enfrentarte al Guardián.",
            "modo_final", modos, 0.19f, juego.CamaraDeLosSellosAR);
        Boton("VOLVER", modos, new Vector2(0.2f, 0.04f), new Vector2(0.8f, 0.11f), juego.VolverAlMenu);
        juego.modos.SetActive(false);

        juego.selector = Panel("Elegir nivel", ui.transform, Vector2.zero, Vector2.one, Fondo);
        Marco(juego.selector, false);
        Texto("Titulo niveles", "LOS TRES SELLOS", juego.selector.transform, new Vector2(0.05f, 0.88f), new Vector2(0.95f, 0.97f), 52, Oro);
        juego.ranurasSellos = new UnityEngine.UI.Image[3];
        for (int i = 0; i < sellos.Length; i++)
        {
            Vector2 minimo = new Vector2(0.30f + i * 0.14f, 0.81f);
            Vector2 maximo = minimo + new Vector2(0.12f, 0.068f);
            GameObject ranura = Panel("Ranura " + (i + 1), juego.selector.transform, minimo, maximo, new Color32(49, 40, 54, 255));
            ranura.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;
            juego.ranurasSellos[i] = Icono(sellos[i], Sprite(sellos[i]), ranura.transform, new Vector2(0.12f, 0.07f), new Vector2(0.88f, 0.93f));
        }
        juego.resumenNiveles = new Text[3];
        UnityEngine.Events.UnityAction[] acciones = { juego.Cripta, juego.Biblioteca, juego.Tesoro };
        for (int i = 0; i < 3; i++)
        {
            float y = 0.64f - i * 0.17f;
            GameObject tarjeta = Panel("Nivel " + (i + 1), juego.selector.transform, new Vector2(0.07f, y), new Vector2(0.93f, y + 0.15f), new Color32(40, 38, 50, 255));
            Vestir(tarjeta, panelPiel, false);
            Icono("Personaje del nivel", juego.historia.personajes[i], tarjeta.transform, new Vector2(0.025f, 0.08f), new Vector2(0.28f, 0.92f));
            Boton(juego.niveles[i].nombre.ToUpperInvariant(), tarjeta.transform, new Vector2(0.31f, 0.40f), new Vector2(0.96f, 0.89f), acciones[i]);
            juego.resumenNiveles[i] = Texto("Estado", "", tarjeta.transform, new Vector2(0.29f, 0.06f), new Vector2(0.98f, 0.35f), 20, Oro);
        }
        juego.entrarCamara = Boton("CÁMARA DE LOS SELLOS", juego.selector.transform, new Vector2(0.07f, 0.17f), new Vector2(0.93f, 0.235f), juego.CamaraDeLosSellos);
        Ajustar(juego.entrarCamara.GetComponentInChildren<UnityEngine.UI.Text>().rectTransform, new Vector2(0.16f, 0.05f), new Vector2(0.97f, 0.95f));
        Icono("Puerta de la Cámara", Sprite("puerta"), juego.entrarCamara.transform, new Vector2(0.03f, 0.08f), new Vector2(0.15f, 0.92f));
        juego.estadoCamara = Texto("Estado de la Cámara", "", juego.selector.transform, new Vector2(0.05f, 0.116f), new Vector2(0.95f, 0.166f), 21, Oro);
        Boton("VOLVER", juego.selector.transform, new Vector2(0.2f, 0.045f), new Vector2(0.8f, 0.11f), juego.VolverAlMenu);
        juego.selector.SetActive(false);

        juego.acercaDe = Panel("Acerca de", ui.transform, Vector2.zero, Vector2.one, Fondo);
        Marco(juego.acercaDe, false);
        Texto("Titulo acerca", "ACERCA DE CARTAL", juego.acercaDe.transform, new Vector2(0.05f, 0.89f), new Vector2(0.95f, 0.96f), 50, Oro);
        TextAsset equipo = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Resources/Equipo.txt");
        if (equipo == null) throw new Exception("Faltan los datos de Assets/Resources/Equipo.txt");
        Text integrantes = Texto("Equipo", equipo.text, juego.acercaDe.transform, new Vector2(0.10f, 0.20f), new Vector2(0.90f, 0.86f), 27, Color.white);
        integrantes.alignment = TextAnchor.UpperLeft;
        Boton("VOLVER", juego.acercaDe.transform, new Vector2(0.20f, 0.075f), new Vector2(0.8f, 0.145f), juego.VolverAlMenu);
        juego.acercaDe.SetActive(false);

        Transform resultados = Columna(ui.transform, "Resultados");
        juego.victoria = Panel("Victoria", resultados, new Vector2(0.045f, 0.14f), new Vector2(0.955f, 0.73f), Color.white);
        Vestir(juego.victoria, panelPiel, true);
        AnimarPantalla(juego.victoria, juego.victoria.transform);
        Icono("Emblema de victoria", SpriteInterfaz("modo_final"), juego.victoria.transform, new Vector2(0.415f, 0.852f), new Vector2(0.585f, 0.99f));
        juego.tituloVictoria = Texto("Resultado", "CRIPTA ABIERTA", juego.victoria.transform, new Vector2(0.04f, 0.744f), new Vector2(0.96f, 0.852f), 50, Oro);
        juego.iconosSellos = new UnityEngine.UI.Image[3];
        for (int i = 0; i < sellos.Length; i++)
            juego.iconosSellos[i] = Icono(sellos[i], Sprite(sellos[i]), juego.victoria.transform,
                new Vector2(0.27f + 0.16f * i, 0.61f), new Vector2(0.41f + 0.16f * i, 0.745f));
        juego.historia.epilogo = TextoNarrativo("Epílogo", juego.victoria.transform, new Vector2(0.08f, 0.46f), new Vector2(0.92f, 0.61f), 38);
        juego.resumenVictoria = Texto("Tiempo final", "TIEMPO 00:00.00", juego.victoria.transform, new Vector2(0.04f, 0.34f), new Vector2(0.96f, 0.46f), 31, Color.white);
        Boton("VOLVER A JUGAR", juego.victoria.transform, new Vector2(0.07f, 0.19f), new Vector2(0.93f, 0.32f), juego.Jugar);
        UnityEngine.UI.Button continuar = Boton("BUSCAR OTRO SELLO", juego.victoria.transform, new Vector2(0.07f, 0.04f), new Vector2(0.93f, 0.17f), juego.ContinuarVictoria);
        MarcarPrincipal(continuar);
        juego.siguienteVictoria = continuar.GetComponentInChildren<UnityEngine.UI.Text>();
        juego.victoria.SetActive(false);
        PrepararDerrota(juego, resultados);
        PrepararExtras(juego, preferencias, ui.transform);
        Columna(juego.hud.transform, "Contenido");
        RecogerContenido(juego.hud);
        RecogerContenido(juego.selector);
        RecogerContenido(juego.acercaDe);
        GameObject zonaSegura = new GameObject("Zona segura", typeof(RectTransform), typeof(ZonaSeguraCartal));
        zonaSegura.transform.SetParent(ui.transform, false);
        Ajustar(zonaSegura.GetComponent<RectTransform>(), Vector2.zero, Vector2.one);
        foreach (Transform pantalla in ui.transform.Cast<Transform>().Where(p => p != zonaSegura.transform).ToArray())
            pantalla.SetParent(zonaSegura.transform, false);
        juego.hud.SetActive(false);
        tablero.SetActive(false);

        PlayerSettings.companyName = "PGM611";
        PlayerSettings.productName = "Cartal";
        PlayerSettings.bundleVersion = "0.4.1";
        PlayerSettings.Android.bundleVersionCode = 6;
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.pgm611.cartal");
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 900;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel25;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Android, ManagedStrippingLevel.Low);
        PlayerSettings.stripEngineCode = true;
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3 });
        SerializedObject settings = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
        settings.FindProperty("activeInputHandler").intValue = 0;
        settings.ApplyModifiedPropertiesWithoutUndo();
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), Escena);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(Escena, true) };
        ConfigurarXR();
        AssetDatabase.SaveAssets();
        Debug.Log("CARTAL_ESCENA_PREPARADA Unity=" + Application.unityVersion);
    }

    private static void ConfigurarXR()
    {
        ARCoreSettings proveedor = ARCoreSettings.currentSettings;
        if (proveedor == null)
        {
            proveedor = ScriptableObject.CreateInstance<ARCoreSettings>();
            AssetDatabase.CreateAsset(proveedor, "Assets/Configuracion/ARCore.asset");
            ARCoreSettings.currentSettings = proveedor;
        }
        proveedor.requirement = ARCoreSettings.Requirement.Optional;
        proveedor.depth = ARCoreSettings.Requirement.Optional;
        EditorUtility.SetDirty(proveedor);
        XRGeneralSettingsPerBuildTarget perTarget = AssetDatabase.LoadAssetAtPath<XRGeneralSettingsPerBuildTarget>("Assets/Configuracion/XR.asset");
        if (perTarget == null)
        {
            perTarget = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
            AssetDatabase.CreateAsset(perTarget, "Assets/Configuracion/XR.asset");
            XRGeneralSettings general = ScriptableObject.CreateInstance<XRGeneralSettings>();
            general.name = "Android XR";
            XRManagerSettings manager = ScriptableObject.CreateInstance<XRManagerSettings>();
            manager.name = "Android XR Manager";
            manager.automaticLoading = true;
            manager.automaticRunning = true;
            general.Manager = manager;
            general.InitManagerOnStart = true;
            AssetDatabase.AddObjectToAsset(general, perTarget);
            AssetDatabase.AddObjectToAsset(manager, perTarget);
            perTarget.SetSettingsForBuildTarget(BuildTargetGroup.Android, general);
        }
        EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey, perTarget, true);
        XRGeneralSettings android = perTarget.SettingsForBuildTarget(BuildTargetGroup.Android);
        if (!XRPackageMetadataStore.AssignLoader(android.Manager, "UnityEngine.XR.ARCore.ARCoreLoader", BuildTargetGroup.Android))
        {
            throw new Exception("No se pudo configurar ARCore");
        }
        EditorUtility.SetDirty(perTarget);
        EditorUtility.SetDirty(android);
        EditorUtility.SetDirty(android.Manager);
    }

    [MenuItem("Cartal/Compilar Windows")]
    public static void Windows()
    {
        Preparar();
        Compilar(BuildTarget.StandaloneWindows64, "../Entrega/Windows/Cartal.exe");
    }

    [MenuItem("Cartal/Compilar Android")]
    public static void Android()
    {
#if UNITY_ANDROID
        // El lanzador puede indicar herramientas en D: para evitar rutas demasiado largas.
        string herramientas = Environment.GetEnvironmentVariable("CARTAL_ANDROID_TOOLS");
        if (!string.IsNullOrEmpty(herramientas))
        {
            // Estas rutas solo configuran la compilación; no se utilizan durante el juego.
            UnityEditor.Android.AndroidExternalToolsSettings.jdkRootPath = Path.Combine(herramientas, "OpenJDK");
            UnityEditor.Android.AndroidExternalToolsSettings.ndkRootPath = Path.Combine(herramientas, "android-ndk-r27c");
            UnityEditor.Android.AndroidExternalToolsSettings.sdkRootPath = Environment.GetEnvironmentVariable("ANDROID_HOME");
        }
#endif
        EditorUserBuildSettings.buildAppBundle = false;
        EditorUserBuildSettings.development = false;
        EditorUserBuildSettings.allowDebugging = false;
        Preparar();
        Compilar(BuildTarget.Android, "../Entrega/Cartal.apk");
    }

    private static void Compilar(BuildTarget target, string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { Escena }, locationPathName = path, target = target, options = target == BuildTarget.Android ? BuildOptions.CompressWithLz4HC : BuildOptions.None });
        if (report.summary.result != BuildResult.Succeeded)
        {
            throw new Exception("Falló la compilación: " + report.summary.result);
        }
        Debug.Log("CARTAL_BUILD_OK " + target + " Unity=" + Application.unityVersion + " bytes=" + report.summary.totalSize);
    }

    private static Sprite Sprite(string nombre) => AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Arte/" + nombre + ".png");

    private static Sprite SpriteInterfaz(string nombre) => AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Interfaz/" + nombre + ".png");

    private static void CargarInterfaz()
    {
        foreach (string ruta in Directory.GetFiles("Assets/Interfaz", "*.png"))
        {
            var textura = (TextureImporter)AssetImporter.GetAtPath(ruta.Replace('\\', '/'));
            bool cortado = new[] { "panel", "boton", "principal" }.Contains(Path.GetFileNameWithoutExtension(ruta));
            textura.textureType = TextureImporterType.Sprite;
            textura.spriteImportMode = SpriteImportMode.Single;
            textura.spriteBorder = cortado ? new Vector4(22, 22, 22, 22) : Vector4.zero;
            textura.filterMode = ruta.Contains("mota") ? FilterMode.Point : FilterMode.Bilinear;
            textura.mipmapEnabled = false;
            textura.alphaIsTransparency = true;
            textura.maxTextureSize = 2048;
            textura.SaveAndReimport();
        }
        panelPiel = SpriteInterfaz("panel");
        botonPiel = SpriteInterfaz("boton");
        principalPiel = SpriteInterfaz("principal");
        vineta = SpriteInterfaz("vineta");
        portada = SpriteInterfaz("portada");
    }

    private static Transform Marco(GameObject pantalla, bool esPortada)
    {
        CrearMarco(pantalla, esPortada);
        return pantalla.transform.Find("Contenido");
    }

    private static void CrearMarco(GameObject pantalla, bool esPortada)
    {
        Transform contenido = Columna(pantalla.transform, "Contenido");
        if (esPortada || portada != null)
        {
            Transform caja = new GameObject("Marco de ilustración", typeof(RectTransform), typeof(UnityEngine.UI.RectMask2D)).transform;
            caja.SetParent(contenido, false);
            Ajustar((RectTransform)caja, Vector2.zero, Vector2.one);
            Sprite arte = portada != null ? portada : Sprite("marcador_cartal");
            UnityEngine.UI.Image imagen = Icono("Ilustración", arte, caja, Vector2.zero, Vector2.one);
            var aspecto = imagen.gameObject.AddComponent<UnityEngine.UI.AspectRatioFitter>();
            aspecto.aspectMode = esPortada && portada == null ? UnityEngine.UI.AspectRatioFitter.AspectMode.FitInParent
                : UnityEngine.UI.AspectRatioFitter.AspectMode.EnvelopeParent;
            aspecto.aspectRatio = arte.rect.width / arte.rect.height;
            imagen.color = esPortada ? Color.white : new Color(0.43f, 0.33f, 0.53f, 0.47f);
            UnityEngine.UI.Image velo = Icono("Viñeta", vineta, caja, Vector2.zero, Vector2.one);
            velo.preserveAspect = false;
        }
        AnimarPantalla(pantalla, contenido);
    }

    private static Transform Columna(Transform padre, string nombre)
    {
        GameObject columna = new GameObject(nombre, typeof(RectTransform));
        columna.transform.SetParent(padre, false);
        Ajustar(columna.GetComponent<RectTransform>(), new Vector2(0.5f, 0), new Vector2(0.5f, 1));
        columna.AddComponent<ColumnaCartal>();
        return columna.transform;
    }

    private static UnityEngine.UI.Button TarjetaModo(string id, string titulo, string detalle, string sprite, Transform padre,
        float y, UnityEngine.Events.UnityAction accion)
    {
        UnityEngine.UI.Button tarjeta = Boton(id, padre, new Vector2(0.07f, y), new Vector2(0.93f, y + 0.151f), accion);
        UnityEngine.UI.Text nombre = tarjeta.GetComponentInChildren<UnityEngine.UI.Text>();
        nombre.text = titulo;
        nombre.fontSize = 44;
        nombre.resizeTextMaxSize = 44;
        nombre.alignment = TextAnchor.MiddleLeft;
        Ajustar(nombre.rectTransform, new Vector2(0.25f, 0.49f), new Vector2(0.93f, 0.90f));
        var nota = TextoNarrativo("Descripción", tarjeta.transform, new Vector2(0.25f, 0.11f), new Vector2(0.93f, 0.49f), 33);
        nota.text = detalle;
        nota.alignment = TextAnchor.UpperLeft;
        Icono("Icono", SpriteInterfaz(sprite), tarjeta.transform, new Vector2(0.05f, 0.22f), new Vector2(0.20f, 0.78f));
        return tarjeta;
    }

    private static void PrepararDerrota(JuegoMemoria juego, Transform padre)
    {
        juego.derrota = Panel("Derrota", padre, new Vector2(0.045f, 0.22f), new Vector2(0.955f, 0.74f), Color.white);
        Vestir(juego.derrota, panelPiel, true);
        AnimarPantalla(juego.derrota, juego.derrota.transform);
        Icono("Corazón roto", SpriteInterfaz("corazon_roto"), juego.derrota.transform, new Vector2(0.39f, 0.77f), new Vector2(0.61f, 0.95f));
        Texto("Título", "EL GUARDIÁN RESISTE", juego.derrota.transform, new Vector2(0.06f, 0.65f), new Vector2(0.94f, 0.77f),
            47, new Color32(255, 180, 195, 255));
        juego.resumenDerrota = TextoNarrativo("Mensaje de Luma", juego.derrota.transform, new Vector2(0.10f, 0.43f), new Vector2(0.90f, 0.65f), 40);
        MarcarPrincipal(Boton("REINTENTAR COMBATE", juego.derrota.transform, new Vector2(0.09f, 0.22f), new Vector2(0.91f, 0.38f), juego.Jugar));
        Boton("VOLVER AL MENÚ", juego.derrota.transform, new Vector2(0.09f, 0.055f), new Vector2(0.91f, 0.19f), juego.VolverAlMenu);
        juego.derrota.SetActive(false);
    }

    private static void RecogerContenido(GameObject pantalla)
    {
        Transform columna = pantalla.transform.Find("Contenido");
        Transform[] hijos = pantalla.transform.Cast<Transform>().Where(hijo => hijo != columna).ToArray();
        foreach (Transform hijo in hijos) hijo.SetParent(columna, false);
    }

    private static void Vestir(GameObject objeto, Sprite textura, bool cubre)
    {
        var imagen = objeto.GetComponent<UnityEngine.UI.Image>();
        imagen.sprite = textura;
        imagen.type = UnityEngine.UI.Image.Type.Sliced;
        imagen.color = Color.white;
        imagen.raycastTarget = cubre;
    }

    private static void MarcarPrincipal(UnityEngine.UI.Button boton)
    {
        Vestir(boton.gameObject, principalPiel, true);
        boton.GetComponentInChildren<UnityEngine.UI.Text>().color = new Color32(31, 23, 33, 255);
        boton.GetComponentInChildren<UnityEngine.UI.Text>().fontSize = 38;
        boton.GetComponentInChildren<UnityEngine.UI.Text>().resizeTextMaxSize = 38;
    }

    private static void AnimarPantalla(GameObject pantalla, Transform contenido)
    {
        var animacion = pantalla.AddComponent<PantallaCartal>();
        animacion.grupo = contenido.gameObject.AddComponent<CanvasGroup>();
        animacion.contenido = (RectTransform)contenido;
        animacion.grupo.alpha = 1;
    }

    private static void AnimarTexto(UnityEngine.UI.Text texto, Color normal, Color acento)
    {
        var indicio = texto.gameObject.AddComponent<IndicioCartal>();
        indicio.texto = texto;
        indicio.normal = normal;
        indicio.acento = acento;
    }

    private static void PrepararExtras(JuegoMemoria juego, PreferenciasCartal preferencias, Transform padre)
    {
        juego.coleccion = Panel("Colección de sellos", padre, Vector2.zero, Vector2.one, Fondo);
        Transform coleccion = Marco(juego.coleccion, false);
        Texto("Título", "TUS SELLOS", coleccion, new Vector2(0.08f, 0.82f), new Vector2(0.92f, 0.96f), 57, Oro);
        juego.sellosColeccion = new UnityEngine.UI.Image[3];
        juego.notasColeccion = new UnityEngine.UI.Text[3];
        string[] nombres = { "EL SELLO DE LA CRIPTA", "EL SELLO DE LA BIBLIOTECA", "EL SELLO DEL TESORO" };
        string[] simbolos = { "carta_calavera", "carta_libro", "carta_gema" };
        for (int i = 0; i < 3; i++)
        {
            float y = 0.62f - 0.18f * i;
            GameObject bloque = Panel(nombres[i], coleccion, new Vector2(0.075f, y), new Vector2(0.925f, y + 0.152f), Color.white);
            Vestir(bloque, panelPiel, false);
            juego.sellosColeccion[i] = Icono(simbolos[i], Sprite(simbolos[i]), bloque.transform,
                new Vector2(0.03f, 0.10f), new Vector2(0.26f, 0.90f));
            Texto("Nombre", nombres[i], bloque.transform, new Vector2(0.27f, 0.44f), new Vector2(0.97f, 0.90f), 27, Oro);
            juego.notasColeccion[i] = TextoNarrativo("Progreso del sello", bloque.transform,
                new Vector2(0.29f, 0.11f), new Vector2(0.95f, 0.44f), 30);
        }
        juego.estadoLumaColeccion = TextoNarrativo("Ayuda desbloqueable", coleccion, new Vector2(0.10f, 0.14f), new Vector2(0.90f, 0.24f), 37);
        Boton("VOLVER", coleccion, new Vector2(0.17f, 0.055f), new Vector2(0.83f, 0.13f), juego.VolverAlMenu);
        juego.coleccion.SetActive(false);

        juego.pausa = Panel("Pausa", padre, Vector2.zero, Vector2.one, new Color32(15, 11, 21, 232));
        Transform pausa = Marco(juego.pausa, false);
        GameObject pausaTarjeta = Panel("Tarjeta", pausa, new Vector2(0.09f, 0.29f), new Vector2(0.91f, 0.73f), Color.white);
        Vestir(pausaTarjeta, panelPiel, false);
        Texto("Título", "PAUSA", pausaTarjeta.transform, new Vector2(0.06f, 0.73f), new Vector2(0.94f, 0.97f), 60, Oro);
        MarcarPrincipal(Boton("REANUDAR", pausaTarjeta.transform, new Vector2(0.12f, 0.54f), new Vector2(0.88f, 0.72f), juego.AlternarPausa));
        Boton("AJUSTES", pausaTarjeta.transform, new Vector2(0.12f, 0.34f), new Vector2(0.88f, 0.51f), juego.AbrirAjustes);
        juego.cambiarImagen = Boton("ESCANEAR OTRA IMAGEN", pausaTarjeta.transform, new Vector2(0.12f, 0.15f), new Vector2(0.88f, 0.32f), juego.EscanearOtraImagen);
        juego.cambiarImagen.gameObject.SetActive(false);
        Boton("SALIR AL MENÚ", pausaTarjeta.transform, new Vector2(0.12f, 0.01f), new Vector2(0.88f, 0.14f), juego.VolverAlMenu);
        juego.pausa.SetActive(false);

        juego.ajustes = Panel("Ajustes", padre, Vector2.zero, Vector2.one, Fondo);
        Transform ajustes = Marco(juego.ajustes, false);
        Texto("Título", "AJUSTES", ajustes, new Vector2(0.06f, 0.79f), new Vector2(0.94f, 0.94f), 62, Oro);
        GameObject sonido = Panel("Sonido", ajustes, new Vector2(0.075f, 0.54f), new Vector2(0.925f, 0.74f), Color.white);
        Vestir(sonido, panelPiel, false);
        Texto("Volumen", "VOLUMEN", sonido.transform, new Vector2(0.06f, 0.58f), new Vector2(0.64f, 0.94f), 33, Oro);
        preferencias.porcentaje = Texto("Nivel", "80%", sonido.transform, new Vector2(0.69f, 0.58f), new Vector2(0.95f, 0.94f), 29, Oro);
        GameObject controlVolumen = Panel("Ajustar volumen", sonido.transform, new Vector2(0.1f, 0.17f), new Vector2(0.9f, 0.56f), new Color32(38, 29, 48, 255));
        var deslizador = controlVolumen.AddComponent<UnityEngine.UI.Slider>();
        UnityEngine.UI.Image relleno = Icono("Nivel de volumen", principalPiel, controlVolumen.transform, new Vector2(0.018f, 0.22f), new Vector2(0.982f, 0.78f));
        relleno.type = UnityEngine.UI.Image.Type.Sliced;
        relleno.preserveAspect = false;
        deslizador.fillRect = relleno.rectTransform;
        deslizador.targetGraphic = controlVolumen.GetComponent<UnityEngine.UI.Image>();
        UnityEditor.Events.UnityEventTools.AddPersistentListener(deslizador.onValueChanged, preferencias.CambiarVolumen);
        preferencias.volumen = deslizador;
        preferencias.valorMovimiento = Boton("MOVIMIENTO REDUCIDO", ajustes, new Vector2(0.075f, 0.392f),
            new Vector2(0.925f, 0.475f), preferencias.CambiarMovimiento).GetComponentInChildren<UnityEngine.UI.Text>();
        var ayuda = TextoNarrativo("Ayuda de movimiento", ajustes, new Vector2(0.10f, 0.29f), new Vector2(0.90f, 0.375f), 32);
        ayuda.text = "Reduce pulsos, desplazamientos y partículas. Mantiene las señales del tablero.";
        Boton("VOLVER", ajustes, new Vector2(0.17f, 0.055f), new Vector2(0.83f, 0.13f), juego.CerrarAjustes);
        juego.ajustes.SetActive(false);
    }

    private static void PrepararHudHistoria(JuegoMemoria juego)
    {
        HistoriaCartal historia = juego.historia;
        historia.personajes = new[] { Sprite("nilo"), Sprite("ines"), Sprite("bruno"), Sprite("guardian_1") };
        historia.panel = Panel("Conversación", juego.hud.transform, new Vector2(0.055f, 0.168f),
            new Vector2(0.945f, 0.247f), new Color32(29, 26, 39, 242));
        Vestir(historia.panel, panelPiel, false);
        historia.panel.AddComponent<UnityEngine.UI.RectMask2D>();
        historia.retrato = Icono("Retrato", historia.personajes[0], historia.panel.transform,
            new Vector2(0.01f, 0.12f), new Vector2(0.15f, 0.88f));
        historia.luma = Icono("Luma", Sprite("luma"), historia.panel.transform,
            new Vector2(0.16f, 0.48f), new Vector2(0.23f, 0.88f));
        var voz = Panel("Voz", historia.panel.transform, new Vector2(0.24f, 0.09f), new Vector2(0.745f, 0.91f), Color.clear);
        historia.voz = voz.AddComponent<CanvasGroup>();
        historia.interlocutor = Texto("Interlocutor", "LUMA", voz.transform, new Vector2(0, 0.67f), new Vector2(1, 1), 30, new Color32(249, 207, 148, 255));
        historia.interlocutor.alignment = TextAnchor.MiddleLeft;
        historia.dialogo = TextoNarrativo("Diálogo", voz.transform, Vector2.zero, new Vector2(1, 0.68f), 34);
        historia.dialogo.alignment = TextAnchor.MiddleLeft;
        AnimarTexto(historia.dialogo, new Color32(241, 232, 218, 255), new Color32(255, 205, 132, 255));
        historia.pista = Boton("PISTA", historia.panel.transform,
            new Vector2(0.765f, 0.23f), new Vector2(0.974f, 0.77f), juego.PedirPista);
        historia.pistaTexto = historia.pista.GetComponentInChildren<UnityEngine.UI.Text>();
        historia.pistaTexto.fontSize = 31;
        historia.pistaTexto.resizeTextMaxSize = 31;

        GuardianCartal guardian = juego.guardian;
        guardian.indicador = Panel("Vida del Guardián", juego.hud.transform,
            new Vector2(0.075f, 0.764f), new Vector2(0.925f, 0.837f), Color.white);
        Vestir(guardian.indicador, panelPiel, false);
        guardian.indicador.AddComponent<UnityEngine.UI.RectMask2D>();
        Transform marco = guardian.indicador.transform;
        guardian.medidores = guardian.indicador.AddComponent<MedidoresCartal>();
        guardian.estado = Texto("Fase", "", marco, new Vector2(0.04f, 0.70f), new Vector2(0.75f, 0.98f), 33, Oro);
        guardian.estado.alignment = TextAnchor.MiddleLeft;
        guardian.medidores.puntos = Texto("Vida actual", "", marco, new Vector2(0.76f, 0.70f), new Vector2(0.96f, 0.98f), 32, Color.white);
        guardian.medidores.puntos.alignment = TextAnchor.MiddleRight;
        guardian.medidores.corazonEntero = SpriteInterfaz("corazon");
        guardian.medidores.corazonRoto = SpriteInterfaz("corazon_roto");
        guardian.medidores.segmentos = HileraIconos("Segmento", SpriteInterfaz("segmento_vida"), marco,
            new Vector2(0.035f, 0.48f), new Vector2(0.965f, 0.68f), juego.niveles.Sum(nivel => nivel.dibujos.Length), 0.105f, false);
        Texto("Jugador", "TÚ", marco, new Vector2(0.025f, 0.06f), new Vector2(0.12f, 0.43f), 28, new Color32(255, 198, 209, 255));
        guardian.medidores.corazones = HileraIconos("Corazón", guardian.medidores.corazonEntero, marco,
            new Vector2(0.12f, 0.06f), new Vector2(0.31f, 0.43f), GuardianCartal.CorazonesMaximos, 0.13f, true);
        Texto("Medidor de amenaza", "ATAQUE", marco, new Vector2(0.56f, 0.06f), new Vector2(0.72f, 0.43f), 28, new Color32(249, 205, 174, 255));
        guardian.medidores.marcas = HileraIconos("Carga", SpriteInterfaz("marca_ataque"), marco,
            new Vector2(0.74f, 0.10f), new Vector2(0.946f, 0.39f), GuardianCartal.CargaMaxima, 0.17f, true);
        guardian.indicador.SetActive(false);
        historia.panel.SetActive(false);
    }

    private static UnityEngine.UI.Image[] HileraIconos(string nombre, Sprite sprite, Transform padre, Vector2 minimo, Vector2 maximo, int cantidad,
        float separacion, bool proporcion)
    {
        var iconos = new UnityEngine.UI.Image[cantidad];
        float ancho = (maximo.x - minimo.x) / cantidad;
        for (int i = 0; i < cantidad; i++)
        {
            iconos[i] = Icono(nombre + " " + (i + 1), sprite, padre,
                new Vector2(minimo.x + ancho * (i + separacion), minimo.y),
                new Vector2(minimo.x + ancho * (i + 1 - separacion), maximo.y));
            iconos[i].preserveAspect = proporcion;
        }
        return iconos;
    }

    private static UnityEngine.UI.Image Icono(string nombre, Sprite sprite, Transform padre, Vector2 minimo, Vector2 maximo)
    {
        UnityEngine.UI.Image icono = Panel(nombre, padre, minimo, maximo, Color.white).GetComponent<UnityEngine.UI.Image>();
        icono.sprite = sprite;
        icono.preserveAspect = true;
        icono.raycastTarget = false;
        return icono;
    }

    private static UnityEngine.UI.Text TextoNarrativo(string nombre, Transform padre, Vector2 minimo, Vector2 maximo, int tamano)
    {
        UnityEngine.UI.Text texto = Texto(nombre, "", padre, minimo, maximo, tamano, new Color32(241, 232, 218, 255));
        texto.font = lectura;
        texto.resizeTextForBestFit = true;
        texto.resizeTextMinSize = Mathf.Min(20, tamano);
        texto.resizeTextMaxSize = tamano;
        texto.verticalOverflow = VerticalWrapMode.Truncate;
        return texto;
    }

    private static SpriteRenderer Dibujar(string nombre, Sprite sprite, Transform padre, Vector3 posicion, int orden)
    {
        GameObject objeto = new GameObject(nombre);
        objeto.transform.SetParent(padre, false);
        objeto.transform.localPosition = posicion;
        SpriteRenderer renderer = objeto.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = orden;
        return renderer;
    }

    private static GameObject Panel(string nombre, Transform padre, Vector2 minimo, Vector2 maximo, Color color)
    {
        GameObject objeto = new GameObject(nombre, typeof(RectTransform), typeof(Image));
        objeto.transform.SetParent(padre, false);
        Ajustar(objeto.GetComponent<RectTransform>(), minimo, maximo);
        objeto.GetComponent<Image>().color = color;
        objeto.GetComponent<Image>().raycastTarget = color.a > 0;
        return objeto;
    }

    private static void Ajustar(RectTransform rect, Vector2 minimo, Vector2 maximo)
    {
        rect.anchorMin = minimo;
        rect.anchorMax = maximo;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static Text Texto(string nombre, string texto, Transform padre, Vector2 minimo, Vector2 maximo, int tamaño, Color color)
    {
        GameObject objeto = new GameObject(nombre, typeof(RectTransform), typeof(Text));
        objeto.transform.SetParent(padre, false);
        Ajustar(objeto.GetComponent<RectTransform>(), minimo, maximo);
        Text label = objeto.GetComponent<Text>();
        label.text = texto;
        label.font = botones;
        label.fontSize = tamaño;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = color;
        label.raycastTarget = false;
        label.horizontalOverflow = HorizontalWrapMode.Wrap;
        label.verticalOverflow = VerticalWrapMode.Truncate;
        label.resizeTextForBestFit = true;
        label.resizeTextMinSize = Mathf.Min(17, tamaño);
        label.resizeTextMaxSize = tamaño;
        return label;
    }

    private static Button Boton(string titulo, Transform padre, Vector2 minimo, Vector2 maximo, UnityEngine.Events.UnityAction accion)
    {
        GameObject objeto = Panel(titulo, padre, minimo, maximo, new Color32(59, 49, 48, 255));
        Vestir(objeto, botonPiel, true);
        Button button = objeto.AddComponent<Button>();
        button.targetGraphic = objeto.GetComponent<UnityEngine.UI.Image>();
        ColorBlock colors = button.colors;
        colors.highlightedColor = new Color32(254, 235, 255, 255);
        colors.pressedColor = new Color32(216, 179, 240, 255);
        colors.selectedColor = new Color32(254, 235, 255, 255);
        colors.disabledColor = new Color32(135, 128, 150, 225);
        colors.fadeDuration = 0.14f;
        button.colors = colors;
        objeto.AddComponent<BotonCartal>();
        UnityEditor.Events.UnityEventTools.AddPersistentListener(button.onClick, accion);
        Texto("Texto", titulo, objeto.transform, new Vector2(0.025f, 0.05f), new Vector2(0.975f, 0.95f), 28, new Color32(236, 218, 185, 255));
        return button;
    }
}
