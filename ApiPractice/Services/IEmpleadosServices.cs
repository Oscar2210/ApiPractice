using ApiPractice.Models;

namespace ApiPractice.Services
{
    public interface IEmpleadosServices
    {
        Task<List<Empleado>> AllUsers();
        Task<int> AddUser(Empleado modelo);
        Task<int> UpdateUser(Empleado modelo);
        Task<int> DeleteUser(int id);
    }
}
