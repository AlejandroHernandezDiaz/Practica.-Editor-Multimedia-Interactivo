using System;
using System.Collections.Generic;
using UnityEngine;

//enumeración pública de todos los efectos de sonido del juego.
public enum IdSonido
{
    ClickBoton,
    HerramientaElegida,
    Cancelar,
    Colocar,
    Soltar,
    Rotar,
    Eliminar
}

//Singleton, solo existe una instancia. Reproduce todos los efectos de sonido del juego.
//Cualquier script puede reproducir un sonido con AudioEffects.Instance.PlaySound().
public class AudioEffects : MonoBehaviour
{
    [Serializable] public class EntradaSonido
    {
        public IdSonido id;                                                                //Qué sonido es
        public AudioClip clip;                                                             //El archivo de audio
        [Range(0f, 1f)] public float volumen = 1f;                                         //Volumen del sonido
    }

    [SerializeField] private EntradaSonido[] sonidos;                                      //Array de sonidos que se rellena en el inspector.

    private static AudioEffects _instance;                                                 //Única instancia existente.
    private AudioSource audioSource;                                                       //Componente que emite el sonido.
    private readonly Dictionary<IdSonido, EntradaSonido> tabla = new Dictionary<IdSonido, EntradaSonido>();

    //Getter: otros scripts pueden acceder a la instancia pero no modificarla.
    public static AudioEffects Instance 
    { get 
        { 
            return _instance; 
        } 
    }

    //Se ejecuta al crearse el objeto: establece la instancia única y prepara el AudioSource y la tabla de sonidos.
    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;

            //Usa el AudioSource del objeto, si no tiene se crea uno.
            if (GetComponent<AudioSource>() != null)
            {
                audioSource = GetComponent<AudioSource>();
            }
            else
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }

            foreach (EntradaSonido entrada in sonidos)
            {
                tabla[entrada.id] = entrada;
            }
        }
        else
        {
            Destroy(this);                                                                 //Si ya había una instancia, la nueva se elimina para que no haya dos. 
        }
    }

    //Reproduce un efecto de sonido. Si falta el clip, no hace nada.
    //"id" indica el sonido a reproducir.
    public void PlaySound(IdSonido id)
    {
        if (tabla.TryGetValue(id, out EntradaSonido entrada) && entrada.clip != null)
        {
            audioSource.PlayOneShot(entrada.clip, entrada.volumen);
        }
    }
}
