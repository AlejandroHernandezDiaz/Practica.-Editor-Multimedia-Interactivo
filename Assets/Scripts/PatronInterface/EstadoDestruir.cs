using UnityEngine;
using UnityEngine.EventSystems;

//Estado de la herramienta Destruir
public class EstadoDestruir : IEstadoEditor
{
    private ObjetoEditable objetoSeleccionado;                                             //el edificio que quiero destruir
    private bool esperandoConfirmacion;                                                    //true mientras el popup está abierto

    //Al entrar, no hay nada seleccionado y se pide que se elija un edificio.
    public void Entrar(GameManager editor)
    {
        Reiniciar();
        editor.MostrarMensaje("msg_destroy_select");
    }

    //Busca un edificio al hacer click, salvo que el popup ya esté abierto.
    public void Ejecutar(GameManager editor)
    {
        if (esperandoConfirmacion) return;                                                 //no se puede elegir otro edificio hasta responder al popup de confirmación.

        BuscarObjeto(editor);
    }

    //Al salir elimina el edificio seleccionado y cierra el popup de confirmación.
    public void Salir(GameManager editor)
    {
        Reiniciar();
        editor.MostrarPopupEliminar(false);
    }

    //destruye el edificio seleccionado y cierra la confirmación, junto al respectivo sonido de eliminación.
    public void Confirmar()
    {
        if (objetoSeleccionado != null)
        {
            objetoSeleccionado.Destruir();                                                 //se encoge y se destruye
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

    //espera un click sobre un edificio, abre el popup de confirmación y resalta el objeto que se va a borrar.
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
            editor.CancelarAccion();                                                       //Si clickas en otro sitio que no sea un objeto se cancela la herramienta.
        }
    }

    //Deja la herramienta sin selección, quita el resaltado y marca que no se espera respuesta.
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
