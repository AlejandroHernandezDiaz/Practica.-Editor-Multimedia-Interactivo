using UnityEngine;
using UnityEngine.Localization.Components;

public class PanelMensajesUI : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private LocalizeStringEvent textoMensaje;
    [SerializeField] private string nombreTabla;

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
        textoMensaje.SetTable(nombreTabla);
        textoMensaje.SetEntry(clave);
    }
}
