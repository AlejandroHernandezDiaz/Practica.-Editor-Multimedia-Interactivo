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
        if (esperandoConfirmacion) return;

        BuscarObjeto(editor);
    }

    public void Salir(GameManager editor)
    {
        Reiniciar();
        editor.MostrarPopupEliminar(false);
    }

    //destruye el edificio seleccionado y cierra la confirmación.
    public void Confirmar()
    {
        if (objetoSeleccionado != null)
        {
            objetoSeleccionado.Destruir(); //se encoge y se destruye
            AudioEffects.Instance.PlaySound(IdSonido.Eliminar);
        }

        objetoSeleccionado = null;
        esperandoConfirmacion = false;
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
            objetoSeleccionado.SetResaltado(true);
            esperandoConfirmacion = true;
            editor.MostrarPopupEliminar(true);
        }
        else
        {
            editor.CancelarAccion();
        }
    }

    private void Reiniciar()
    {
        if (objetoSeleccionado != null)
        {
            objetoSeleccionado.SetResaltado(false);
        }
        objetoSeleccionado = null;
        esperandoConfirmacion = false;
    }
}
