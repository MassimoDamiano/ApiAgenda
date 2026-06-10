using System.IO.Compression;
using MiApi.Models;
using Microsoft.EntityFrameworkCore;

public class ContactosRepository : IContactosRepository
{
    private readonly AgendaContext _db;
    public ContactosRepository(AgendaContext agendaContext)
    {
        _db = agendaContext;
    }

    public bool Actualizar(Contacto contacto)
    {
        _db.Contacto.Update(contacto);

        return Guardar();
    }

    public bool Agregar(Contacto contacto)
    {
        _db.Contacto.Add(contacto);
        return Guardar();

    }

    public bool Eliminar(Contacto contacto)
    {
        _db.Contacto.Remove(contacto);
        return Guardar();    }

    public bool Existe(int Id)
    {
        return _db.Contacto.Any(c=> c.Id == Id);
    }


    public Contacto? ObtenerPorId(int Id)
    {
       var contact = _db.Contacto.FirstOrDefault(c => c.Id == Id);
       return contact;
    }

   public List<Contacto> ObtenerTodos()
{
    return _db.Contacto.ToList();
}
    public bool Guardar()
    {
        return _db.SaveChanges()>=0?true : false;
    }
}
