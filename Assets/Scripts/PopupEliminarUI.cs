using UnityEngine;

//Controla el popup de confirmación de destruir objeto.
public class PopupEliminarUI : MonoBehaviour
{
    //valor 1 totalmente opaco, 0 transparente.
    private const float AlphaVisible = 1f;                                            
    private const float AlphaOculto = 0f;

    [SerializeField] private GameManager gameManager;
    [SerializeField] private CanvasGroup grupo;                                            //controla la transparencia y clicks de todo el popup.
    [SerializeField] private RectTransform caja;                                           //la caja del popup.
    
    //animaciones de aparición y desaparición del popup, junto al tamaño desde el que empieza a crecer.
    [SerializeField] private float duracionApertura = 0.25f;
    [SerializeField] private float duracionCierre = 0.15f;
    [SerializeField] private float escalaInicial = 0.7f;

    //Deja el popup oculto y sin bloquear clicks al empezar la escena.
    private void Start()
    {
        grupo.alpha = AlphaOculto;
        grupo.interactable = false;                                                        //no se puede interactuar con sus botones.
        grupo.blocksRaycasts = false;                                                      //no bloquea los clicks hacia lo que hay detrás.
    }

    private void OnEnable()
    {
        //GameManager le avisa cuando mostrar u ocultar el popup.
        gameManager.PopupEliminarCambiado += CambiarVisibilidad;
    }

    private void OnDisable()
    {
        //GameManager deja de avisarle (objeto desactivado).
        gameManager.PopupEliminarCambiado -= CambiarVisibilidad;
    }

    //Muestra en pantalla el popup a través de una animación o se oculta con un fundido.
    //"visible" es true para mostrar el popup, false para ocultarlo.
    private void CambiarVisibilidad(bool visible)
    {
        //Cancela animaciones anteriores para que no se solapen.
        LeanTween.cancel(grupo.gameObject);
        LeanTween.cancel(caja.gameObject);

        //el popup pasa a ser visible por lo que debe ser interactuable y bloquear los clicks que vayan a objetos de detrás.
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
