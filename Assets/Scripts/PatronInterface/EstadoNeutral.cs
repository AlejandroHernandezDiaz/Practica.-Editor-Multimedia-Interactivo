using UnityEngine;

//Estado basal del juego, en reposo, sin usar ninguna función. Al terminar o cancelar cualquier acción se vuelve a este estado.
public class EstadoNeutral : IEstadoEditor
{
    //Al entrar en estado neutral se oculta el panel de mensajes.
   public void Entrar(GameManager editor)
   {
        editor.MostrarMensaje("");                                                         //Una clave vacía hace que PanelMensajesUI esconda el panel.
   }

   public void Ejecutar(GameManager editor)
   {
        
   }

   public void Salir(GameManager editor)
   {

   }
}
