using UnityEngine;
using UnityEngine.EventSystems;

public class EstadoRotar : IEstadoEditor
{
    private ObjetoEditable objetoSeleccionado; //el edificio que estoy rotando
    private float ultimaPosicionX; //dónde estaba el ratón en el fotograma anterior
    public void Entrar(GameManager editor)
    {
        objetoSeleccionado = null;
        editor.MostrarMensaje("msg_rotate_select");
    }

    public void Ejecutar(GameManager editor)
    {
        if (objetoSeleccionado == null)
        {
            BuscarObjeto(editor);
        }
        else
        {
            Rotar(editor);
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
            ultimaPosicionX = Input.mousePosition.x;
            editor.MostrarMensaje("msg_rotate_active");
        }
        else
        {
            editor.VolverANeutral();
        }
    }

    private void Rotar(GameManager editor)
    {
        float posicionX = Input.mousePosition.x;
        float desplazamiento = posicionX - ultimaPosicionX;
        ultimaPosicionX = posicionX;

        objetoSeleccionado.transform.Rotate(0f, desplazamiento * editor.VelocidadRotacion, 0f, Space.World);

        if (Input.GetMouseButtonDown(0))
        {
            objetoSeleccionado = null; //al soltar el click, se desselecciona y deja de rotar.
            editor.MostrarMensaje("msg_rotate_select");
        }
    }
}
