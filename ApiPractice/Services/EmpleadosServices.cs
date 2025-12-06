using ApiPractice.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiPractice.Services
{
    public class EmpleadosServices : IEmpleadosServices
    {
        private readonly PruebaApiContext _context;
        private readonly DbSet<Empleado> _dbSet;

        public EmpleadosServices(PruebaApiContext context)
        {
            _context = context;
            _dbSet = _context.Set<Empleado>();
        }

        public async Task<int> AddUser(Empleado modelo)
        {
            //Agrega la entidad al ChangeTracker
            await _context.Empleados.AddAsync(modelo);

            //Guarda los cambios en la base de datos
            int filasAfectadas = await _context.SaveChangesAsync();

            //Retorna el número de filas afectadas
            return filasAfectadas;
        }

        public async Task<List<Empleado>> AllUsers()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<int> DeleteUser(int id)
        {
            // Buscamos el empleado por su ID
            var empleado = await _context.Empleados.FindAsync(id);
            if (empleado == null)
            {
                return 0; // No se encontró el empleado
            }

            // Marcamos la entidad para eliminación
            _context.Empleados.Remove(empleado);

            // Guardamos los cambios en la base de datos y retornamos el número de filas afectadas
            return await _context.SaveChangesAsync();
        }

        public async Task<int> UpdateUser(Empleado modelo)
        {
            _context.Empleados.Update(modelo);
            return await _context.SaveChangesAsync();
        }
    }
}
