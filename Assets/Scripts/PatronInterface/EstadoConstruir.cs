using UnityEngine;
using UnityEngine.EventSystems;

public class EstadoConstruir : IEstadoEditor
{
    private GameObject instanciaActual; //el edificio que sigue al ratón

    public void Entrar(GameManager editor)
    {
        instanciaActual = null;
    }

    //Crea el edificio elegido para seguir al ratón
    //instancia el prefab con una animación de aparición
    public void SeleccionarPrefab(GameObject prefab)
    {
        if (instanciaActual != null)
        {
            Object.Destroy(instanciaActual);
        }
        instanciaActual = Object.Instantiate(prefab);
        instanciaActual.GetComponent<ObjetoEditable>().PlayAppearAnimation();
    }
    public void Ejecutar(GameManager editor)
    {
        if (instanciaActual == null) return;
        if (editor.TryGetPointGround(out Vector3 point))
        {
            instanciaActual.transform.position = point;

            if (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject())
            {
                instanciaActual = null; //se queda donde está
                editor.VolverANeutral();
            }
        }
    }
    public void Salir(GameManager editor)
    {
        if (instanciaActual != null)
        {
            Object.Destroy(instanciaActual); //salimos sin fijar el objeto y no se queda
        }

    }
}
