using UnityEngine;

public class PopupEliminarUI : MonoBehaviour
{
    private const float AlphaVisible = 1f;
    private const float AlphaOculto = 0f;

    [SerializeField] private GameManager gameManager;
    [SerializeField] private CanvasGroup grupo;

    private void Start()
    {
        CambiarVisibilidad(false);
    }

    private void OnEnable()
    {
        gameManager.PopupEliminarCambiado += CambiarVisibilidad;
    }

    private void OnDisable()
    {
        gameManager.PopupEliminarCambiado -= CambiarVisibilidad;
    }

    private void CambiarVisibilidad(bool visible)
    {
        grupo.alpha = visible ? AlphaVisible : AlphaOculto;
        grupo.interactable = visible;
        grupo.blocksRaycasts = visible;
    }
}
