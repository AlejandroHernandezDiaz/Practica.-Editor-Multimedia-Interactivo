using UnityEngine;
using UnityEngine.EventSystems;

public class EstadoConstruir : IEstadoEditor
{
    private GameObject instanciaActual; //el edificio que sigue al ratón.
    private bool posicionValida; //si el hexágono bajo el edificio permite construir.

    public void Entrar(GameManager editor)
    {
        instanciaActual = null;
        editor.MostrarMensaje("msg_create_select");
        editor.MostrarMenuObjetos(true);
        editor.MostrarMenuInferior(false);
    }

    //Crea el edificio elegido para seguir al ratón.
    //instancia el prefab con una animación de aparición.
    public void SeleccionarPrefab(GameObject prefab)
    {
        if (instanciaActual != null)
        {
            Object.Destroy(instanciaActual);
        }
        instanciaActual = Object.Instantiate(prefab);
        posicionValida = true;
        ObjetoEditable objeto = instanciaActual.GetComponent<ObjetoEditable>();
        objeto.PlayAppearAnimation();
        objeto.SetResaltado(true);
        objeto.Levantar();
    }
    public void Ejecutar(GameManager editor)
    {
        if (instanciaActual == null) return;
        if (editor.TryGetHexagono(out Hexagono hexagono))
        {
            ObjetoEditable objeto = instanciaActual.GetComponent<ObjetoEditable>();
            objeto.MoverASuelo(hexagono.PuntoColocacion);

            bool valida = hexagono.EsConstruible && !hexagono.EstaOcupado; //que esté libre.
            editor.MostrarIndicador(hexagono, valida); //ilumina la casilla verde o roja.
            ActualizarValidez(editor, objeto, valida);

            if (posicionValida && Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject())
            {
                objeto.SetResaltado(false);
                objeto.Soltar();
                hexagono.Ocupar(objeto); //el hexágono pasa a ocupado.
                objeto.HexagonoActual = hexagono; //el edificio recuerda dónde está.
                AudioEffects.Instance.PlaySound(IdSonido.Colocar);
                instanciaActual = null; //se queda donde está
                editor.VolverANeutral();
            }
        }
    }
    public void Salir(GameManager editor)
    {
        editor.MostrarMenuObjetos(false);
        editor.MostrarMenuInferior(true);

        if (instanciaActual != null)
        {
            Object.Destroy(instanciaActual); //salimos sin fijar el objeto y no se queda
        }

    }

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
