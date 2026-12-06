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
        objetoSeleccionado = null;
    }

    private void BuscarObjeto(GameManager editor)
    {
        if (!Input.GetMouseButtonDown(0)) return;
        if (EventSystem.current.IsPointerOverGameObject()) return;

        if (editor.TryGetObjetoEditable(out ObjetoEditable objeto))
        {
            objetoSeleccionado = objeto;
            editor.MostrarMensaje("msg_move_drag");
        }
        else
        {
            editor.VolverANeutral(); //al clickar cualquier cosa que no sea uno de los objetos editables salimos a modo neutral
        }
    }

    private void Arrastrar(GameManager editor)
    {
        if (Input.GetMouseButton(0))
        {
            if (editor.TryGetPointGround(out Vector3 point))
            {
                objetoSeleccionado.transform.position = point;
            }
        }
        else
        {
            objetoSeleccionado = null; //sueltas el click y el edificio se queda donde lo has dejado
            editor.MostrarMensaje("msg_move_select");
        }
    }
}
