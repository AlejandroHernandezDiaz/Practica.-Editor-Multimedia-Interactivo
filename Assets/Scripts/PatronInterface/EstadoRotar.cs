using UnityEngine;
using UnityEngine.EventSystems;

public class EstadoRotar : IEstadoEditor
{
    private ObjetoEditable objetoSeleccionado; //el edificio que estoy rotando
    private float ultimaPosicionX; //dónde estaba el ratón en el fotograma anterior
    private float anguloAcumulado; //grados girados desde el último tick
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
            ultimaPosicionX = Input.mousePosition.x;
            anguloAcumulado = 0f;
            editor.MostrarMensaje("msg_rotate_active");
        }
        else
        {
            editor.CancelarAccion();
        }
    }

    private void Rotar(GameManager editor)
    {
        float posicionX = Input.mousePosition.x;
        float desplazamiento = posicionX - ultimaPosicionX;
        ultimaPosicionX = posicionX;

        float grados = desplazamiento * editor.VelocidadRotacion;
        objetoSeleccionado.transform.Rotate(0f, desplazamiento * editor.VelocidadRotacion, 0f, Space.World);
        ReproducirTicks(grados, editor);

        if (Input.GetMouseButtonDown(0))
        {
            AudioEffects.Instance.PlaySound(IdSonido.Soltar);
            Deseleccionar();
            editor.MostrarMensaje("msg_rotate_select");
        }
    }

    private void ReproducirTicks(float grados, GameManager editor)
    {
        anguloAcumulado += Mathf.Abs(grados);
        if (anguloAcumulado >= editor.GradosPorTick)
        {
            anguloAcumulado %= editor.GradosPorTick;
            AudioEffects.Instance.PlaySound(IdSonido.Rotar);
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
