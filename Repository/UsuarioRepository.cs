using Microsoft.EntityFrameworkCore;
using MiApi.Models;
public class UsuarioRepository : IUsuarioRepository
{
    private readonly AgendaContext _context;

    public UsuarioRepository(AgendaContext context)
    {
        _context = context;
    }

    public async Task<Usuarios?> ObtenerPorEmailAsync(string email)
    {
        return await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<Usuarios> CrearAsync(Usuarios usuario)
    {
        _context.Usuarios.Add(usuario);

        await _context.SaveChangesAsync();

        return usuario;
    }
}
