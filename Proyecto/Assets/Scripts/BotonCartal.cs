using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class BotonCartal : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
    IPointerDownHandler, IPointerUpHandler, ISelectHandler, IDeselectHandler
{
    private UnityEngine.UI.Button boton;
    private bool encima, presionado, enfocado;

    private void Awake() => boton = GetComponent<UnityEngine.UI.Button>();

    private void OnDisable()
    {
        encima = presionado = enfocado = false;
        transform.localScale = Vector3.one;
    }

    private void Update()
    {
        float escala = 1;
        if (!PreferenciasCartal.MovimientoReducido && boton.interactable)
            escala = presionado ? 0.96f : encima || enfocado ? 1.024f : 1;
        transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one * escala,
            1 - Mathf.Exp(-Time.unscaledDeltaTime * 22));
    }

    public void OnPointerEnter(PointerEventData evento) => encima = true;
    public void OnPointerExit(PointerEventData evento) { encima = false; presionado = false; }
    public void OnPointerDown(PointerEventData evento) => presionado = evento.button == PointerEventData.InputButton.Left;
    public void OnPointerUp(PointerEventData evento) => presionado = false;
    public void OnSelect(BaseEventData evento) => enfocado = true;
    public void OnDeselect(BaseEventData evento) => enfocado = false;
}
