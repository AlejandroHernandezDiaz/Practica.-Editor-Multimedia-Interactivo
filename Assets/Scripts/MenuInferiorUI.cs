using UnityEngine;
using UnityEngine.EventSystems;

//controla el menú inferior, asoma una pestaña, se despliega al pasar el cursor del ratón y se oculta del todo al entrar en modo construir.
public class MenuInferiorUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private RectTransform panel;
    [SerializeField] private float alturaTab = 24f;                                        //altura de la pestaña cuando el panel está recogido.
    [SerializeField] private float margenOculto = 20f;                                     //margen para que el menú salga entero de la pantalla en modo construir.
    [SerializeField] private float duracion = 0.3f;                                        //duracion de la animacion de desplegarse y ocultarse.

    //posiciones posibles del menú inferior.
    private Vector2 posicionDesplegada;
    private Vector3 posicionTab;
    private Vector2 posicionOculta;
    private bool oculto;

    //comienza el juego con el menú en modo pestaña.
    private void Start()
    {
        posicionDesplegada = panel.anchoredPosition;
        posicionTab = posicionDesplegada - new Vector2(0f, panel.rect.height - alturaTab);
        posicionOculta = posicionDesplegada - new Vector2(0f, panel.rect.height + margenOculto);
        panel.anchoredPosition = posicionTab;
    }

    //Avisa cuando el script GameManager comienza el evento "menuInferiorcambiado", y cuando recibe el aviso activa su método "Cambiar Visibilidad".
    private void OnEnable()
    {
        gameManager.MenuInferiorCambiado += CambiarVisibilidad;
    }

    //lo desactiva, hace que ya no le avise.
    private void OnDisable()
    {
        gameManager.MenuInferiorCambiado -= CambiarVisibilidad;
    }

    //Despliega el panel completo cuando el cursor pasa sobre él. 
    //"eventdata" son los datos del evento del cursor. 
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (oculto) return;
        MoverA(posicionDesplegada);
    }

    //Recoge el panel a modo pestaña cuando el cursor sale de él.
    public void OnPointerExit(PointerEventData eventData)
    {
        if (oculto) return;
        MoverA(posicionTab);
    }

    //Esconde el menú del todo o lo devuelve a su modo pestaña, según lo que indique GameManager. Mientras está completamente oculto (modo construir) el cursor no lo despliega. 
    //"visible" true para mostrar la pestaña, false para ocultar el menú.
    private void CambiarVisibilidad(bool visible)
    {
        oculto = !visible;
        if (visible)
        {
            MoverA(posicionTab);
        }
        else
        {
            MoverA(posicionOculta);
        }
    }

    //Desliza el panel con una animación, cancelando cualquier animación anterior. 
    //"destino" es la posición (anchoredPosition) a la que debe llegar el panel.
    private void MoverA(Vector2 destino)
    {
        LeanTween.cancel(panel.gameObject);
        LeanTween.value(panel.gameObject, (Vector2 v) => panel.anchoredPosition = v, panel.anchoredPosition, destino, duracion).setEaseOutCubic();
    }
}
