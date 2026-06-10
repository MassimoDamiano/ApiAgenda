using MiApi.Models;

public class ContactoService
{
    private readonly IContactosRepository _contactoRepository;

    public ContactoService(IContactosRepository contactoRepository)
    {
        _contactoRepository = contactoRepository;
    }

    public Task<List<ContactoDto>> ObtenerTodosAsync()
    {
        var contactos = _contactoRepository.ObtenerTodos()
            .Select(MapearContactoDto)
            .ToList();

        return Task.FromResult(contactos);
    }

    public Task<ContactoDto?> ObtenerPorIdAsync(int id)
    {
        var contacto = _contactoRepository.ObtenerPorId(id);

        return Task.FromResult(contacto is null ? null : MapearContactoDto(contacto));
    }

    public Task<ContactoDto> CrearAsync(CrearContactoDto dto, int userId)
    {
        var contacto = new Contacto
        {
            Nombre = dto.Nombre,
            Apellido = dto.Apellido,
            Telefono = dto.Telefono,
            Email = dto.Email,
            Domicilio = dto.Domicilio,
            FechaNacimiento = dto.FechaNacimiento,
            Genero = dto.Genero,
            UsuarioId = userId
        };

        var creado = _contactoRepository.Agregar(contacto);

        if (!creado)
        {
            throw new InvalidOperationException("No se pudo crear el contacto.");
        }

        return Task.FromResult(MapearContactoDto(contacto));
    }

    public Task<ContactoDto?> EditarAsync(int id, CrearContactoDto dto)
    {
        var contacto = _contactoRepository.ObtenerPorId(id);

        if (contacto is null)
        {
            return Task.FromResult<ContactoDto?>(null);
        }

        contacto.Nombre = dto.Nombre;
        contacto.Apellido = dto.Apellido;
        contacto.Telefono = dto.Telefono;
        contacto.Email = dto.Email;
        contacto.Domicilio = dto.Domicilio;
        contacto.FechaNacimiento = dto.FechaNacimiento;
        contacto.Genero = dto.Genero;

        var actualizado = _contactoRepository.Actualizar(contacto);

        return Task.FromResult(actualizado ? MapearContactoDto(contacto) : null);
    }

    public Task<bool> EliminarAsync(int id)
    {
        var contacto = _contactoRepository.ObtenerPorId(id);

        if (contacto is null)
        {
            return Task.FromResult(false);
        }

        return Task.FromResult(_contactoRepository.Eliminar(contacto));
    }

    private static ContactoDto MapearContactoDto(Contacto contacto)
    {
        return new ContactoDto
        {
            Nombre = contacto.Nombre,
            Apellido = contacto.Apellido,
            Telefono = contacto.Telefono ?? string.Empty,
            Email = contacto.Email ?? string.Empty,
            Domicilio = contacto.Domicilio ?? string.Empty,
            FechaNacimiento = contacto.FechaNacimiento,
            Genero = contacto.Genero ?? string.Empty
        };
    }
}
