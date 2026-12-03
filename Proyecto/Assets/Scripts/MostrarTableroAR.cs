using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

// Reconoce el nivel y mantiene su tablero sobre la imagen o sobre un anclaje AR.
public class MostrarTableroAR : MonoBehaviour
{
    public ARSession sesion;
    public ARTrackedImageManager imagenes;
    public ARAnchorManager anclas;
    public Camera camara;
    public GameObject tablero;
    public SpriteRenderer paisaje;
    public Sprite[] paisajes;
    public JuegoMemoria juego;
    public Button fijar, reubicar;
    public bool escaneando;
    public bool usarAR;
    public bool EsAR => Application.platform == RuntimePlatform.Android && usarAR;
    private int consulta;
    private bool consultando;
    public bool Consultando => consultando;
    private float inicioConsulta;
    public bool Fijado => ancla != null || fijadoPC;
    public bool buscandoNivel { get; private set; }
    private Transform contenedorOriginal;
    private ARAnchor ancla;
    private bool fijadoPC, creandoAncla, visibleAnterior;
    private int operacion;
    private TrackableId? imagenActual;
    private readonly FiltroReescaneoCartal filtro = new FiltroReescaneoCartal();
    private bool Android => EsAR;

    private void Awake() => contenedorOriginal = tablero.transform.parent;

    private void CamaraAR(bool activa)
    {
        camara.GetComponent<ARCameraManager>().enabled = activa;
        camara.GetComponent<ARCameraBackground>().enabled = activa;
        camara.GetComponent<UnityEngine.SpatialTracking.TrackedPoseDriver>().enabled = activa;
        camara.orthographic = !activa;
    }

    public void ComprobarCompatibilidad() => ComprobarCompatibilidad(false);
    public void ComprobarCompatibilidadCamara() => ComprobarCompatibilidad(true);

    private void ComprobarCompatibilidad(bool camaraFinal)
    {
        if (consultando) return;
        consultando = true;
        inicioConsulta = Time.realtimeSinceStartup;
        juego.estadoAR.text = "COMPROBANDO COMPATIBILIDAD...";
        juego.botonAR.interactable = false;
        juego.entrarCamaraAR.interactable = false;
        StartCoroutine(ConsultarAR(++consulta, camaraFinal));
    }

    private IEnumerator ConsultarAR(int solicitud, bool camaraFinal)
    {
        yield return ARSession.CheckAvailability();
        if (solicitud != consulta) yield break;
        if (ARSession.state == ARSessionState.NeedsInstall)
        {
            juego.estadoAR.text = "INSTALA LOS SERVICIOS DE GOOGLE PLAY PARA RA";
            yield return ARSession.Install();
        }
        if (solicitud != consulta) yield break;
        consultando = false;
        juego.botonAR.interactable = true;
        juego.entrarCamaraAR.interactable = juego.CamaraDisponible;
        if (ARSession.state == ARSessionState.Ready || ARSession.state == ARSessionState.SessionInitializing || ARSession.state == ARSessionState.SessionTracking)
        {
            if (camaraFinal) juego.IniciarCamaraAR();
            else juego.IniciarExploracionAR();
        }
        else juego.estadoAR.text = "AR NO DISPONIBLE / PUEDES JUGAR SIN CAMARA";
    }

    public void BuscarNivel(int anterior = -1)
    {
        if (Android && escaneando)
        {
            Liberar();
            tablero.SetActive(false);
            visibleAnterior = false;
        }
        else Detener();
        filtro.Comenzar(anterior);
        buscandoNivel = true;
        escaneando = true;
        CamaraAR(Android);
        if (Android) { sesion.enabled = true; imagenes.enabled = true; anclas.enabled = true; }
        juego.mensaje.text = filtro.EsperandoSalida ? "ENFOCA OTRA IMAGEN O APARTA LA ANTERIOR" : "ENFOCA UNA DE LAS TRES IMÁGENES";
        juego.reloj.text = "TIEMPO --:--.--";
        juego.recordHud.text = "CRIPTA / BIBLIOTECA / TESORO";
        ActualizarBotones();
    }

    public void Comenzar()
    {
        // Reconocer un marcador no debe reiniciar la sesión que acaba de encontrarlo.
        if (Android && buscandoNivel)
        {
            Liberar();
            buscandoNivel = false;
        }
        else Detener();
        escaneando = true;
        CamaraAR(Android);
        if (Android)
        {
            sesion.enabled = true;
            imagenes.enabled = true;
            anclas.enabled = true;
            juego.mensaje.text = juego.EsCamara ? "ENFOCA CUALQUIERA DE LAS TRES IMÁGENES"
                : "ENFOCA: " + juego.niveles[juego.nivelActual].nombre.ToUpperInvariant();
        }
        else
        {
            camara.orthographic = true;
            camara.transform.localPosition = new Vector3(0, 0, -8);
            camara.transform.localRotation = Quaternion.identity;
            tablero.transform.SetParent(contenedorOriginal, false);
            tablero.transform.localPosition = Vector3.zero;
            tablero.transform.localRotation = Quaternion.identity;
            tablero.transform.localScale = Vector3.one;
            tablero.SetActive(true);
            paisaje.gameObject.SetActive(true);
            paisaje.sprite = paisajes[juego.EsCamara ? 3 : juego.nivelActual];
            EncuadrarVista();
            juego.mensaje.text = "ENCUENTRA LAS PAREJAS";
        }
        ActualizarBotones();
    }

    public void EncuadrarVista()
    {
        if (!camara.orthographic) return;
        camara.orthographicSize = Mathf.Max(4.15f, 2.12f / camara.aspect);
        if (paisaje.sprite == null) return;
        Vector3 medida = paisaje.sprite.bounds.size;
        float alto = 2f * camara.orthographicSize;
        float escala = Mathf.Max(alto / medida.y, alto * camara.aspect / medida.x);
        paisaje.transform.localScale = Vector3.one * escala;
    }

    private void QuitarAncla(ARAnchor valor)
    {
        if (valor == null) return;
        if (anclas != null && anclas.subsystem != null && anclas.subsystem.running && anclas.TryRemoveAnchor(valor)) return;
        Destroy(valor.gameObject);
    }

    private void Liberar()
    {
        operacion++; // Invalida una petición asíncrona que todavía esté pendiente.
        creandoAncla = false;
        tablero.transform.SetParent(contenedorOriginal, true);
        QuitarAncla(ancla);
        ancla = null;
        fijadoPC = false;
        imagenActual = null;
    }

    public void Detener()
    {
        consulta++;
        consultando = false;
        escaneando = false;
        buscandoNivel = false;
        Liberar();
        tablero.SetActive(false);
        paisaje.gameObject.SetActive(false);
        visibleAnterior = false;
        imagenes.enabled = false;
        anclas.enabled = false;
        sesion.enabled = false;
        CamaraAR(false);
        ActualizarBotones();
    }

    public async void FijarTablero()
    {
        if (!escaneando || buscandoNivel || !tablero.activeSelf || Fijado || creandoAncla) return;
        if (!Android)
        {
            fijadoPC = true;
            juego.mensaje.text = "TABLERO FIJO / VISTA PC";
            ActualizarBotones();
            return;
        }
        if (ARSession.state != ARSessionState.SessionTracking) return;
        int solicitud = ++operacion;
        creandoAncla = true;
        ActualizarBotones();
        juego.mensaje.text = "FIJANDO TABLERO...";
        try
        {
            // La pose se captura antes del await, sin depender de que el marcador siga visible.
            Pose pose = new Pose(tablero.transform.position, tablero.transform.rotation);
            Vector3 escala = tablero.transform.lossyScale;
            var resultado = await anclas.TryAddAnchorAsync(pose);
            if (this == null) return;
            if (solicitud != operacion || !escaneando)
            {
                if (resultado.status.IsSuccess()) QuitarAncla(resultado.value);
                return;
            }
            if (resultado.status.IsSuccess() && resultado.value != null)
            {
                ancla = resultado.value;
                tablero.transform.SetParent(ancla.transform, false);
                tablero.transform.localPosition = Vector3.zero;
                tablero.transform.localRotation = Quaternion.identity;
                Vector3 padre = ancla.transform.lossyScale;
                tablero.transform.localScale = new Vector3(escala.x / padre.x, escala.y / padre.y, escala.z / padre.z);
                juego.mensaje.text = "TABLERO FIJO / PUEDES RETIRAR LA IMAGEN";
            }
            else juego.mensaje.text = "NO SE PUDO FIJAR / ENFOCA Y REINTENTA";
        }
        catch (Exception error)
        {
            Debug.LogWarning("No se pudo crear el anclaje: " + error.Message);
            if (this != null && solicitud == operacion && escaneando)
                juego.mensaje.text = "NO SE PUDO FIJAR / REINTENTA";
        }
        finally
        {
            if (this != null && solicitud == operacion) { creandoAncla = false; ActualizarBotones(); }
        }
    }

    public void Reubicar()
    {
        if (!escaneando || buscandoNivel) return;
        Liberar();
        if (Android) tablero.SetActive(false);
        visibleAnterior = false;
        juego.mensaje.text = !Android ? "VISTA PC / TABLERO CENTRADO"
            : juego.EsCamara ? "ENFOCA CUALQUIERA DE LAS TRES IMÁGENES" : "ENFOCA LA MISMA IMAGEN PARA REUBICAR";
        ActualizarBotones();
    }

    private void ActualizarBotones()
    {
        if (fijar != null) fijar.gameObject.SetActive(Android || !Application.isMobilePlatform);
        if (reubicar != null) reubicar.gameObject.SetActive(Android || !Application.isMobilePlatform);
        if (fijar != null) fijar.interactable = escaneando && !buscandoNivel && tablero.activeSelf && !Fijado && !creandoAncla;
        if (reubicar != null) reubicar.interactable = escaneando && !buscandoNivel && !creandoAncla;
    }

    private void Update()
    {
        if (consultando && Time.realtimeSinceStartup - inicioConsulta > 45)
        {
            consulta++;
            consultando = false;
            juego.botonAR.interactable = true;
            juego.entrarCamaraAR.interactable = juego.CamaraDisponible;
            juego.estadoAR.text = "NO SE PUDO ACTIVAR AR / REINTENTA O JUEGA SIN CAMARA";
        }
        if (Input.GetKeyDown(KeyCode.Escape)) juego.AlternarPausa();
        if (!escaneando) return;
        if (Android) ActualizarImagen();
        else EncuadrarVista();
        ActualizarBotones();
        if (!tablero.activeSelf || creandoAncla) return;
        if (Input.touchCount > 0)
        {
            Touch toque = Input.GetTouch(0);
            if (toque.phase == TouchPhase.Began && !EventSystem.current.IsPointerOverGameObject(toque.fingerId)) SeleccionarEn(toque.position);
        }
        else if (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject()) SeleccionarEn(Input.mousePosition);
    }

    private void ActualizarImagen()
    {
        if (buscandoNivel)
        {
            if (juego.PuedeBuscarImagen && BuscarImagenEnVista(out ARTrackedImage nueva, out int nivelNuevo))
            {
                juego.ElegirNivel(nivelNuevo);
                ColocarSobre(nueva);
                tablero.SetActive(true);
                visibleAnterior = true;
                juego.mensaje.text = "ENCUENTRA LAS PAREJAS / PUEDES FIJAR EL TABLERO";
            }
            ActualizarMensajeSesion();
            return;
        }
        bool visible = false;
        if (ancla != null)
            visible = ancla.trackingState == TrackingState.Tracking && ARSession.state == ARSessionState.SessionTracking;
        else if (!creandoAncla)
        {
            foreach (ARTrackedImage imagen in imagenes.trackables)
            {
                if (imagen.trackingState != TrackingState.Tracking) continue;
                int nivel = IndiceMarcador(imagen);
                if (nivel < 0) continue;
                if ((!juego.EsCamara && nivel != juego.nivelActual) || (imagenActual.HasValue && imagenActual.Value != imagen.trackableId)) continue;
                ColocarSobre(imagen);
                visible = true;
                break;
            }
        }
        else visible = tablero.activeSelf;
        tablero.SetActive(visible);
        if (!visible && ancla == null && !creandoAncla) imagenActual = null;
        if (visible != visibleAnterior)
        {
            visibleAnterior = visible;
            juego.mensaje.text = visible ? (Fijado ? "TABLERO FIJO / CONTINUA" : "ENCUENTRA LAS PAREJAS / PUEDES FIJAR EL TABLERO")
                : (Fijado ? "MUEVE DESPACIO EL CELULAR PARA RECUPERAR EL ENTORNO" : "VUELVE A ENFOCAR LA IMAGEN");
        }
        ActualizarMensajeSesion();
    }

    private bool BuscarImagenEnVista(out ARTrackedImage candidata, out int nivelCandidato)
    {
        candidata = null;
        nivelCandidato = -1;
        bool anteriorVisible = false;
        float mejorDistancia = float.PositiveInfinity;
        foreach (ARTrackedImage imagen in imagenes.trackables)
        {
            if (imagen.trackingState != TrackingState.Tracking) continue;
            int nivel = IndiceMarcador(imagen);
            if (nivel < 0) continue;
            Vector3 punto = camara.WorldToViewportPoint(imagen.transform.position);
            if (punto.z <= 0 || punto.x < 0.05f || punto.x > 0.95f || punto.y < 0.05f || punto.y > 0.95f) continue;
            if (filtro.Bloquea(nivel))
            {
                anteriorVisible = true;
                continue;
            }
            float distancia = ((Vector2)punto - Vector2.one * 0.5f).sqrMagnitude;
            if (distancia >= mejorDistancia) continue;
            candidata = imagen;
            nivelCandidato = nivel;
            mejorDistancia = distancia;
        }
        filtro.ActualizarPresencia(anteriorVisible, Time.unscaledDeltaTime);
        if (candidata == null)
            juego.mensaje.text = filtro.EsperandoSalida ? "ENFOCA OTRA IMAGEN O APARTA LA ANTERIOR" : "ENFOCA UNA DE LAS TRES IMÁGENES";
        return candidata != null;
    }

    private int IndiceMarcador(ARTrackedImage imagen)
    {
        for (int i = 0; i < juego.niveles.Length; i++)
            if (juego.niveles[i].marcador == imagen.referenceImage.name) return i;
        return -1;
    }

    private void ColocarSobre(ARTrackedImage imagen)
    {
        imagenActual = imagen.trackableId;
        tablero.transform.SetParent(contenedorOriginal, false);
        tablero.transform.SetPositionAndRotation(imagen.transform.TransformPoint(new Vector3(0, 0.005f, 0)),
            imagen.transform.rotation * Quaternion.Euler(90, 0, 0));
        tablero.transform.localScale = Vector3.one * (imagen.size.x / 3.84f);
    }

    private void ActualizarMensajeSesion()
    {
        if (ARSession.state == ARSessionState.Unsupported) juego.mensaje.text = "ESTE DISPOSITIVO NO ADMITE AR";
#if UNITY_ANDROID
        else if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Camera))
            juego.mensaje.text = "PERMITE LA CAMARA PARA ESCANEAR";
#endif
    }

    public void SeleccionarEn(Vector2 posicion)
    {
        if (!escaneando || !tablero.activeSelf || creandoAncla) return;
        if (Physics.Raycast(camara.ScreenPointToRay(posicion), out RaycastHit impacto, 20))
            juego.Seleccionar(impacto.collider.GetComponent<Carta>());
    }
}
