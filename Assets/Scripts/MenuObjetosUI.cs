using UnityEngine;

public class MenuObjetosUI : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private RectTransform panel;
    [SerializeField] private float margenOculto = 20f;
    [SerializeField] private float duracion = 0.35f;

    private Vector2 posicionVisible;
    private Vector2 posicionOculta;

    private void Start()
    {
        posicionVisible = panel.anchoredPosition;
        posicionOculta = posicionVisible + new Vector2(panel.rect.width + margenOculto, 0f);
        panel.anchoredPosition = posicionOculta;
    }

    private void OnEnable()
    {
        gameManager.MenuObjetosCambiado += CambiarVisibilidad;
    }

    private void OnDisable()
    {
        gameManager.MenuObjetosCambiado -= CambiarVisibilidad;
    }

    private void CambiarVisibilidad(bool visible)
    {
        MoverA(visible ? posicionVisible : posicionOculta);
    }

    private void MoverA(Vector2 destino)
    {
        LeanTween.cancel(panel.gameObject);
        LeanTween.value(panel.gameObject, (Vector2 v) => panel.anchoredPosition = v, panel.anchoredPosition, destino, duracion).setEaseOutCubic();
    }
}
