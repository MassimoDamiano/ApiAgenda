using MiApi.Models;

public interface IUsuarioRepository
{
    Task<Usuarios?> ObtenerPorEmailAsync(string email);

    Task<Usuarios> CrearAsync(Usuarios usuario);
}