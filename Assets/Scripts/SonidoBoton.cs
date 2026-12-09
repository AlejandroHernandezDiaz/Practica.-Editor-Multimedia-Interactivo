using UnityEngine;
using UnityEngine.UI;

//Hace que un botón reproduzca el sonido de click al pulsarlo.
[RequireComponent(typeof(Button))]                                                         //Obliga a que el objeto tenga un botón.
public class SonidoBoton : MonoBehaviour
{
    private void Awake()
    {
        //Busca el botón de este mismo objeto y reproduce el sonido a través del script audioEffects.
        GetComponent<Button>().onClick.AddListener(() => AudioEffects.Instance.PlaySound(IdSonido.ClickBoton));
    }
}
