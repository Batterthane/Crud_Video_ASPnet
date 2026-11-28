using CrudUsuarios.Models;
using Microsoft.EntityFrameworkCore;

namespace CrudUsuarios.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios { get; set; }

    // ----- Métodos que ejecutan los procedimientos almacenados -----

    public List<Usuario> Listar() =>
        Usuarios.FromSqlInterpolated($"EXEC sp_ListarUsuarios").ToList();

    public Usuario? Obtener(int id) =>
        Usuarios.FromSqlInterpolated($"EXEC sp_ObtenerUsuario {id}")
                .AsEnumerable().FirstOrDefault();

    public void Crear(Usuario u) =>
        Database.ExecuteSqlInterpolated(
            $"EXEC sp_CrearUsuario {u.Nombre}, {u.Correo}, {u.Telefono}");

    public void Actualizar(Usuario u) =>
        Database.ExecuteSqlInterpolated(
            $"EXEC sp_ActualizarUsuario {u.Id}, {u.Nombre}, {u.Correo}, {u.Telefono}");

    public void Eliminar(int id) =>
        Database.ExecuteSqlInterpolated($"EXEC sp_EliminarUsuario {id}");
}
