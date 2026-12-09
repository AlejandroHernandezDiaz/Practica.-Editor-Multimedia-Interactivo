//Contrato que cumplen todos los estados del editor (neutral, construir, mover, rotar y destruir).
//El GameManager, que es la máquina de estados, solo conoce esta interfaz, y puede ejecutar cualquier estado sin saber cuál es. 
public interface IEstadoEditor
{
    void Entrar(GameManager editor);
    void Ejecutar(GameManager editor);
    void Salir(GameManager editor);
}
