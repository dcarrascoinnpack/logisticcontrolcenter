using LogisticControlCenter.Modules.Formularios;
using LogisticControlCenter.Services;
using MySqlConnector;

namespace LogisticControlCenter.Repositories.Formularios
{
    public class RevisionCamionJornadaRepository
    {
        private readonly DbService _db;

        public RevisionCamionJornadaRepository(DbService db)
        {
            _db = db;
        }

        public async Task<List<RevisionCamionJornadaResumen>> ObtenerRevisiones(
            RevisionCamionJornadaFiltro filtro
        )
        {
            var lista = new List<RevisionCamionJornadaResumen>();

            using var conn = _db.GetBinsConnection();

            await conn.OpenAsync();

            var sql =
                @"
                SELECT
                    id,
                    conductor,
                    patentes,
                    llaves_porteria,
                    camion_cerrado,
                    comentario,
                    creado_en,
                    pdf_path
                FROM formularios_revision_camion_jornada
                WHERE 1 = 1
            ";

            var cmd = new MySqlCommand();
            cmd.Connection = conn;

            if (!string.IsNullOrWhiteSpace(filtro.FechaDesde))
            {
                sql += " AND DATE(creado_en) >= @fechaDesde ";
                cmd.Parameters.AddWithValue("@fechaDesde", filtro.FechaDesde);
            }

            if (!string.IsNullOrWhiteSpace(filtro.FechaHasta))
            {
                sql += " AND DATE(creado_en) <= @fechaHasta ";
                cmd.Parameters.AddWithValue("@fechaHasta", filtro.FechaHasta);
            }

            if (!string.IsNullOrWhiteSpace(filtro.Patente))
            {
                sql += " AND patentes LIKE @patente ";
                cmd.Parameters.AddWithValue("@patente", $"%{filtro.Patente}%");
            }

            if (!string.IsNullOrWhiteSpace(filtro.Conductor))
            {
                sql += " AND conductor LIKE @conductor ";
                cmd.Parameters.AddWithValue("@conductor", $"%{filtro.Conductor}%");
            }

            sql +=
                @"
                ORDER BY creado_en DESC
                LIMIT 300
            ";

            cmd.CommandText = sql;

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(
                    new RevisionCamionJornadaResumen
                    {
                        Id = Convert.ToInt32(reader["id"]),
                        Conductor = reader["conductor"]?.ToString() ?? "",
                        Patentes = reader["patentes"]?.ToString() ?? "",
                        LlavesPorteria = reader["llaves_porteria"]?.ToString() ?? "",
                        CamionCerrado = reader["camion_cerrado"]?.ToString() ?? "",
                        Comentario = reader["comentario"]?.ToString() ?? "",
                        PdfPath = reader["pdf_path"]?.ToString(),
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
