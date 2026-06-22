namespace LogisticControlCenter.Modules.Formularios
{
    public class InspeccionVehicularResumen
    {
        public int Id { get; set; }
        public string Conductor { get; set; } = "";
        public string Patente { get; set; } = "";
        public DateTime FechaInspeccion { get; set; }
        public string Responsable { get; set; } = "";
        public string? FirmaPath { get; set; }
        public string? PdfPath { get; set; }
        public string Estado { get; set; } = "";
        public DateTime CreadoEn { get; set; }
        public DateTime? ActualizadoEn { get; set; }

        public int TotalItems { get; set; }
        public int TotalCumple { get; set; }
        public int TotalNoCumple { get; set; }
        public bool TieneNoCumple => TotalNoCumple > 0;
    }

    public class InspeccionVehicularDetalle
    {
        public int Id { get; set; }
        public int InspeccionId { get; set; }
        public int ItemNumero { get; set; }
        public string Descripcion { get; set; } = "";
        public string Cumple { get; set; } = "";
        public string? Observacion { get; set; }
        public DateTime CreadoEn { get; set; }
    }

    public class InspeccionVehicularFiltro
    {
        public string? FechaDesde { get; set; }
        public string? FechaHasta { get; set; }
        public string? Patente { get; set; }
        public string? Conductor { get; set; }
        public string? Estado { get; set; }
    }

    public class RevisionCamionJornadaResumen
    {
        public int Id { get; set; }

        public string Conductor { get; set; } = "";

        public string Patentes { get; set; } = "";

        public string LlavesPorteria { get; set; } = "";

        public string CamionCerrado { get; set; } = "";

        public string Comentario { get; set; } = "";

        public string? PdfPath { get; set; }

        public DateTime CreadoEn { get; set; }
    }

    public class RevisionCamionJornadaFiltro
    {
        public string? FechaDesde { get; set; }

        public string? FechaHasta { get; set; }

        public string? Patente { get; set; }

        public string? Conductor { get; set; }
    }
        public class ChecklistBodegaCajasResumen
    {
        public int Id { get; set; }

        public string RevisadoPor { get; set; } = "";

        public string EstadoCalles { get; set; } = "";

        public string Observaciones { get; set; } = "";

        public bool RequiereTicketSg { get; set; }

        public int TotalItems { get; set; }

        public int TotalNc { get; set; }

        public string? PdfPath { get; set; }

        public DateTime CreadoEn { get; set; }
    }

    public class ChecklistBodegaCajasFiltro
    {
        public string? FechaDesde { get; set; }

        public string? FechaHasta { get; set; }

        public string? Responsable { get; set; }
    }

    public class RevisionBodegaOficinasResumen
    {
        public int Id { get; set; }

        public string RevisadoPor { get; set; } = "";

        public bool EnviarTicketSg { get; set; }

        public int TotalItems { get; set; }

        public int TotalNc { get; set; }

        public string ObservacionesPasillos { get; set; } = "";

        public string ObservacionesBodega { get; set; } = "";

        public string ObservacionesOficinas { get; set; } = "";

        public string ObservacionesExterior { get; set; } = "";

        public string? PdfPath { get; set; }

        public DateTime CreadoEn { get; set; }
    }

    public class RevisionBodegaOficinasFiltro
    {
        public string? FechaDesde { get; set; }

        public string? FechaHasta { get; set; }

        public string? Responsable { get; set; }
    }
        public class ChecklistBodegaCajasDetalle
    {
        public int Id { get; set; }

        public int RevisionId { get; set; }

        public string Seccion { get; set; } = "";

        public string Grupo { get; set; } = "";

        public string Item { get; set; } = "";

        public string Ubicacion { get; set; } = "";

        public string Respuesta { get; set; } = "";

        public DateTime CreadoEn { get; set; }
    }

    public class RevisionBodegaOficinasDetalle
    {
        public int Id { get; set; }

        public int RevisionId { get; set; }

        public string Seccion { get; set; } = "";

        public string Grupo { get; set; } = "";

        public string Item { get; set; } = "";

        public string Respuesta { get; set; } = "";

        public DateTime CreadoEn { get; set; }
    }
}
