using LogisticControlCenter.Modules.Formularios;
using LogisticControlCenter.Services;
using MySqlConnector;

namespace LogisticControlCenter.Repositories.Formularios
{
    public class RevisionBodegaOficinasRepository
    {
        private readonly DbService _db;

        public RevisionBodegaOficinasRepository(DbService db)
        {
            _db = db;
        }

        public async Task<List<RevisionBodegaOficinasResumen>>
            ObtenerRegistros(RevisionBodegaOficinasFiltro filtro)
        {
            var lista = new List<RevisionBodegaOficinasResumen>();

            using var conn = _db.GetBinsConnection();

            await conn.OpenAsync();

            var sql =
            @"
            SELECT
                r.id,
                r.revisado_por,
                r.observaciones_pasillos,
                r.observaciones_bodega,
                r.observaciones_oficinas,
                r.observaciones_exterior,
                r.enviar_ticket_sg,
                r.pdf_path,
                r.creado_en,

                COUNT(d.id) AS total_items,

                SUM(
                    CASE
                        WHEN d.respuesta = 'NC'
                        THEN 1
                        ELSE 0
                    END
                ) AS total_nc

            FROM formularios_revision_bodega_oficinas r

            LEFT JOIN
                formularios_revision_bodega_oficinas_detalle d
                    ON d.revision_id = r.id

            WHERE 1 = 1
            ";

            using var cmd = new MySqlCommand();

            cmd.Connection = conn;

            if (!string.IsNullOrWhiteSpace(filtro.FechaDesde))
            {
                sql += " AND DATE(r.creado_en) >= @fechaDesde ";
                cmd.Parameters.AddWithValue("@fechaDesde", filtro.FechaDesde);
            }

            if (!string.IsNullOrWhiteSpace(filtro.FechaHasta))
            {
                sql += " AND DATE(r.creado_en) <= @fechaHasta ";
                cmd.Parameters.AddWithValue("@fechaHasta", filtro.FechaHasta);
            }

            if (!string.IsNullOrWhiteSpace(filtro.Responsable))
            {
                sql += " AND r.revisado_por LIKE @responsable ";
                cmd.Parameters.AddWithValue("@responsable", $"%{filtro.Responsable}%");
            }

            sql +=
            @"
            GROUP BY
                r.id,
                r.revisado_por,
                r.observaciones_pasillos,
                r.observaciones_bodega,
                r.observaciones_oficinas,
                r.observaciones_exterior,
                r.enviar_ticket_sg,
                r.pdf_path,
                r.creado_en

            ORDER BY r.creado_en DESC

            LIMIT 300
            ";

            cmd.CommandText = sql;

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(
                    new RevisionBodegaOficinasResumen
                    {
                        Id = Convert.ToInt32(reader["id"]),

                        RevisadoPor =
                            reader["revisado_por"]?.ToString() ?? "",

                        ObservacionesPasillos =
                            reader["observaciones_pasillos"]?.ToString() ?? "",

                        ObservacionesBodega =
                            reader["observaciones_bodega"]?.ToString() ?? "",

                        ObservacionesOficinas =
                            reader["observaciones_oficinas"]?.ToString() ?? "",

                        ObservacionesExterior =
                            reader["observaciones_exterior"]?.ToString() ?? "",

                        EnviarTicketSg =
                            Convert.ToBoolean(reader["enviar_ticket_sg"]),

                        PdfPath =
                            reader["pdf_path"]?.ToString(),

                        TotalItems =
                            reader["total_items"] == DBNull.Value
                                ? 0
                                : Convert.ToInt32(reader["total_items"]),

                        TotalNc =
                            reader["total_nc"] == DBNull.Value
                                ? 0
                                : Convert.ToInt32(reader["total_nc"]),

                        CreadoEn =
                            reader["creado_en"] == DBNull.Value
                                ? DateTime.MinValue
                                : Convert.ToDateTime(reader["creado_en"])
                    }
                );
            }

            return lista;
        }
                public async Task<List<RevisionBodegaOficinasDetalle>> ObtenerDetalle(
            int revisionId
        )
        {
            var lista = new List<RevisionBodegaOficinasDetalle>();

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
                respuesta,
                creado_en
            FROM formularios_revision_bodega_oficinas_detalle
            WHERE revision_id = @revisionId
            ORDER BY id ASC
            ";

            using var cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue(
                "@revisionId",
                revisionId
            );

            using var reader =
                await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(
                    new RevisionBodegaOficinasDetalle
                    {
                        Id =
                            Convert.ToInt32(reader["id"]),

                        RevisionId =
                            Convert.ToInt32(reader["revision_id"]),

                        Seccion =
                            reader["seccion"]?.ToString() ?? "",

                        Grupo =
                            reader["grupo"]?.ToString() ?? "",

                        Item =
                            reader["item"]?.ToString() ?? "",

                        Respuesta =
                            reader["respuesta"]?.ToString() ?? "",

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
    }
}
