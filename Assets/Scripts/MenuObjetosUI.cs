using UnityEngine;

//Controla el menú lateral de edificios construibles
public class MenuObjetosUI : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private RectTransform panel;                                          //El panel lateral que se desliza.
    [SerializeField] private float margenOculto = 20f;                                     //margen en modo oculto.
    [SerializeField] private float duracion = 0.35f;                                       //Lo que dura el deslizamiento.

    private Vector2 posicionVisible;                                                       //posición del panel en modo visible
    private Vector2 posicionOculta;                                                        //posición del panel en modo oculto.

    //Calcula las dos posiciones del panel y lo deja en modo oculto al empezar.
    private void Start()
    {
        posicionVisible = panel.anchoredPosition;                                          //posición original configurada en el editor.
        posicionOculta = posicionVisible + new Vector2(panel.rect.width + margenOculto, 0f);    //posición desplazada a la derecha para ocultarse.
        panel.anchoredPosition = posicionOculta;
    }

    private void OnEnable()
    {
        //se suscribe a GameManager, que le manda un aviso de mostrar u ocultar el menú.
        gameManager.MenuObjetosCambiado += CambiarVisibilidad;
    }

    private void OnDisable()
    {
        //se desuscribe de GameManager para que no avise a un objeto desactivado.
        gameManager.MenuObjetosCambiado -= CambiarVisibilidad;
    }

    //Desliza el panel a su posición visible u oculta, según lo que indique GameManager.
    //"visible" es true para mostrar el menú, false lo oculta.
    private void CambiarVisibilidad(bool visible)
    {
        if (visible)
        {
            MoverA(posicionVisible);
        }
        else
        {
            MoverA(posicionOculta);
        }
    }

    //Desliza el panel con una animación. "LeanTween.cancel" cancela cualquier otra animación.
    //"destino" es la posición (anchoredPosition) a la que debe llegar el panel.
    private void MoverA(Vector2 destino)
    {
        LeanTween.cancel(panel.gameObject);
        LeanTween.value(panel.gameObject, (Vector2 v) => panel.anchoredPosition = v, panel.anchoredPosition, destino, duracion).setEaseOutCubic();
    }
}
