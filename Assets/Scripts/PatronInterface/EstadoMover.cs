using UnityEngine;
using UnityEngine.EventSystems;

public class EstadoMover : IEstadoEditor
{
    private ObjetoEditable objetoSeleccionado; //el edificio que estoy moviendo
    private Hexagono hexagonoOrigen; //de dónde lo hemos cogido.
    private Hexagono hexagonoDestino; //el hexágono qu ehay bajo el ratón.
    private bool destinoValido;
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
            hexagonoOrigen = objeto.HexagonoActual; //recuerda de dónde viene.
            hexagonoDestino = hexagonoOrigen;
            destinoValido = true;
            objetoSeleccionado.SetResaltado(true);
            objetoSeleccionado.Levantar();
            editor.MostrarIndicador(hexagonoOrigen, true);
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
            if (editor.TryGetHexagono(out Hexagono hexagono))
            {
                objetoSeleccionado.MoverASuelo(hexagono.PuntoColocacion);
                hexagonoDestino = hexagono;

                //vale si es explanada y está libre, o es el hexágono de origen.
                bool valido = hexagono.EsConstruible && (!hexagono.EstaOcupado || hexagono == hexagonoOrigen);
                editor.MostrarIndicador(hexagono, valido);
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
        editor.OcultarIndicador(); //apaga la casilla iluminada.
        editor.MostrarMensaje("msg_move_select");
    }

    private void Deseleccionar()
    {
        if (objetoSeleccionado != null)
        {
            objetoSeleccionado.SetResaltado(false); //quita también el resaltado rojo.
            objetoSeleccionado.Soltar();
        }
        objetoSeleccionado = null;
        hexagonoOrigen = null;
        hexagonoDestino = null;
    }
}
