using MiApi.Models;

// Encapsula el inicio de sesion consultando usuarios desde la base de datos.
internal sealed class LoginUsuario(
    IUsuarioRepository usuarioRepository,
    PasswordHasher passwordHasher,
    TokenProvider tokenProvider)
{
    public sealed record Request(string Email, string Password);

    public async Task<string> Handle(Request request)
    {
        var usuario = await usuarioRepository.ObtenerPorEmailAsync(request.Email);

        if (usuario is null)
        {
            throw new Exception("Usuario no encontrado");
        }

        var passwordValida = PasswordEsValida(request.Password, usuario.Password);

        if (!passwordValida)
        {
            throw new Exception("La contraseña es incorrecta");
        }

        return tokenProvider.GenerarToken(usuario);
    }

    private bool PasswordEsValida(string passwordIngresada, string passwordGuardada)
    {
        if (passwordGuardada.Contains('-'))
        {
            return passwordHasher.Verificar(passwordIngresada, passwordGuardada);
        }

        return passwordIngresada == passwordGuardada;
    }
}
