using System;
using System.Collections.Generic;
using UnityEngine;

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
public class AudioEffects : MonoBehaviour
{
    [Serializable] public class EntradaSonido
    {
        public IdSonido id;
        public AudioClip clip;
        [Range(0f, 1f)] public float volumen = 1f;
    }

    [SerializeField] private EntradaSonido[] sonidos;

    private static AudioEffects _instance;
    private AudioSource audioSource;
    private readonly Dictionary<IdSonido, EntradaSonido> tabla = new Dictionary<IdSonido, EntradaSonido>();

    //Getter: otros scripts pueden acceder a la instancia pero no modificarla.
    public static AudioEffects Instance 
    { get 
        { 
            return _instance; 
        } 
    }

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;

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
            Destroy(this);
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
