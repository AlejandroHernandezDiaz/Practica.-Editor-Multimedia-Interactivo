using UnityEngine;

public class PopupEliminarUI : MonoBehaviour
{
    private const float AlphaVisible = 1f;
    private const float AlphaOculto = 0f;

    [SerializeField] private GameManager gameManager;
    [SerializeField] private CanvasGroup grupo;
    [SerializeField] private RectTransform caja;
    [SerializeField] private float duracionApertura = 0.25f;
    [SerializeField] private float duracionCierre = 0.15f;
    [SerializeField] private float escalaInicial = 0.7f;

    private void Start()
    {
        grupo.alpha = AlphaOculto;
        grupo.interactable = false;
        grupo.blocksRaycasts = false;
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
        LeanTween.cancel(grupo.gameObject);
        LeanTween.cancel(caja.gameObject);

        grupo.interactable = visible;
        grupo.blocksRaycasts = visible;

        if (visible)
        {
            caja.localScale = Vector3.one * escalaInicial;
            LeanTween.alphaCanvas(grupo, AlphaVisible, duracionApertura);
            LeanTween.scale(caja.gameObject, Vector3.one, duracionApertura).setEaseOutBack();
        }
        else
        {
            LeanTween.alphaCanvas(grupo, AlphaOculto, duracionCierre);
        }
    }
}
