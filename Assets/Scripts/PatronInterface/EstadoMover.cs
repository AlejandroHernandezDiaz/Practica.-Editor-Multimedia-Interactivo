using UnityEngine;
using UnityEngine.EventSystems;

//Estado de la herramienta Mover
public class EstadoMover : IEstadoEditor
{
    private ObjetoEditable objetoSeleccionado;                                             //el edificio que estoy moviendo
    private Hexagono hexagonoOrigen;                                                       //de dónde lo hemos cogido.
    private Hexagono hexagonoDestino;                                                      //el hexágono que hay bajo el ratón.
    private bool destinoValido;                                                            //si se puede construir en el hexágono de destino.

    //Al entrar, se pide que se seleccione un edificio.
    public void Entrar(GameManager editor)
    {
        objetoSeleccionado = null;
        editor.MostrarMensaje("msg_move_select");
    }

    //Si no hay edificio elegido, espera a que se elija uno; si lo hay, lo arrastra.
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

    //Al salir de la herramienta, suelta el edificio que estuviera elegido.
    public void Salir(GameManager editor)
    {
        Deseleccionar();
    }

    //Espera un click sobre un edificio y lo coge. Si hace click en otro sitio, se cancela.
    private void BuscarObjeto(GameManager editor)
    {
        if (!Input.GetMouseButtonDown(0)) return;
        if (EventSystem.current.IsPointerOverGameObject()) return;

        if (editor.TryGetObjetoEditable(out ObjetoEditable objeto))
        {
            objetoSeleccionado = objeto;
            hexagonoOrigen = objeto.HexagonoActual;                                        //recuerda de dónde viene.
            hexagonoDestino = hexagonoOrigen;
            destinoValido = true;
            objetoSeleccionado.SetResaltado(true);
            objetoSeleccionado.Levantar();
            editor.MostrarIndicador(hexagonoOrigen, true);                                 //ilumina la casilla de origen.
            editor.MostrarMensaje("msg_move_drag");
        }
        else
        {
            editor.CancelarAccion();                                                       //al clickar cualquier cosa que no sea uno de los objetos editables salimos a modo neutral
        }
    }

    //Mientras el botón del ratón esté pulsado, el edificio sigue al ratón de casilla en casilla.
    private void Arrastrar(GameManager editor)
    {
        if (Input.GetMouseButton(0))
        {
            if (editor.TryGetHexagono(out Hexagono hexagono))
            {
                objetoSeleccionado.MoverASuelo(hexagono.PuntoColocacion);
                hexagonoDestino = hexagono;

                //vale si es explanada y está libre, o es el hexágono de origen.
                bool valido = hexagono.EsConstruible && (!hexagono.EstaOcupado || hexagono == hexagonoOrigen);
                editor.MostrarIndicador(hexagono, valido);                                 //Ilumina la casilla, verde o roja. 
                ActualizarValidez(editor, valido);
            }
        }
        else
        {
            Soltar(editor);
        }
    }

    //Cambia el color rojo y el mensaje sólo cuando la validez cambia.
    private void ActualizarValidez(GameManager editor, bool valido)
    {
        if (valido == destinoValido) return;

        destinoValido = valido;
        objetoSeleccionado.SetInvalido(!valido);
        if (valido)
        {
            editor.MostrarMensaje("msg_move_drag");
        }
        else
        {
            editor.MostrarMensaje("msg_no_build");
        }
    }

    //Termina el arrastre, lo deja en el hexágono nuevo si es válido, si no, lo devuelve al de origen.
    private void Soltar(GameManager editor)
    {
        if (destinoValido && hexagonoDestino != null)
        {
            //Liberamos el hexágono viejo y ocupamos el nuevo.
            if (hexagonoOrigen != null) hexagonoOrigen.Liberar();
            hexagonoDestino.Ocupar(objetoSeleccionado);
            objetoSeleccionado.HexagonoActual = hexagonoDestino;
            AudioEffects.Instance.PlaySound(IdSonido.Soltar);
        }
        else
        {
            //Sitio no válido: el edificio vuelve a su hexágono de origen.
            objetoSeleccionado.MoverASuelo(hexagonoOrigen.PuntoColocacion);
            AudioEffects.Instance.PlaySound(IdSonido.Cancelar);
        }

        Deseleccionar();
        editor.OcultarIndicador();                                                         //apaga la casilla iluminada.
        editor.MostrarMensaje("msg_move_select");
    }

    //Quita el resaltado, suelta el edificio t deja la herramienta sin selección.
    private void Deseleccionar()
    {
        if (objetoSeleccionado != null)
        {
            objetoSeleccionado.SetResaltado(false);                                        //quita también el resaltado rojo.
            objetoSeleccionado.Soltar();
        }
        objetoSeleccionado = null;
        hexagonoOrigen = null;
        hexagonoDestino = null;
    }
}
