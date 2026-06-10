
using MiApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Storage;
using System.Security.Claims;

[Route("api/[controller]")]
[ApiController]
[Authorize]

public class ContactosController : ControllerBase
{
    private readonly AgendaContext _db;
    private readonly IContactosRepository _contactos;
    
    public ContactosController(IContactosRepository repository, AgendaContext db)
    {
        _contactos = repository;
        _db = db;
    }

    

    [HttpGet("/minimal/contactos")]
    public ActionResult ObtenerTodos()
    {
        {
            return Ok(_contactos.ObtenerTodos());
        }
   }


[HttpGet("/api/contacto/{id}")]
public ActionResult ObtenerPorId(int id)
    {
        var contactos = _contactos.ObtenerPorId(id);
        return Ok(contactos);
    }

[HttpPost("/api/contacto/add")]

public ActionResult<Contacto> Agregar(ContactoDto dto)
    {
        var contact = new Contacto
        {
            Nombre = dto.Nombre,
            Apellido = dto.Apellido,
            Telefono = dto.Telefono,
            Email = dto.Email,
            Domicilio = dto.Domicilio,
            FechaNacimiento = dto.FechaNacimiento,
            Genero = dto.Genero,
            UsuarioId = ObtenerUsuarioId(),
        };
        var estado = _contactos.Agregar(contact);
        return estado ?Ok(contact):StatusCode(500, "Error al insertar!");
    }

[HttpPut("/api/contacto/edit/{id}")]    public IActionResult Actualizar(int id, [FromBody] ContactoDto dto)
    {
        var contactDb = _contactos.ObtenerPorId(id);
        if (contactDb == null) return BadRequest();

        contactDb.Nombre = dto.Nombre;
        contactDb.Apellido = dto.Apellido;
        contactDb.Telefono = dto.Telefono;
        contactDb.Email = dto.Email;
        contactDb.Domicilio = dto.Domicilio;
        contactDb.FechaNacimiento = dto.FechaNacimiento;
        contactDb.Genero = dto.Genero;
        var estado = _contactos.Actualizar(contactDb);

        return estado ?Ok(contactDb):StatusCode(500, "Error al Actualizar!");
    }
    [HttpDelete("/api/contacto/delete/{id}")]
    public ActionResult Eliminar(int id)
    {
    if (!_contactos.Existe(id)) return BadRequest();

    var contactDb = _contactos.ObtenerPorId(id);
    var estado = _contactos.Eliminar(contactDb);


        return estado ?Ok("Contacto Eliminado"):StatusCode(500, "Error al Eliminar!");
    }

    private int ObtenerUsuarioId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(userId, out var id) ? id : 0;
    }

}
