using UnityEngine;

public enum TipoHexagono
{
    Explanada,
    Rio,
    Bosque,
    Mar,
    Montana
}

public class Hexagono : MonoBehaviour
{
    [SerializeField] private TipoHexagono tipo;

    //colores y fuerza del indicador de hexágono donde va a caer el objeto.
    [SerializeField] private Color colorvalido = Color.green;
    [SerializeField] private Color colorInvalido = Color.red;
    [SerializeField, Range(0f, 1f)] private float intensidadIndicador = 0.6f;

    private ObjetoEditable ocupante; //el edificio que hay encima (null si está libre).
    private Collider colision;

    private Renderer[] renderizadores;
    private MaterialPropertyBlock bloque;
    private static readonly int IdColorBase = Shader.PropertyToID("_BaseColor"); //URP
    private static readonly int IdColor = Shader.PropertyToID("_Color"); //Built-in


    public TipoHexagono Tipo => tipo;
    public bool EsConstruible => tipo == TipoHexagono.Explanada; //True si el tipo de terreno permite construir (solo explanadas).
    public bool EstaOcupado => ocupante != null; //true si ya hay un edificio colocado en ese hexágono.

    private void Awake()
    {
        colision = GetComponentInChildren<Collider>();
        renderizadores = GetComponentsInChildren<Renderer>();
        bloque = new MaterialPropertyBlock();
    }

    //Punto donde se coloca un edificio, en el centro del hexágono, a la altura de su superficie.
    public Vector3 PuntoColocacion
    {
        get
        {
            Bounds limites = colision.bounds;
            return new Vector3(limites.center.x, limites.max.y, limites.center.z); //lo centra en el hexágono pero queda en su superficie.
        }
    }

    //Marca el hexágono como ocupado por un edificio.
    //"objeto" es el edificio que se coloca encima.
    public void Ocupar(ObjetoEditable objeto)
    {
        ocupante = objeto;
    }
    
    //Marca el hexágono como libre.
    public void Liberar()
    {
        ocupante = null;
    }

    //Ilumina el hexágono para indicar dónde va a caer el edificio.
    //"activo" es true para iluminarlo, false para devolverlo a su color normal.
    //"valido" es true si se puede construir en él (color válido), false si no (color inválido).
    public void SetIndicador(bool activo, bool valido = true)
    {
        foreach (Renderer render in renderizadores)
        {
            if (!activo)
            {
                render.SetPropertyBlock(null); //quita el color añadido
                continue;
            }

            Color aviso = valido ? colorvalido : colorInvalido;
            Material material = render.sharedMaterial;

            //Mezclamos el color original del material con el de aviso.
            if (material.HasProperty(IdColorBase))
            {
                bloque.SetColor(IdColorBase, Color.Lerp(material.GetColor(IdColorBase), aviso, intensidadIndicador));
            }
            if (material.HasProperty(IdColor))
            {
                bloque.SetColor(IdColor, Color.Lerp(material.GetColor(IdColor), aviso, intensidadIndicador));
            }

            render.SetPropertyBlock(bloque);
        }
    }
}
