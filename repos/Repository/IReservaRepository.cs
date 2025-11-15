using Model.Entity;

namespace Repository
{
    public interface IReservaRepository
    {
        Task<IEnumerable<ReservaLaboratorio>> ListarAsync();

        Task<ReservaLaboratorio?> ObtenerAsync(int id);

        Task<ReservaLaboratorio> CrearAsync(ReservaLaboratorio reserva);

        Task<ReservaLaboratorio?> ActualizarAsync(ReservaLaboratorio reserva);

        Task<bool> EliminarAsync(int id);
    }
}
