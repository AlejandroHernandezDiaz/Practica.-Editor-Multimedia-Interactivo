using UnityEngine;

public class EstadoNeutral : IEstadoEditor
{
   public void Entrar(GameManager editor)
   {
        editor.MostrarMensaje("");
   }
   public void Ejecutar(GameManager editor)
   {
        
   }
   public void Salir(GameManager editor)
   {

   }
}
