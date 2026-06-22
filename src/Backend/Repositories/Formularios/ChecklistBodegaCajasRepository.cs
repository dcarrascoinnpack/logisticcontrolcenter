using LogisticControlCenter.Modules.Formularios;
using LogisticControlCenter.Services;
using MySqlConnector;

namespace LogisticControlCenter.Repositories.Formularios
{
    public class ChecklistBodegaCajasRepository
    {
        private readonly DbService _db;

        public ChecklistBodegaCajasRepository(DbService db)
        {
            _db = db;
        }

        public async Task<List<ChecklistBodegaCajasResumen>>
            ObtenerRegistros(ChecklistBodegaCajasFiltro filtro)
        {
            var lista =
                new List<ChecklistBodegaCajasResumen>();

            using var conn =
                _db.GetBinsConnection();

            await conn.OpenAsync();

            var sql =
            @"
            SELECT
                c.id,
                c.revisado_por,
                c.estado_calles,
                c.observaciones,
                c.requiere_ticket_sg,
                c.pdf_path,
                c.creado_en,

                COUNT(d.id) AS total_items,

                SUM(
                    CASE
                        WHEN d.respuesta = 'NC'
                        THEN 1
                        ELSE 0
                    END
                ) AS total_nc

            FROM formularios_checklist_bodega_cajas c

            LEFT JOIN
                formularios_checklist_bodega_cajas_detalle d
                    ON d.revision_id = c.id

            WHERE 1 = 1
            ";

            using var cmd =
                new MySqlCommand();

            cmd.Connection = conn;

            if (!string.IsNullOrWhiteSpace(filtro.FechaDesde))
            {
                sql +=
                    " AND DATE(c.creado_en) >= @fechaDesde ";

                cmd.Parameters.AddWithValue(
                    "@fechaDesde",
                    filtro.FechaDesde
                );
            }

            if (!string.IsNullOrWhiteSpace(filtro.FechaHasta))
            {
                sql +=
                    " AND DATE(c.creado_en) <= @fechaHasta ";

                cmd.Parameters.AddWithValue(
                    "@fechaHasta",
                    filtro.FechaHasta
                );
            }

            if (!string.IsNullOrWhiteSpace(filtro.Responsable))
            {
                sql +=
                    " AND c.revisado_por LIKE @responsable ";

                cmd.Parameters.AddWithValue(
                    "@responsable",
                    $"%{filtro.Responsable}%"
                );
            }

            sql +=
            @"

            GROUP BY
                c.id,
                c.revisado_por,
                c.estado_calles,
                c.observaciones,
                c.requiere_ticket_sg,
                c.pdf_path,
                c.creado_en

            ORDER BY c.creado_en DESC

            LIMIT 300
            ";

            cmd.CommandText = sql;

            using var reader =
                await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(
                    new ChecklistBodegaCajasResumen
                    {
                        Id =
                            Convert.ToInt32(reader["id"]),

                        RevisadoPor =
                            reader["revisado_por"]?.ToString() ?? "",

                        EstadoCalles =
                            reader["estado_calles"]?.ToString() ?? "",

                        Observaciones =
                            reader["observaciones"]?.ToString() ?? "",

                        RequiereTicketSg =
                            Convert.ToBoolean(
                                reader["requiere_ticket_sg"]
                            ),

                        PdfPath =
                            reader["pdf_path"]?.ToString(),

                        TotalItems =
                            reader["total_items"] == DBNull.Value
                                ? 0
                                : Convert.ToInt32(
                                    reader["total_items"]
                                ),

                        TotalNc =
                            reader["total_nc"] == DBNull.Value
                                ? 0
                                : Convert.ToInt32(
                                    reader["total_nc"]
                                ),

                        CreadoEn =
                            reader["creado_en"] == DBNull.Value
                                ? DateTime.MinValue
                                : Convert.ToDateTime(
                                    reader["creado_en"]
                                )
                    }
                );
            }

            return lista;
        }

                public async Task<List<ChecklistBodegaCajasDetalle>> ObtenerDetalle(
            int revisionId
        )
        {
            var lista = new List<ChecklistBodegaCajasDetalle>();

            using var conn = _db.GetBinsConnection();

            await conn.OpenAsync();

            var sql =
            @"
            SELECT
                id,
                revision_id,
                seccion,
                grupo,
                item,
                ubicacion,
                respuesta,
                creado_en
            FROM formularios_checklist_bodega_cajas_detalle
            WHERE revision_id = @revisionId
            ORDER BY id ASC
            ";

            using var cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@revisionId", revisionId);

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(
                    new ChecklistBodegaCajasDetalle
                    {
                        Id = Convert.ToInt32(reader["id"]),

                        RevisionId =
                            Convert.ToInt32(reader["revision_id"]),

                        Seccion =
                            reader["seccion"]?.ToString() ?? "",

                        Grupo =
                            reader["grupo"]?.ToString() ?? "",

                        Item =
                            reader["item"]?.ToString() ?? "",

                        Ubicacion =
                            reader["ubicacion"]?.ToString() ?? "",

                        Respuesta =
                            reader["respuesta"]?.ToString() ?? "",

                        CreadoEn =
                            reader["creado_en"] == DBNull.Value
                                ? DateTime.MinValue
                                : Convert.ToDateTime(reader["creado_en"])
                    }
                );
            }

            return lista;
        }
    }
}
