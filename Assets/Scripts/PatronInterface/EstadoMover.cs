using UnityEngine;
using UnityEngine.EventSystems;

public class EstadoMover : IEstadoEditor
{
    private ObjetoEditable objetoSeleccionado; //el edificio que estoy moviendo
    public void Entrar(GameManager editor)
    {
        objetoSeleccionado = null;
        editor.MostrarMensaje("msg_move_select");
    }
    public void Ejecutar(GameManager editor)
    {
        if (objetoSeleccionado == null)
        {
            BuscarObjeto(editor);
        }
        else
        {
            Arrastrar(editor);
        }
    }

    public void Salir(GameManager editor)
    {
        Deseleccionar();
    }

    private void BuscarObjeto(GameManager editor)
    {
        if (!Input.GetMouseButtonDown(0)) return;
        if (EventSystem.current.IsPointerOverGameObject()) return;

        if (editor.TryGetObjetoEditable(out ObjetoEditable objeto))
        {
            objetoSeleccionado = objeto;
            objetoSeleccionado.SetResaltado(true);
            objetoSeleccionado.Levantar();
            editor.MostrarMensaje("msg_move_drag");
        }
        else
        {
            editor.CancelarAccion(); //al clickar cualquier cosa que no sea uno de los objetos editables salimos a modo neutral
        }
    }

    private void Arrastrar(GameManager editor)
    {
        if (Input.GetMouseButton(0))
        {
            if (editor.TryGetPointGround(out Vector3 point))
            {
                objetoSeleccionado.MoverASuelo(point);
            }
        }
        else
        {
            AudioEffects.Instance.PlaySound(IdSonido.Soltar);
            Deseleccionar();
            editor.MostrarMensaje("msg_move_select");
        }
    }

    private void Deseleccionar()
    {
        if (objetoSeleccionado != null)
        {
            objetoSeleccionado.SetResaltado(false);
            objetoSeleccionado.Soltar();
        }
        objetoSeleccionado = null;
    }
}
