using UnityEngine;
using UnityEngine.Localization.Components;

//controla el panel de mensajes superior.
public class PanelMensajesUI : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private RectTransform panel;                                          //el panel superior 
    [SerializeField] private LocalizeStringEvent textoMensaje;                             //el texto que se muestra, traducido según el idioma
    [SerializeField] private string nombreTabla;                                           //nombre de la tabla de textos de localization (UI_texts)
    [SerializeField] private float margenOculto = 20f;                                     //margen en modo oculto
    [SerializeField] private float duracion = 0.3f;                                        //duración de la animación de deslizamiento

    private Vector2 posicionVisible;                                                       //Posición del panel en modo visible.
    private Vector2 posicionOculta;                                                        //Posición del panel en modo oculto.
    private bool visible;                                                                  //Indica si el panel se está mostrando ahora mismo.

    //Calcula las dos posiciones del panel y lo deja en modo oculto al empezar.
    private void Start()
    {
        posicionVisible = panel.anchoredPosition;
        posicionOculta = new Vector2(posicionVisible.x, panel.rect.height + margenOculto);
        panel.anchoredPosition = posicionOculta;
    }
    private void OnEnable()
    {
        //GameManager le indica cuando hay un mensaje nuevo.
        gameManager.MensajeCambiado += MostrarMensaje;
    }

    private void OnDisable()
    {
        //Se desactiva y ya no recibe avisos de GameManager.
        gameManager.MensajeCambiado -= MostrarMensaje;
    }

    //Muestra el texto de una clave. Con una clave vacía, oculta el panel.
    //"clave" es la clave del texto en la tabla, ej _msg_move_select.
    public void MostrarMensaje(string clave)
    {
        if (string.IsNullOrEmpty(clave))                                                   
        {
            if (visible)                                                                   //si está visible, sale la animación de deslizamiento a oculto.
            {
                visible = false;
                MoverA(posicionOculta);
            }
            return;
        }

        //Cambiamos el texto, indicamos la tabla y la clave de Localization.
        //Pone el texto del idioma activo.
        textoMensaje.SetTable(nombreTabla);    
        textoMensaje.SetEntry(clave);

        if (!visible)                                                                      //si estaba oculto, se hace visible. Si ya estaba visible solo cambia el texto sin repetir animación.
        {
            visible = true;
            MoverA(posicionVisible);
        }
    }

    //Desliza el panel con una animación hasta la posición indicada, cancelando cualquier animación anterior.
    private void MoverA(Vector2 destino)
    {
        LeanTween.cancel(panel.gameObject);
        LeanTween.value(panel.gameObject, (Vector2 v) => panel.anchoredPosition = v, panel.anchoredPosition, destino, duracion).setEaseOutCubic();
    }
}
