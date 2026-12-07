using UnityEngine;
using UnityEngine.EventSystems;

public class MenuInferiorUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private RectTransform panel;
    [SerializeField] private float alturaTab = 24f; //altura de la pestaña.
    [SerializeField] private float margenOculto = 20f;
    [SerializeField] private float duracion = 0.3f;

    private Vector2 posicionDesplegada;
    private Vector3 posicionTab;
    private Vector2 posicionOculta;
    private bool oculto;

    private void Start()
    {
        posicionDesplegada = panel.anchoredPosition;
        posicionTab = posicionDesplegada - new Vector2(0f, panel.rect.height - alturaTab);
        posicionOculta = posicionDesplegada - new Vector2(0f, panel.rect.height + margenOculto);
        panel.anchoredPosition = posicionTab;
    }

    private void OnEnable()
    {
        gameManager.MenuInferiorCambiado += CambiarVisibilidad;
    }

    private void OnDisable()
    {
        gameManager.MenuInferiorCambiado -= CambiarVisibilidad;
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (oculto) return;
        MoverA(posicionDesplegada);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (oculto) return;
        MoverA(posicionTab);
    }

    private void CambiarVisibilidad(bool visible)
    {
        oculto = !visible;
        MoverA(visible ? posicionTab : posicionOculta);
    }

    private void MoverA(Vector2 destino)
    {
        LeanTween.cancel(panel.gameObject);
        LeanTween.value(panel.gameObject, (Vector2 v) => panel.anchoredPosition = v, panel.anchoredPosition, destino, duracion).setEaseOutCubic();
    }
}
