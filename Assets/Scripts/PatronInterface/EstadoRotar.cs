using UnityEngine;
using UnityEngine.EventSystems;

//Estado de la herramienta Rotar.
public class EstadoRotar : IEstadoEditor
{
    private ObjetoEditable objetoSeleccionado; //el edificio que estoy rotando
    private float ultimaPosicionX; //dónde estaba el ratón en el fotograma anterior
    private float anguloAcumulado; //grados girados desde el último tick

    //Al entrar no hay ningún edificio elegido.
    public void Entrar(GameManager editor)
    {
        objetoSeleccionado = null;
        editor.MostrarMensaje("msg_rotate_select");
    }

    //si no hay edificio elegido, espera a que se elija uno; si lo hay, lo rota.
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

    //Al salir de la herramienta, suelta el edificio elegido.
    public void Salir(GameManager editor)
    {
        Deseleccionar();
    }

    //Espera un click sobre un edificio y lo selecciona, si se hace click en otro sitio, lo cancela.
    private void BuscarObjeto(GameManager editor)
    {
        if (!Input.GetMouseButtonDown(0)) return;
        if (EventSystem.current.IsPointerOverGameObject()) return;

        if (editor.TryGetObjetoEditable(out ObjetoEditable objeto))
        {
            objetoSeleccionado = objeto;
            objetoSeleccionado.SetResaltado(true);                                         //resalta el objeto seleccionado.
            objetoSeleccionado.Levantar();                                                 //Eleva el objeto.
            ultimaPosicionX = Input.mousePosition.x;                                       //punto de partida del giro.
            anguloAcumulado = 0f;                                                          //el contador de ticks, que empieza en cero.
            editor.MostrarMensaje("msg_rotate_active");
        }
        else
        {
            editor.CancelarAccion();
        }
    }

    //Rota el edificio según lo que se ha movido el ratón en horizontal.
    private void Rotar(GameManager editor)
    {
        float posicionX = Input.mousePosition.x;                                           //Cuánto se ha movido el ratón desde el frame anterior.
        float desplazamiento = posicionX - ultimaPosicionX;
        ultimaPosicionX = posicionX;

        //Ese movimiento se convierte en grados y gira el edificio sobre el eje vertical.
        float grados = desplazamiento * editor.VelocidadRotacion;
        objetoSeleccionado.transform.Rotate(0f, desplazamiento * editor.VelocidadRotacion, 0f, Space.World);
        ReproducirTicks(grados, editor);

        //Un segundo click termina el giro.
        if (Input.GetMouseButtonDown(0))
        {
            AudioEffects.Instance.PlaySound(IdSonido.Soltar);
            Deseleccionar();                                                               //El objeto se deselecciona y cae.
            editor.MostrarMensaje("msg_rotate_select");
        }
    }

    //Suena un tick cada vez que se acumulan los grados indicados en el GameManager.
    private void ReproducirTicks(float grados, GameManager editor)
    {
        anguloAcumulado += Mathf.Abs(grados);                                              //"abs" porque girar a izquierda o derecha cuenta igual.
        if (anguloAcumulado >= editor.GradosPorTick)
        {
            anguloAcumulado %= editor.GradosPorTick;                                       //% deja solo el sobrante, para que no se pierda lo que se pasó del límite. 
            AudioEffects.Instance.PlaySound(IdSonido.Rotar);
        }
    }

    //Quita el resaltado, suelta el objeto, y se queda en el modo rotar.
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
