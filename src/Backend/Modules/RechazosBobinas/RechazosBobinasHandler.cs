using System.Diagnostics;
using System.Text.Json;
using ClosedXML.Excel;
using LogisticControlCenter.Services;

namespace LogisticControlCenter.Modules.RechazosBobinas
{
    public class RechazosBobinasHandler
    {
        private readonly RechazosBobinasService _service;

        public RechazosBobinasHandler(DbService db)
        {
            _service = new RechazosBobinasService(db);
        }

        public async Task<string> Handle(string action, Dictionary<string, object>? payload)
        {
            try
            {
                Console.WriteLine($"📥 ACTION: {action}");

                switch (action)
                {
                    case "rechazos.obtenerRechazos":
                        return await ObtenerRechazos(ExtractData(payload));

                    case "rechazos.obtenerKpis":
                        return await ObtenerKpis();

                    case "rechazos.exportarExcel":
                        return await ExportarExcel(ExtractData(payload));

                    default:
                        return Error($"Acción no reconocida: {action}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ ERROR HANDLER RECHAZOS: {ex}");
                return Error(ex.Message);
            }
        }

        private async Task<string> ObtenerRechazos(Dictionary<string, object>? data)
        {
            int page = GetInt(data, "page", 1);
            int limit = GetInt(data, "limit", 20);

            string fechaDesde = GetString(data, "fechaDesde");
            string fechaHasta = GetString(data, "fechaHasta");
            string lote = GetString(data, "lote");
            string operador = GetString(data, "operador");

            var result = await _service.ObtenerRechazos(
                page,
                limit,
                fechaDesde,
                fechaHasta,
                lote,
                operador
            );

            return Ok(
                new
                {
                    items = result.Items ?? new List<RechazoBobinaItem>(),
                    page,
                    pages = result.Pages,
                    total = result.Total,
                }
            );
        }

        private async Task<string> ObtenerKpis()
        {
            var kpis = await _service.ObtenerKpis();

            return Ok(
                new
                {
                    rechazosHoy = kpis.RechazosHoy,
                    totalRechazos = kpis.TotalRechazos,
                    ultimoLote = kpis.UltimoLote,
                    ultimoOperador = kpis.UltimoOperador,
                }
            );
        }

        private async Task<string> ExportarExcel(Dictionary<string, object>? data)
        {
            int limit = 100000;

            string fechaDesde = GetString(data, "fechaDesde");
            string fechaHasta = GetString(data, "fechaHasta");
            string lote = GetString(data, "lote");
            string operador = GetString(data, "operador");

            var result = await _service.ObtenerRechazos(
                1,
                limit,
                fechaDesde,
                fechaHasta,
                lote,
                operador
            );

            if (result.Items == null || result.Items.Count == 0)
                return Error("No hay datos para exportar");

            var desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            var filePath = Path.Combine(
                desktop,
                $"rechazos_bobinas_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
            );

            using (var workbook = new XLWorkbook())
            {
                var ws = workbook.Worksheets.Add("Rechazos Bobinas");

                string[] headers =
                {
                    "ID",
                    "Fecha Registro",
                    "Lote",
                    "Código",
                    "Producto",
                    "Unidad",
                    "Cantidad",
                    "Ubicación BIN",
                    "Operador",
                    "Máquina",
                    "Motivo Rechazo",
                };

                for (int i = 0; i < headers.Length; i++)
                    ws.Cell(1, i + 1).Value = headers[i];

                int row = 2;

                foreach (var item in result.Items)
                {
                    ws.Cell(row, 1).Value = item.Id;
                    ws.Cell(row, 2).Value = item.FechaRegistro;
                    ws.Cell(row, 3).Value = item.Lote;
                    ws.Cell(row, 4).Value = item.ItemCode;
                    ws.Cell(row, 5).Value = item.ItemName;
                    ws.Cell(row, 6).Value = item.Uom;
                    ws.Cell(row, 7).Value = item.Quantity;
                    ws.Cell(row, 8).Value = item.UbicacionBin;
                    ws.Cell(row, 9).Value = item.Operador;
                    ws.Cell(row, 10).Value = item.Maquina;
                    ws.Cell(row, 11).Value = item.MotivoRechazo;
                    row++;
                }

                ws.Columns().AdjustToContents();

                workbook.SaveAs(filePath);
                Process.Start(new ProcessStartInfo { FileName = filePath, UseShellExecute = true });
            }

            return Ok(new { path = filePath });
        }

        private static Dictionary<string, object>? ExtractData(Dictionary<string, object>? payload)
        {
            if (payload == null || !payload.ContainsKey("data"))
                return null;

            if (payload["data"] is JsonElement je && je.ValueKind == JsonValueKind.Object)
            {
                return JsonSerializer.Deserialize<Dictionary<string, object>>(je.GetRawText());
            }

            return null;
        }

        private string Ok(object? data)
        {
            return JsonSerializer.Serialize(
                new
                {
                    ok = true,
                    data,
                    error = (string?)null,
                }
            );
        }

        private string Error(string message)
        {
            return JsonSerializer.Serialize(
                new
                {
                    ok = false,
                    data = (object?)null,
                    error = message,
                }
            );
        }

        private static string GetString(Dictionary<string, object>? data, string key)
        {
            if (data == null || !data.TryGetValue(key, out var value) || value == null)
                return "";

            if (value is JsonElement je)
                return je.ValueKind == JsonValueKind.String ? je.GetString() ?? "" : je.ToString();

            return value.ToString() ?? "";
        }

        private static int GetInt(Dictionary<string, object>? data, string key, int defaultValue)
        {
            if (data == null || !data.TryGetValue(key, out var value) || value == null)
                return defaultValue;

            if (value is JsonElement je)
            {
                if (je.TryGetInt32(out var n))
                    return n;

                if (int.TryParse(je.ToString(), out var ns))
                    return ns;
            }

            return int.TryParse(value.ToString(), out var result) ? result : defaultValue;
        }
    }
}
