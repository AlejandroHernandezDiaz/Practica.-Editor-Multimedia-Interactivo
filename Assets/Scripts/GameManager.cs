using UnityEngine;
using System;

public class GameManager : MonoBehaviour
{
    [SerializeField] private LayerMask groundMask;                                         //Capa de suelo generada y aplicada a todo el terreno de juego
    [SerializeField] private float maxRayDistance = 100f;                                  //Distancia máxima que alcanza el raycast.
    [SerializeField] private GameObject[] prefabs;                                         //array con x número de prefabs que podemos elegir luego en el inspector.
    [SerializeField] private float velocidadRotacion = 0.4f;                               //velocidad a la que rota el objeto elegido.
    public float VelocidadRotacion => velocidadRotacion;                                   //variable pública para que el script EstadoRotar la pueda leer.
    [SerializeField] private float gradosPorTick = 60f;                                    //cada cuandos grados suena un tick.
    public float GradosPorTick => gradosPorTick;                                           //variable pública para que el script EstadoRotar la pueda leer.
    private Hexagono hexagonoIndicado;                                                     //el hexágono que está iluminado ahora mismo.

    //eventos para el cambio de textos según la herramienta utilizada
    public event Action<String> MensajeCambiado;
    public event Action<bool> MenuObjetosCambiado;
    public event Action<bool> PopupEliminarCambiado;
    public event Action<bool> MenuInferiorCambiado;

    //estados usados por la máquina de estados para cambiar de herramienta o volver al estado neutral.
    private IEstadoEditor estadoActual;
    private EstadoNeutral estadoNeutral = new EstadoNeutral();
    private EstadoConstruir estadoConstruir = new EstadoConstruir();
    private EstadoMover estadoMover = new EstadoMover();
    private EstadoRotar estadoRotar = new EstadoRotar();
    private EstadoDestruir estadoDestruir = new EstadoDestruir();

    //al empezar, el juego comienza en estado neutral (sin usar ninguna herramienta).
    void Start()
    {
        CambiarEstado(estadoNeutral);
    }

    //ejecuta constantemente el estado en el que nos encontremos.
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

    //Métodos para las opciones del menú inferior, que activan los diferentes estados (construir, mover, rotar, destruir), y reproducen un sonido al pulsar el botón de cada herramienta.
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

    //Métodos para los botones del popup de destruir. False para ocultar el panel del popup.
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

    //Cancela lo que se está haciendo, reproduciendo su respectivo sonido, y vuelve a neutral. 
    public void CancelarAccion()
    {
        AudioEffects.Instance.PlaySound(IdSonido.Cancelar);
        VolverANeutral(); //llama al método de arriba.
    }

    //Elige un prefab y lo crea para seguir al ratón, cada botón del menú lateral llama a un prefab
    //"indice" indica la posicion del prefab en el array (de 0 a 11), y con ".Length" elegimos lo largo que es el array en el inspector.
    public void SeleccionarPrefab(int indice)
    {
        if (indice < 0 || indice >= prefabs.Length) return;
        if (estadoActual != estadoConstruir)                                               //si el estado actual no es construir, se cambia a estado construir.
        {
            CambiarEstado(estadoConstruir);
        }
        estadoConstruir.SeleccionarPrefab(prefabs[indice]);                                //se selecciona el objeto, se muestra el mensaje de colocar y se oculta el menú lateral.
        MostrarMensaje("msg_place");
        MostrarMenuObjetos(false);
    }

    //Avisa a la interfaz de que hay que mostrar un mensaje.
    //"clave" es la clave del texto en la tabla de localización UI_texts (nombre que le puse a la tabla).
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
    //true si el rayo toca un hexágono, sino false.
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
            hexagonoIndicado.SetIndicador(false);                                          //apagamos el anterior.
        }
        hexagonoIndicado = hexagono;
        hexagonoIndicado.SetIndicador(true, valido);                                       //encendemos el nuevo.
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
            objeto = hit.collider.GetComponentInParent<ObjetoEditable>();                  //hit.collider es el collider que ha tocado el rayo
            return objeto != null;                                                         //devuelve true solo si encuentra el script
        }
        objeto = null;
        return false;
    }
}
