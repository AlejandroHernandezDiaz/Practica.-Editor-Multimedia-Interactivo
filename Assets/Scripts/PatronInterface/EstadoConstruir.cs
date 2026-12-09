using UnityEngine;
using UnityEngine.EventSystems;

//Estado de la herramienta Construir
public class EstadoConstruir : IEstadoEditor
{
    private GameObject instanciaActual;                                                    //el edificio que sigue al ratón.
    private bool posicionValida;                                                           //si el hexágono bajo el edificio permite construir.

    //Al entrar, no hay ningún objeto seleccionado, salta un mensaje pidiendo que elijas uno, y al mismo tiempo aparece el menú lateral de objetos y el inferior se oculta.
    public void Entrar(GameManager editor)
    {
        instanciaActual = null;
        editor.MostrarMensaje("msg_create_select");
        editor.MostrarMenuObjetos(true);
        editor.MostrarMenuInferior(false);
    }

    //Crea el edificio elegido para seguir al ratón.
    //instancia el prefab con una animación de aparición, lo resalta y lo levanta a la altura indicada.
    public void SeleccionarPrefab(GameObject prefab)
    {
        if (instanciaActual != null)                                                       //si ya había uno sin colocar, lo elimina.
        {
            Object.Destroy(instanciaActual);
        }
        instanciaActual = Object.Instantiate(prefab);
        posicionValida = true;                                                             //Empieza asumiendo que la posición es válida hasta mirar el tipo de hexágono. 

        ObjetoEditable objeto = instanciaActual.GetComponent<ObjetoEditable>();

        objeto.PlayAppearAnimation();
        objeto.SetResaltado(true);
        objeto.Levantar();
    }

    //Coloca el edificio sobre el hexágono debajo del ratón (en el aire), comprueba si se puede construir, y si es así, lo fija con un click.
    public void Ejecutar(GameManager editor)
    {
        if (instanciaActual == null) return;
        if (editor.TryGetHexagono(out Hexagono hexagono))
        {
            ObjetoEditable objeto = instanciaActual.GetComponent<ObjetoEditable>();
            objeto.MoverASuelo(hexagono.PuntoColocacion);

            bool valida = hexagono.EsConstruible && !hexagono.EstaOcupado;                 //que esté libre.
            editor.MostrarIndicador(hexagono, valida);                                     //ilumina la casilla verde o roja.
            ActualizarValidez(editor, objeto, valida);

            //Solo se coloca si la posición es válida y se hace click fuera de la interfaz.
            if (posicionValida && Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject())
            {
                objeto.SetResaltado(false); 
                objeto.Soltar();
                hexagono.Ocupar(objeto);                                                   //el hexágono pasa a ocupado.
                objeto.HexagonoActual = hexagono;                                          //el edificio recuerda dónde está.
                AudioEffects.Instance.PlaySound(IdSonido.Colocar);
                instanciaActual = null;                                                    //se queda donde está, no sigue al ratón.
                editor.VolverANeutral();
            }
        }
    }

    //Al salir de la herramienta, se cierra el menú lateral, y vuelve a mostrarse el menú inferior.
    public void Salir(GameManager editor)
    {
        editor.MostrarMenuObjetos(false);
        editor.MostrarMenuInferior(true);

        if (instanciaActual != null)
        {
            Object.Destroy(instanciaActual);                                               //salimos sin fijar el objeto y no se queda
        }

    }

    //Si la posición es válida, en el panel de mensajes saldrá un mensaje pidiendo colocar el objeto; mientras que si no lo es, aparece un mensaje indicando que no puedes construir ahí.
    private void ActualizarValidez(GameManager editor, ObjetoEditable objeto, bool valida)
    {
        if (valida == posicionValida) return;

        posicionValida = valida;
        objeto.SetInvalido(!valida);
        if (valida)
        {
            editor.MostrarMensaje("msg_place");
        }
        else
        {
            editor.MostrarMensaje("msg_no_build");
        }
    }
}
