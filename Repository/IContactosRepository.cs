//INTERFAZ:
//Para que todas nuestras clases tengan un contrato que tiene que respetar la estructura que defina la interfaz
using MiApi.Models;

public interface IContactosRepository
{
    List<Contacto> ObtenerTodos();
    bool Existe(int Id);
    Contacto? ObtenerPorId(int Id);
    bool Agregar(Contacto contacto);
    bool Actualizar(Contacto contacto);
    bool Eliminar(Contacto contacto);
    bool Guardar();


}
