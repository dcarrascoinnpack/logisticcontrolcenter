namespace LogisticControlCenter.Modules.RechazosBobinas
{
    public class RechazoBobinaItem
    {
        public int Id { get; set; }

        public DateTime FechaRegistro { get; set; }

        public string Lote { get; set; } = "";

        public string ItemCode { get; set; } = "";

        public string ItemName { get; set; } = "";

        public string Uom { get; set; } = "";

        public decimal Quantity { get; set; }

        public string UbicacionBin { get; set; } = "";
        public string Operador { get; set; } = "";

        public string Maquina { get; set; } = "";

        public string MotivoRechazo { get; set; } = "";
    }

    public class RechazosBobinasKpiItem
    {
        public int RechazosHoy { get; set; }

        public int TotalRechazos { get; set; }

        public string UltimoLote { get; set; } = "";

        public string UltimoOperador { get; set; } = "";
    }

    public class RechazosBobinasPagedResult
    {
        public List<RechazoBobinaItem> Items { get; set; } = new();

        public int Total { get; set; }

        public int Pages { get; set; }
    }
}
