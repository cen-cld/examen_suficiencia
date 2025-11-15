namespace Model.Entity
{
    public class ReservaLaboratorio
    {
        public int IdReserva { get; set; }

        public string Laboratorio { get; set; } = string.Empty;

        public DateTime FechaHoraInicio { get; set; }

        public DateTime FechaHoraFin { get; set; }

        public string Solicitante { get; set; } = string.Empty;

        public string? Motivo { get; set; }
    }
}
