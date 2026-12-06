using UnityEngine;
using UnityEngine.EventSystems;

public class EstadoDestruir : IEstadoEditor
{
    private ObjetoEditable objetoSeleccionado; //el edificio que quiero destruir
    private bool esperandoConfirmacion; //true mientras el popup está abierto

    public void Entrar(GameManager editor)
    {
        Reiniciar();
        editor.MostrarMensaje("msg_destroy_select");
    }

    public void Ejecutar(GameManager editor)
    {
        if (esperandoConfirmacion)
        {
            //TEMPORAL: SUSTITUIR POR LOS BOTONES DEL POPUP
            if (Input.GetKeyDown(KeyCode.Y)) Confirmar();
            if (Input.GetKeyDown(KeyCode.N)) Cancelar();
            return;
        }

        BuscarObjeto(editor);
    }

    public void Salir(GameManager editor)
    {
        Reiniciar();
    }

    //destruye el edificio seleccionado y cierra la confirmación.
    public void Confirmar()
    {
        if (objetoSeleccionado != null)
        {
            objetoSeleccionado.Destruir();
        }

        Reiniciar();
    }

    //Cierra la confirmación sin borrar y vuelves a elegir un edificio.
    public void Cancelar()
    {
        Reiniciar();
    }

    private void BuscarObjeto(GameManager editor)
    {
        if (!Input.GetMouseButtonDown(0)) return;
        if (EventSystem.current.IsPointerOverGameObject()) return;

        if (editor.TryGetObjetoEditable(out ObjetoEditable objeto))
        {
            objetoSeleccionado = objeto;
            esperandoConfirmacion = true;
            Debug.Log("¿Quieres Destruir" + objeto.name + "? (Y = sí, N = no");
        }
        else
        {
            editor.VolverANeutral();
        }
    }

    private void Reiniciar()
    {
        objetoSeleccionado = null;
        esperandoConfirmacion = false;
    }
}
