using UnityEngine;
using System.Collections.Generic;

//Script que llevan todos los edificios construibles. Gestiona sus animaciones, el resaltado de color, su altura cuando están en el aire y el hexágono de terreno donde están colocados.
public class ObjetoEditable : MonoBehaviour
{
    //variables de  duración de las animaciones de aparición, aterrizaje y destrucción del objeto. Y escalado del squash and stretch.
    [SerializeField] float duracionAparicion = 0.25f;
    [SerializeField] private Vector3 escalaAplastado = new Vector3(1.2f, 0.8f, 1.2f);
    [SerializeField] private float duracionAterrizaje = 0.2f;
    [SerializeField] private float duracionEliminar = 0.25f;

    //variables de color e intensidad de los resaltados.
    [SerializeField] private Color colorResaltado = new Color(1f, 0.85f, 0.2f);            //color al seleccionarlo.
    [SerializeField, Range(0f, 1f)] private float intensidadResaltado = 0.5f;              //cuánto se mezcla con el color original.
    [SerializeField] private Color colorInvalido = Color.red;                              //color si la posición no es válida.
    public Hexagono HexagonoActual { get; set; }                                           //el hexágono donde está colocado el edificio, null si no está colocado.

    //altura a la que va el objeto en el aire y velocidad a la que sube y baja.
    [SerializeField] private float alturaLevantado = 1.5f;
    [SerializeField] private float velocidadVertical = 4f;

    [SerializeField] private ParticleSystem particulasAterrizaje;                          //efecto de partículas al tocar el suelo.

    private Vector3 puntoSuelo;                                                            //donde está el objeto sobre el suelo, sin la altura.
    private float alturaActual;
    private float alturaObjetivo;
    private bool aterrizando;

    private static readonly int IdColorBase = Shader.PropertyToID("_BaseColor");           //URP / HDRP
    private static readonly int IdColor = Shader.PropertyToID("Color");                    //Built-in

    //un material del objeto, la propiedad de color que usa y su color original.
    private class DyedMaterial
    {
        public Material material;
        public int propiedad;
        public Color original;
    }

    private readonly List<DyedMaterial> materiales = new List<DyedMaterial>();

    private Vector3 escalaOriginal;

    //Se ejecuta una vez al crear el edificio, guarda su escala original y el color original de sus materiales.
    private void Awake()
    {
        escalaOriginal = transform.localScale;
        GuardarMateriales();
    }

    //Sube o baja el edificio desde su actura actual hasta la altura objetivo. Al tocar el suelo lanza la animación de aterrizaje.
    private void Update()
    {
        if (alturaActual == alturaObjetivo) return;                                        //Si ya está a la altura correspondiente no hace nada.

        alturaActual = Mathf.MoveTowards(alturaActual, alturaObjetivo, velocidadVertical * Time.deltaTime);
        AplicarPosicion();

        if (aterrizando && alturaActual == alturaObjetivo)
        {
            aterrizando = false;
            PlayPlaceAnimation();   // al tocar el suelo, squash and stretch
            CrearParticulas();
        }
    }

    //Crea las partículas al aterrizar.
    private void CrearParticulas()
    {
        if (particulasAterrizaje == null) return;
        Instantiate(particulasAterrizaje, puntoSuelo, Quaternion.identity);
    }

    //Levanta el objeto sobre el suelo.
    public void Levantar()
    {
        if (alturaObjetivo == alturaLevantado) return;

        puntoSuelo = transform.position - Vector3.up * alturaActual;
        alturaObjetivo = alturaLevantado;
        aterrizando = false;
    }

    //Suelta el objeto: cae hasta el suelo y hace el efecto de aterrizaje.
    public void Soltar()
    {
        if (alturaObjetivo == 0f) return;

        alturaObjetivo = 0f;
        aterrizando = true;
    }

    //Coloca el objeto sobre un punto del suelo, respetando la altura a la que está levantado.
    //"punto" es el puntodel suelo bajo el objeto.
    public void MoverASuelo(Vector3 punto)
    {
        puntoSuelo = punto;
        AplicarPosicion();
    }

    //Mueve el objeto a la posición del suelo, mas la actura actual.
    private void AplicarPosicion()
    {
        transform.position = puntoSuelo + Vector3.up * alturaActual;
    }

    //Activa o desactiva el resaltado del objeto.
    //"resaltado" es true para resaltar, false para volver al color original
    public void SetResaltado(bool resaltado)
    {
        if (resaltado)
        {
            MezclarColor(colorResaltado);
        }
        else
        {
            RestaurarColor();
        }
    }

    //Cambia el resaltado a rojo (posición no válida) o vuelve al resaltado normal.
    //"inválido" es true para ponerlo en rojo.
    public void SetInvalido(bool invalido)
    {
        if(invalido)
        {
            MezclarColor(colorInvalido);
        }
        else
        {
            MezclarColor(colorResaltado);
        }
    }

    //Mezcla el color original de cada material con el color de destino.
    private void MezclarColor(Color destino)
    {
        foreach (DyedMaterial dyed in materiales)
        {
            Color color = Color.Lerp(dyed.original, destino, intensidadResaltado);
            dyed.material.SetColor(dyed.propiedad, color);
        }
    }

    //Devuelve cada material a su color original.
    private void RestaurarColor()
    {
        foreach (DyedMaterial dyed in materiales)
        {
            dyed.material.SetColor(dyed.propiedad, dyed.original);
        }
    }

    //Guarda una copia de los materiales y su color original, para poder resaltar y luego restaurar lo original.
    private void GuardarMateriales()
    {
        foreach (Renderer render in GetComponentsInChildren<Renderer>())
        {
            foreach (Material material in render.materials)
            {
            int propiedad;
            if (material.HasProperty(IdColorBase)) propiedad = IdColorBase;
            else if (material.HasProperty(IdColor)) propiedad = IdColor;
            else continue;

            materiales.Add(new DyedMaterial { material = material, propiedad = propiedad, original = material.GetColor(propiedad) });
            }
        }
    }

    //Se ejecuta al destruirse el edificio, destruyendo las copias de materiales creadas en el script.
    private void OnDestroy()
    {
        foreach (DyedMaterial dyed in materiales)
        {
            if (dyed.material != null) Destroy(dyed.material);                             //Destruye el material si todavía existe.
        }
    }

    //Reproduce la animación de aparición de los objetos editables (crece desde cero con un pequeño rebote).
    public void PlayAppearAnimation()
    {
        transform.localScale = Vector3.zero;
        LeanTween.scale(gameObject, escalaOriginal, duracionAparicion).setEaseOutBack();
    }

    //Animación de aterrizaje (squash and stretch): se aplasta y vuelve a su tamaño original.
    public void PlayPlaceAnimation()
    {
        LeanTween.cancel(gameObject);
        transform.localScale = escalaOriginal;

        Vector3 aplastado = Vector3.Scale(escalaOriginal, escalaAplastado);
        LeanTween.scale(gameObject, aplastado, duracionAterrizaje / 2f).setEaseOutQuad().setLoopPingPong(1);
    }

    //Elimina el objeto con una animación: se encoge hasta desaparecer y se destruye.
    public void Destruir()
    {
        if (HexagonoActual != null)
        {
            HexagonoActual.Liberar();                                                      //el hexágono vuelve a estar libre.
        }

        foreach (Collider objetocollider in GetComponentsInChildren<Collider>())
        {
            objetocollider.enabled = false;                                                //mientras desaparece no se puede seleccionar.
        }

        LeanTween.cancel(gameObject);
        LeanTween.scale(gameObject, Vector3.zero, duracionEliminar).setEaseInBack().setOnComplete(() => Destroy(gameObject));
    }
}
