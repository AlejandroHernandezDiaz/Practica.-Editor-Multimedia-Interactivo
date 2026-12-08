using UnityEngine;
using System;

public class GameManager : MonoBehaviour
{
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private float maxRayDistance = 100f; 
    [SerializeField] private GameObject[] prefabs;
    [SerializeField] private float velocidadRotacion = 0.4f;
    public float VelocidadRotacion => velocidadRotacion; //variable pública para que el script EstadoRotar la pueda leer
    [SerializeField] private float gradosPorTick = 60f; //cada cuandos grados suena un tick.
    public float GradosPorTick => gradosPorTick;
    private Hexagono hexagonoIndicado; //el hexágono que está iluminado ahora mismo.


    public event Action<String> MensajeCambiado;
    public event Action<bool> MenuObjetosCambiado;
    public event Action<bool> PopupEliminarCambiado;
    public event Action<bool> MenuInferiorCambiado;

    private IEstadoEditor estadoActual;

    private EstadoNeutral estadoNeutral = new EstadoNeutral();
    private EstadoConstruir estadoConstruir = new EstadoConstruir();
    private EstadoMover estadoMover = new EstadoMover();
    private EstadoRotar estadoRotar = new EstadoRotar();
    private EstadoDestruir estadoDestruir = new EstadoDestruir();

    void Start()
    {
        CambiarEstado(estadoNeutral);
    }

    void Update()
    {
        estadoActual.Ejecutar(this);
    }

    //Sale del estado actual y entra en el nuevo "nuevo estado"
    public void CambiarEstado(IEstadoEditor nuevoEstado)
    {
        if (estadoActual != null)
        {
            estadoActual.Salir(this);
            OcultarIndicador();
        }
        estadoActual = nuevoEstado;
        estadoActual.Entrar(this);
    }

    //Métodos para las opciones del menú inferior
    public void ActivarConstruir()
    {
        AudioEffects.Instance.PlaySound(IdSonido.HerramientaElegida);
        CambiarEstado(estadoConstruir);
    }
    public void ActivarMover()
    {
        AudioEffects.Instance.PlaySound(IdSonido.HerramientaElegida);
        CambiarEstado(estadoMover);
    }
    public void ActivarRotar()
    {
        AudioEffects.Instance.PlaySound(IdSonido.HerramientaElegida);
        CambiarEstado(estadoRotar);
    }
    public void ActivarDestruir()
    {
        AudioEffects.Instance.PlaySound(IdSonido.HerramientaElegida);
        CambiarEstado(estadoDestruir);
    }

    //Métodos para los botones del popup de destruir
    public void ConfirmarDestruir()
    {
        estadoDestruir.Confirmar();
        MostrarPopupEliminar(false);
    }
    public void CancelarDestruir()
    {
        estadoDestruir.Cancelar();
        MostrarPopupEliminar(false);
    }

    //Vuelve al estado neutral (no se está utilizando ninguna herramienta).
    public void VolverANeutral()
    {
        CambiarEstado(estadoNeutral);
    }

    //Cancela lo que se está haciendo, con sonido, y vuelve a neutral.
    public void CancelarAccion()
    {
        AudioEffects.Instance.PlaySound(IdSonido.Cancelar);
        VolverANeutral(); //llama al método de arriba.
    }

    //Elige un prefab y lo crea para seguir al ratón, cada botón del menú lateral llama a un prefab
    //"indice" indica la posicion del prefab en el array (de 0 a 11)
    public void SeleccionarPrefab(int indice)
    {
        if (indice < 0 || indice >= prefabs.Length) return;
        if (estadoActual != estadoConstruir)
        {
            CambiarEstado(estadoConstruir);
        }
        estadoConstruir.SeleccionarPrefab(prefabs[indice]);
        MostrarMensaje("msg_place");
        MostrarMenuObjetos(false);
    }

    //Avisa a la interfaz de que hay que mostrar un mensaje.
    //"clave" es la clave del texto en la tabla de localización.
    public void MostrarMensaje(string clave)
    {
        MensajeCambiado?.Invoke(clave);
    }

    //Pide a la interfaz que muestre u oculte el menú lateral.
    //"visible", true lo muestra, false lo oculta.
    public void MostrarMenuObjetos(bool visible)
    {
        MenuObjetosCambiado?.Invoke(visible);
    }

    //Pide a la interfaz que muestre u oculte el popup de confirmación de eliminar.
    public void MostrarPopupEliminar(bool visible)
    {
        PopupEliminarCambiado?.Invoke(visible);
    }

    //Pide a la interfaz que muestre u oculte el menú inferior de acciones.
    public void MostrarMenuInferior(bool visible)
    {
        MenuInferiorCambiado?.Invoke(visible);
    }

    //Lanza un rayo desde el ratón y dice si ha tocado el suelo.
    //"point" es el punto 3D donde toca el suelo.
    //Si toca el suelo devuelve true, sino false.
    public bool TryGetPointGround(out Vector3 point)
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, maxRayDistance, groundMask))
        {
            point = hit.point;
            return true;
        }
        point = Vector3.zero;
        return false;
    }

    //Lanza un rayo desde el ratón y dice si ha tocado un hexágono de terreno.
    //"hexagono" es el hexágono bajo el ratón, o null si no hay ninguno.
    //true si el rayo toca un hexágono.
    public bool TryGetHexagono(out Hexagono hexagono)
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        if(Physics.Raycast(ray, out hit, maxRayDistance, groundMask))
        {
            hexagono = hit.collider.GetComponentInParent<Hexagono>();
            return hexagono != null;
        }

        hexagono = null;
        return false;
    }

    //Ilumina el hexágono indicado y apaga el que estaba iluminado antes.
    //"hexagono" es el hexágono que se quiere iluminar.
    //"valido" es true si se puede construir en él, sino false.
    public void MostrarIndicador(Hexagono hexagono, bool valido)
    {
        if (hexagonoIndicado != null && hexagonoIndicado != hexagono)
        {
            hexagonoIndicado.SetIndicador(false); //apagamos el anterior.
        }
        hexagonoIndicado = hexagono;
        hexagonoIndicado.SetIndicador(true, valido);
    }

    //Apaga el indicador del hexágono iluminado, si lo hay.
    public void OcultarIndicador()
    {
        if (hexagonoIndicado != null)
        {
            hexagonoIndicado.SetIndicador(false);
            hexagonoIndicado = null;
        }
    }

    //Lanza un rayo desde el ratón y dice si ha tocado un objeto editable.
    //"objeto" es el objeto editable tocado, o null si no hay ninguno.
    //Devuelve true si el rayo toca un objeto editable
    public bool TryGetObjetoEditable(out ObjetoEditable objeto)
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, maxRayDistance))
        {
            objeto = hit.collider.GetComponentInParent<ObjetoEditable>(); //hit.collider es el collider que ha tocado el rayo
            return objeto != null; //devuelve true solo si encuentra el script
        }
        objeto = null;
        return false;
    }
}
