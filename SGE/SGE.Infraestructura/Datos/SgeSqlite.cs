using Microsoft.EntityFrameworkCore;
using SGE.Aplicacion.Usuarios;
using SGE.Dominio.Usuarios;
using SGE.Infraestructura;

namespace SGE.Infraestructura;

public class SgeSqlite
{

    public static void Inicializar(SgeContext context, IConversorService conversor)
    {
        if (context.Database.EnsureCreated())
        {
            Console.WriteLine("Se creó base de datos");
            
            var connection = context.Database.GetDbConnection();
            connection.Open();
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "PRAGMA journal_mode=DELETE;";
                command.ExecuteNonQuery();
            }

            var admin = new Usuario("Administrador", new Email("admin", "sge.com"), conversor.Convertir("admin123"), true);

            var user1 = new Usuario("PrimerUsuario", new Email("PrimerUsuario", "gmail.com"), conversor.Convertir("password123"), false);
            user1.AgregarPermiso(Permiso.ExpedienteAlta);
            user1.AgregarPermiso(Permiso.ExpedienteModificacion);
            
            var user2 = new Usuario("SegundoUsuario", new Email("SegundoUsuario", "gmail.com"), conversor.Convertir("password123"), false);
            
            context.Usuarios.Add(admin);
            context.Usuarios.Add(user1);
            context.Usuarios.Add(user2);

            context.SaveChanges();
        }
    }
}