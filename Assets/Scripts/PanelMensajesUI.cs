using UnityEngine;
using UnityEngine.Localization.Components;

public class PanelMensajesUI : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private LocalizeStringEvent textoMensaje;
    [SerializeField] private string nombreTabla;
    [SerializeField] private CanvasGroup grupo;
    private const float AlphaVisible = 1f; //const es variable cuyo valor no cambia nunca (constante).
    private const float AlphaOculto = 0f; //alpha es la transparencia. 1 se ve, 0 es invisible.


    private void OnEnable()
    {
        gameManager.MensajeCambiado += MostrarMensaje;
    }

    private void OnDisable()
    {
        gameManager.MensajeCambiado -= MostrarMensaje;
    }

    //Muestra en el panel el texto que corresponde a cada estado.
    //"clave" es la clave del texto en la tabla, ej _msg_move_select.
    public void MostrarMensaje(string clave)
    {
        bool hayMensaje = !string.IsNullOrEmpty(clave);

        grupo.alpha = hayMensaje ? AlphaVisible : AlphaOculto;
        grupo.interactable = hayMensaje;
        grupo.blocksRaycasts = hayMensaje;

        if (hayMensaje)
        {
            textoMensaje.SetTable(nombreTabla);
            textoMensaje.SetEntry(clave);
        }
        
    }
}
