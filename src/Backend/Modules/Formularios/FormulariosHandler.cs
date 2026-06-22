using System.Diagnostics;
using System.Text.Json;
using LogisticControlCenter.Repositories.Formularios;
using LogisticControlCenter.Services;

namespace LogisticControlCenter.Modules.Formularios
{
    public class FormulariosHandler
    {
        private readonly FormulariosService _service;

        public FormulariosHandler(DbService db)
        {
            var inspeccionRepo = new InspeccionVehicularRepository(db);
            var revisionCamionRepo = new RevisionCamionJornadaRepository(db);
            var checklistBodegaRepo = new ChecklistBodegaCajasRepository(db);
            var revisionBodegaRepo = new RevisionBodegaOficinasRepository(db);

            _service = new FormulariosService(
                inspeccionRepo,
                revisionCamionRepo,
                checklistBodegaRepo,
                revisionBodegaRepo
            );
        }

        public async Task<string> Handle(string action, Dictionary<string, object>? data)
        {
            try
            {
                Console.WriteLine($"📥 ACTION FORMULARIOS: {action}");

                switch (action)
                {
                    case "formularios.inspeccionesVehiculares.listar":
                        return await ListarInspeccionesVehiculares(data);

                    case "formularios.revisionCamionJornada.listar":
                        return await ListarRevisionCamionJornada(data);

                    case "formularios.checklistBodegaCajas.listar":
                        return await ListarChecklistBodegaCajas(data);

                    case "formularios.revisionBodegaOficinas.listar":
                        return await ListarRevisionBodegaOficinas(data);

                    case "formularios.inspeccionesVehiculares.detalle":
                        return await ObtenerDetalleInspeccionVehicular(data);
                    case "formularios.checklistBodegaCajas.detalle":
    return await ObtenerDetalleChecklistBodegaCajas(data);

case "formularios.revisionBodegaOficinas.detalle":
    return await ObtenerDetalleRevisionBodegaOficinas(data);

                    case "formularios.abrirPdf":
                        return AbrirPdf(data);

                    case "formularios.guardarAbrirExcel":
                        return GuardarAbrirExcel(data);

                    default:
                        return Error($"Acción no reconocida en Formularios: {action}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ ERROR HANDLER FORMULARIOS: {ex}");
                return Error(ex.Message);
            }
        }

        private async Task<string> ListarInspeccionesVehiculares(Dictionary<string, object>? data)
        {
            var filtro = new InspeccionVehicularFiltro();

            if (data != null && data.TryGetValue("data", out var rawData))
            {
                var json = JsonSerializer.Serialize(rawData);
                filtro =
                    JsonSerializer.Deserialize<InspeccionVehicularFiltro>(
                        json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                    ) ?? new InspeccionVehicularFiltro();
            }

            var resultado = await _service.ObtenerInspeccionesVehiculares(filtro);

            return Ok(resultado);
        }

        private async Task<string> ListarRevisionCamionJornada(Dictionary<string, object>? data)
        {
            var filtro = new RevisionCamionJornadaFiltro();

            if (data != null && data.TryGetValue("data", out var rawData))
            {
                var json = JsonSerializer.Serialize(rawData);

                filtro =
                    JsonSerializer.Deserialize<RevisionCamionJornadaFiltro>(
                        json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                    ) ?? new RevisionCamionJornadaFiltro();
            }

            var resultado = await _service.ObtenerRevisionCamionJornada(filtro);

            return Ok(resultado);
        }

        private async Task<string> ListarChecklistBodegaCajas(Dictionary<string, object>? data)
        {
            var filtro = new ChecklistBodegaCajasFiltro();

            if (data != null && data.TryGetValue("data", out var rawData))
            {
                var json = JsonSerializer.Serialize(rawData);

                filtro =
                    JsonSerializer.Deserialize<ChecklistBodegaCajasFiltro>(
                        json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                    ) ?? new ChecklistBodegaCajasFiltro();
            }

            var resultado = await _service.ObtenerChecklistBodegaCajas(filtro);

            return Ok(resultado);
        }

        private async Task<string> ListarRevisionBodegaOficinas(Dictionary<string, object>? data)
        {
            var filtro = new RevisionBodegaOficinasFiltro();

            if (data != null && data.TryGetValue("data", out var rawData))
            {
                var json = JsonSerializer.Serialize(rawData);

                filtro =
                    JsonSerializer.Deserialize<RevisionBodegaOficinasFiltro>(
                        json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                    ) ?? new RevisionBodegaOficinasFiltro();
            }

            var resultado = await _service.ObtenerRevisionBodegaOficinas(filtro);

            return Ok(resultado);
        }

        private async Task<string> ObtenerDetalleInspeccionVehicular(
            Dictionary<string, object>? data
        )
        {
            int inspeccionId = 0;

            if (data != null && data.TryGetValue("data", out var rawData))
            {
                var json = JsonSerializer.Serialize(rawData);

                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                if (root.TryGetProperty("inspeccionId", out var idProp))
                {
                    inspeccionId = idProp.GetInt32();
                }
            }

            if (inspeccionId <= 0)
            {
                return Error("ID de inspección inválido");
            }

            var resultado = await _service.ObtenerDetalleInspeccionVehicular(inspeccionId);

            return Ok(resultado);
        }
        private async Task<string> ObtenerDetalleChecklistBodegaCajas(
    Dictionary<string, object>? data
)
{
    int revisionId = 0;

    if (data != null && data.TryGetValue("data", out var rawData))
    {
        var json = JsonSerializer.Serialize(rawData);

        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        if (root.TryGetProperty("revisionId", out var idProp))
        {
            revisionId = idProp.GetInt32();
        }
    }

    if (revisionId <= 0)
    {
        return Error("ID de revisión inválido");
    }

    var resultado =
        await _service.ObtenerDetalleChecklistBodegaCajas(revisionId);

    return Ok(resultado);
}

private async Task<string> ObtenerDetalleRevisionBodegaOficinas(
    Dictionary<string, object>? data
)
{
    int revisionId = 0;

    if (data != null && data.TryGetValue("data", out var rawData))
    {
        var json = JsonSerializer.Serialize(rawData);

        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        if (root.TryGetProperty("revisionId", out var idProp))
        {
            revisionId = idProp.GetInt32();
        }
    }

    if (revisionId <= 0)
    {
        return Error("ID de revisión inválido");
    }

    var resultado =
        await _service.ObtenerDetalleRevisionBodegaOficinas(revisionId);

    return Ok(resultado);
}

        private string AbrirPdf(Dictionary<string, object>? data)
        {
            try
            {
                string url = "";

                if (data != null && data.TryGetValue("data", out var rawData))
                {
                    var json = JsonSerializer.Serialize(rawData);

                    using var doc = JsonDocument.Parse(json);
                    var root = doc.RootElement;

                    if (root.TryGetProperty("url", out var urlProp))
                    {
                        url = urlProp.GetString() ?? "";
                    }
                }

                if (string.IsNullOrWhiteSpace(url))
                {
                    return Error("URL de PDF inválida");
                }

                Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true });

                return Ok(new { abierto = true, url });
            }
            catch (Exception ex)
            {
                return Error("No se pudo abrir el PDF: " + ex.Message);
            }
        }

        private string GuardarAbrirExcel(Dictionary<string, object>? data)
        {
            try
            {
                string fileName = "";
                string base64 = "";

                if (data != null && data.TryGetValue("data", out var rawData))
                {
                    var json = JsonSerializer.Serialize(rawData);

                    using var doc = JsonDocument.Parse(json);
                    var root = doc.RootElement;

                    if (root.TryGetProperty("fileName", out var fileNameProp))
                        fileName = fileNameProp.GetString() ?? "";

                    if (root.TryGetProperty("base64", out var base64Prop))
                        base64 = base64Prop.GetString() ?? "";
                }

                if (string.IsNullOrWhiteSpace(fileName))
                    return Error("Nombre de archivo Excel inválido");

                if (string.IsNullOrWhiteSpace(base64))
                    return Error("Contenido Excel inválido");

                var downloadsPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                    "Downloads"
                );

                if (!Directory.Exists(downloadsPath))
                {
                    downloadsPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                }

                var safeFileName = fileName.Replace("/", "-").Replace("\\", "-").Replace(":", "-");

                var fullPath = Path.Combine(downloadsPath, safeFileName);

                var bytes = Convert.FromBase64String(base64);
                File.WriteAllBytes(fullPath, bytes);

                Process.Start(new ProcessStartInfo { FileName = fullPath, UseShellExecute = true });

                return Ok(new { guardado = true, path = fullPath });
            }
            catch (Exception ex)
            {
                return Error("No se pudo guardar/abrir el Excel: " + ex.Message);
            }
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
    }
}
