using UnityEngine;

public class ObjetoEditable : MonoBehaviour
{
    [SerializeField] float appearDuration = 0.25f;
    //Reproduce la animación de aparición de los objetos editables (crece desde cero con un pequeño rebote).
    public void PlayAppearAnimation()
    {
        Vector3 escalaOriginal = transform.localScale;

        transform.localScale = Vector3.zero;
        LeanTween.scale(gameObject, escalaOriginal, appearDuration).setEaseOutBack();
    }

    public void Destruir()
    {
        Destroy(gameObject);
    }
}
