using MiApi.Models;

public class AuthService
{
    private readonly IUsuarioRepository _userRepository;
    private readonly PasswordHasher _passwordHasher;
    private readonly JwtService _jwtService;

    public AuthService(
        IUsuarioRepository userRepository,
        PasswordHasher passwordHasher,
        JwtService jwtService)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtService = jwtService;
    }

    public async Task<string> Login(LoginDto dto)
    {
        var usuario =
            await _userRepository.ObtenerPorEmailAsync(dto.Email);

        if (usuario == null)
        {
            throw new Exception("Usuario no encontrado");
        }

        bool passwordValida =
            PasswordEsValida(dto.Password, usuario.Password);

        if (!passwordValida)
        {
            throw new Exception("Contraseña incorrecta");
        }

        return _jwtService.GenerarToken(usuario);
    }

    public async Task<Usuarios> Register(RegisterDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Email) ||
            string.IsNullOrWhiteSpace(dto.Password))
        {
            throw new Exception("Email y contraseña son obligatorios");
        }

        var usuarioExistente =
            await _userRepository.ObtenerPorEmailAsync(dto.Email);

        if (usuarioExistente != null)
        {
            throw new Exception("El usuario ya existe");
        }

        var usuario = new Usuarios
        {
            Email = dto.Email.Trim(),
            Password = _passwordHasher.Hash(dto.Password)
        };

        return await _userRepository.CrearAsync(usuario);
    }

    private bool PasswordEsValida(string passwordIngresada, string passwordGuardada)
    {
        if (passwordGuardada.Contains('-'))
        {
            return _passwordHasher.Verificar(passwordIngresada, passwordGuardada);
        }

        return passwordIngresada == passwordGuardada;
    }
}
