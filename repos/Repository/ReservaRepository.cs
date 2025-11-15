using Microsoft.EntityFrameworkCore;
using Model.Entity;

namespace Repository
{
    public class ReservaRepository : IReservaRepository
    {
        private readonly ReservasContext _context;

        public ReservaRepository(ReservasContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ReservaLaboratorio>> ListarAsync()
            => await _context.ReservasLaboratorio.AsNoTracking().ToListAsync();

        public async Task<ReservaLaboratorio?> ObtenerAsync(int id)
            => await _context.ReservasLaboratorio.FindAsync(id);

        public async Task<ReservaLaboratorio> CrearAsync(ReservaLaboratorio reserva)
        {
            _context.ReservasLaboratorio.Add(reserva);
            await _context.SaveChangesAsync();
            return reserva;
        }

        public async Task<ReservaLaboratorio?> ActualizarAsync(ReservaLaboratorio reserva)
        {
            var entity = await _context.ReservasLaboratorio.FindAsync(reserva.IdReserva);
            if (entity is null) return null;

            entity.Laboratorio = reserva.Laboratorio;
            entity.FechaHoraInicio = reserva.FechaHoraInicio;
            entity.FechaHoraFin = reserva.FechaHoraFin;
            entity.Solicitante = reserva.Solicitante;
            entity.Motivo = reserva.Motivo;

            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var entity = await _context.ReservasLaboratorio.FindAsync(id);
            if (entity is null) return false;

            _context.ReservasLaboratorio.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
