using Model.DTO;
using Model.Entity;
using Repository;

namespace API.Services
{
    public class ReservaService
    {
        private readonly IReservaRepository _repo;

        public ReservaService(IReservaRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<ReservaLaboratorioDto>> ListarAsync()
        {
            var list = await _repo.ListarAsync();

            return list.Select(r => new ReservaLaboratorioDto
            {
                IdReserva = r.IdReserva,
                Laboratorio = r.Laboratorio,
                FechaHoraInicio = r.FechaHoraInicio,
                FechaHoraFin = r.FechaHoraFin,
                Solicitante = r.Solicitante,
                Motivo = r.Motivo
            });
        }

        public async Task<ReservaLaboratorioDto?> ObtenerAsync(int id)
        {
            var r = await _repo.ObtenerAsync(id);
            if (r is null) return null;

            return new ReservaLaboratorioDto
            {
                IdReserva = r.IdReserva,
                Laboratorio = r.Laboratorio,
                FechaHoraInicio = r.FechaHoraInicio,
                FechaHoraFin = r.FechaHoraFin,
                Solicitante = r.Solicitante,
                Motivo = r.Motivo
            };
        }

        public async Task<ReservaLaboratorioDto> CrearAsync(ReservaLaboratorioDto dto)
        {
            var entity = new ReservaLaboratorio
            {
                Laboratorio = dto.Laboratorio,
                FechaHoraInicio = dto.FechaHoraInicio,
                FechaHoraFin = dto.FechaHoraFin,
                Solicitante = dto.Solicitante,
                Motivo = dto.Motivo
            };

            await _repo.CrearAsync(entity);
            dto.IdReserva = entity.IdReserva;
            return dto;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            return await _repo.EliminarAsync(id);
        }
    }
}
