using FarmaDesk.Entity;
using Microsoft.EntityFrameworkCore;

namespace FarmaDesk.DataAccess;

public static class DatabaseInitializer
{
    public static void Initialize(AppDBContext context)
    {
        context.Database.Migrate();

        var administratorRole = context.Roles.FirstOrDefault(role => role.Rol == "Administrador");
        if (administratorRole is null)
        {
            administratorRole = new Role
            {
                Rol = "Administrador",
                Descripcion = "Acceso completo al sistema",
                ID_Estado = 1
            };
            context.Roles.Add(administratorRole);
            context.SaveChanges();
        }

        if (!context.Usuarios.Any(user => user.Usuario == "admin"))
        {
            context.Usuarios.Add(new User
            {
                ID_Rol = administratorRole.ID_Rol,
                Nombre = "Administrador del sistema",
                Usuario = "admin",
                Clave = "Admin123",
                ID_Estado = 1
            });
            context.SaveChanges();
        }
    }
}
