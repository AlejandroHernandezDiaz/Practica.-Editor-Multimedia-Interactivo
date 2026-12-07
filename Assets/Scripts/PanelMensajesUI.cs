using UnityEngine;
using UnityEngine.Localization.Components;

public class PanelMensajesUI : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private RectTransform panel;
    [SerializeField] private LocalizeStringEvent textoMensaje;
    [SerializeField] private string nombreTabla;
    [SerializeField] private float margenOculto = 20f;
    [SerializeField] private float duracion = 0.3f;

    private Vector2 posicionVisible;
    private Vector2 posicionOculta;
    private bool visible;

    private void Start()
    {
        posicionVisible = panel.anchoredPosition;
        posicionOculta = new Vector2(posicionVisible.x, panel.rect.height + margenOculto);
        panel.anchoredPosition = posicionOculta;
    }
    private void OnEnable()
    {
        gameManager.MensajeCambiado += MostrarMensaje;
    }

    private void OnDisable()
    {
        gameManager.MensajeCambiado -= MostrarMensaje;
    }

    //Muestra el texto de una clave. Con una clave vacía, oculta el panel.
    //"clave" es la clave del texto en la tabla, ej _msg_move_select.
    public void MostrarMensaje(string clave)
    {
        if (string.IsNullOrEmpty(clave))
        {
            if (visible)
            {
                visible = false;
                MoverA(posicionOculta);
            }
            return;
        }

        textoMensaje.SetTable(nombreTabla);
        textoMensaje.SetEntry(clave);

        if (!visible)
        {
            visible = true;
            MoverA(posicionVisible);
        }
    }

    private void MoverA(Vector2 destino)
    {
        LeanTween.cancel(panel.gameObject);
        LeanTween.value(panel.gameObject, (Vector2 v) => panel.anchoredPosition = v, panel.anchoredPosition, destino, duracion).setEaseOutCubic();
    }
}
