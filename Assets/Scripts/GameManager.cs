using UnityEngine;
using UnityEngine.EventSystems;

public class GameManager : MonoBehaviour
{
    [SerializeField] private LayerMask groundMask;
    [SerializeField] float maxRayDistance = 100f; 
    [SerializeField] private GameObject[] prefabs;
    private GameObject prefabActual; //prefab elegido por el jugador
    private GameObject instanciaActual; //copia del prefab que sigue al ratón
  
    void Start()
    {
        
    }

    void Update()
    {
        if (instanciaActual == null) return; //no hay nada que colocar
       
        if (TryGetPointGround(out Vector3 point))
        {
            instanciaActual.transform.position = point;
            if (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject())
            {
                instanciaActual = null; //se queda donde está
            }
        }
    }

    //Elige un prefab y lo crea para seguir al ratón, cada botón del menú lateral llama a un prefab
    //"indice" indica la posicion del prefab en el array
    public void SeleccionarPrefab(int indice)
    {
        if (indice < 0 || indice >= prefabs.Length) return;
        if (instanciaActual != null)
        {
            Destroy(instanciaActual);
        }
        prefabActual = prefabs[indice];
        instanciaActual = CrearInstancia(prefabActual, Vector3.zero);
    }

    //Instancia un prefab con una animación de aparición.
    //"prefab" es el prefab a crear, "position", la posición inicial,
    //y termina devolviendo el objeto creado con returns.
    private GameObject CrearInstancia(GameObject prefab, Vector3 position)
    {
        GameObject instancia = Instantiate(prefab, position, Quaternion.identity);
        instancia.GetComponent<ObjetoEditable>().PlayAppearAnimation();
        
        return instancia;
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
}
