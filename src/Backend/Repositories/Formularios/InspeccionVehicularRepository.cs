using LogisticControlCenter.Modules.Formularios;
using LogisticControlCenter.Services;
using MySqlConnector;

namespace LogisticControlCenter.Repositories.Formularios
{
    public class InspeccionVehicularRepository
    {
        private readonly DbService _db;

        public InspeccionVehicularRepository(DbService db)
        {
            _db = db;
        }

        // =========================================
        // LISTADO INSPECCIONES
        // =========================================
        public async Task<List<InspeccionVehicularResumen>> ObtenerInspecciones(
            InspeccionVehicularFiltro filtro
        )
        {
            var lista = new List<InspeccionVehicularResumen>();

            using var conn = _db.GetBinsConnection();

            await conn.OpenAsync();

            var sql =
                @"
                SELECT
                    i.id,
                    i.conductor,
                    i.patente,
                    i.fecha_inspeccion,
                    i.responsable,
                    i.firma_path,
                    i.pdf_path,
                    i.estado,
                    i.creado_en,
                    i.actualizado_en,

                    COUNT(d.id) AS total_items,

                    SUM(
                        CASE
                            WHEN d.cumple = 'C' THEN 1
                            ELSE 0
                        END
                    ) AS total_cumple,

                    SUM(
                        CASE
                            WHEN d.cumple = 'NC' THEN 1
                            ELSE 0
                        END
                    ) AS total_no_cumple

                FROM formularios_inspeccion_vehiculos i

                LEFT JOIN formularios_inspeccion_vehiculos_detalle d
                    ON d.inspeccion_id = i.id

                WHERE 1 = 1
            ";

            var cmd = new MySqlCommand();
            cmd.Connection = conn;

            // =========================================
            // FILTRO FECHA DESDE
            // =========================================
            if (!string.IsNullOrWhiteSpace(filtro.FechaDesde))
            {
                sql += " AND i.fecha_inspeccion >= @fechaDesde ";
                cmd.Parameters.AddWithValue("@fechaDesde", filtro.FechaDesde);
            }

            // =========================================
            // FILTRO FECHA HASTA
            // =========================================
            if (!string.IsNullOrWhiteSpace(filtro.FechaHasta))
            {
                sql += " AND i.fecha_inspeccion <= @fechaHasta ";
                cmd.Parameters.AddWithValue("@fechaHasta", filtro.FechaHasta);
            }

            // =========================================
            // FILTRO PATENTE
            // =========================================
            if (!string.IsNullOrWhiteSpace(filtro.Patente))
            {
                sql += " AND i.patente LIKE @patente ";
                cmd.Parameters.AddWithValue("@patente", $"%{filtro.Patente}%");
            }

            // =========================================
            // FILTRO CONDUCTOR
            // =========================================
            if (!string.IsNullOrWhiteSpace(filtro.Conductor))
            {
                sql += " AND i.conductor LIKE @conductor ";
                cmd.Parameters.AddWithValue("@conductor", $"%{filtro.Conductor}%");
            }

            // =========================================
            // FILTRO ESTADO
            // =========================================
            if (!string.IsNullOrWhiteSpace(filtro.Estado))
            {
                sql += " AND i.estado = @estado ";
                cmd.Parameters.AddWithValue("@estado", filtro.Estado);
            }

            sql +=
                @"
                GROUP BY
                    i.id,
                    i.conductor,
                    i.patente,
                    i.fecha_inspeccion,
                    i.responsable,
                    i.firma_path,
                    i.pdf_path,
                    i.estado,
                    i.creado_en,
                    i.actualizado_en

                ORDER BY i.fecha_inspeccion DESC
                LIMIT 300
            ";

            cmd.CommandText = sql;

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(
                    new InspeccionVehicularResumen
                    {
                        Id = Convert.ToInt32(reader["id"]),

                        Conductor = reader["conductor"]?.ToString() ?? "",

                        Patente = reader["patente"]?.ToString() ?? "",

                        FechaInspeccion =
                            reader["fecha_inspeccion"] == DBNull.Value
                                ? DateTime.MinValue
                                : Convert.ToDateTime(reader["fecha_inspeccion"]),

                        Responsable = reader["responsable"]?.ToString() ?? "",

                        FirmaPath = reader["firma_path"]?.ToString(),

                        PdfPath = reader["pdf_path"]?.ToString(),

                        Estado = reader["estado"]?.ToString() ?? "",

                        CreadoEn =
                            reader["creado_en"] == DBNull.Value
                                ? DateTime.MinValue
                                : Convert.ToDateTime(reader["creado_en"]),

                        ActualizadoEn =
                            reader["actualizado_en"] == DBNull.Value
                                ? null
                                : Convert.ToDateTime(reader["actualizado_en"]),

                        TotalItems = Convert.ToInt32(reader["total_items"]),

                        TotalCumple = Convert.ToInt32(reader["total_cumple"]),

                        TotalNoCumple = Convert.ToInt32(reader["total_no_cumple"]),
                    }
                );
            }

            return lista;
        }

        // =========================================
        // DETALLE INSPECCIÓN
        // =========================================
        public async Task<List<InspeccionVehicularDetalle>> ObtenerDetalle(int inspeccionId)
        {
            var lista = new List<InspeccionVehicularDetalle>();

            using var conn = _db.GetBinsConnection();

            await conn.OpenAsync();

            var sql =
                @"
                SELECT
                    id,
                    inspeccion_id,
                    item_numero,
                    descripcion,
                    cumple,
                    observacion,
                    creado_en

                FROM formularios_inspeccion_vehiculos_detalle

                WHERE inspeccion_id = @inspeccionId

                ORDER BY item_numero ASC
            ";

            using var cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@inspeccionId", inspeccionId);

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(
                    new InspeccionVehicularDetalle
                    {
                        Id = Convert.ToInt32(reader["id"]),

                        InspeccionId = Convert.ToInt32(reader["inspeccion_id"]),

                        ItemNumero = Convert.ToInt32(reader["item_numero"]),

                        Descripcion = reader["descripcion"]?.ToString() ?? "",

                        Cumple = reader["cumple"]?.ToString() ?? "",

                        Observacion = reader["observacion"]?.ToString(),

                        CreadoEn =
                            reader["creado_en"] == DBNull.Value
                                ? DateTime.MinValue
                                : Convert.ToDateTime(reader["creado_en"]),
                    }
                );
            }

            return lista;
        }
    }
}
