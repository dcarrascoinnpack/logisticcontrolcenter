using LogisticControlCenter.Modules.RechazosBobinas;
using LogisticControlCenter.Services;
using MySqlConnector;

namespace LogisticControlCenter.Repositories.RechazosBobinas
{
    public class RechazosBobinasRepository
    {
        private readonly DbService _db;

        public RechazosBobinasRepository(DbService db)
        {
            _db = db;
        }

        public async Task<RechazosBobinasPagedResult> ObtenerRechazos(
            int page,
            int limit,
            string fechaDesde,
            string fechaHasta,
            string lote,
            string operador
        )
        {
            var result = new RechazosBobinasPagedResult();

            using var conn = _db.GetConsumoPapelConnection();
            await conn.OpenAsync();

            var where = new List<string>();
            var parameters = new List<MySqlParameter>();

            if (!string.IsNullOrEmpty(fechaDesde))
            {
                where.Add("fecha_registro >= @fechaDesde");
                parameters.Add(new MySqlParameter("@fechaDesde", fechaDesde));
            }

            if (!string.IsNullOrEmpty(fechaHasta))
            {
                where.Add("fecha_registro < @hasta");
                parameters.Add(new MySqlParameter("@hasta", DateTime.Parse(fechaHasta).AddDays(1)));
            }

            if (!string.IsNullOrEmpty(lote))
            {
                where.Add("lote LIKE @lote");
                parameters.Add(new MySqlParameter("@lote", $"%{lote}%"));
            }

            if (!string.IsNullOrEmpty(operador))
            {
                where.Add("operador LIKE @operador");
                parameters.Add(new MySqlParameter("@operador", $"%{operador}%"));
            }

            string whereSql = where.Count > 0 ? "WHERE " + string.Join(" AND ", where) : "";

            int offset = (page - 1) * limit;

            string sql =
                $@"
                SELECT
                    id,
                    fecha_registro,
                    lote,
                    item_code,
                    item_name,
                    uom,
                    quantity,
                    ubicacion_bin,
operador,
maquina,
motivo_rechazo
                FROM rechazos_bobinas
                {whereSql}
                ORDER BY id DESC
                LIMIT @limit OFFSET @offset;
            ";

            using var cmd = new MySqlCommand(sql, conn);

            foreach (var p in parameters)
                cmd.Parameters.Add(p);

            cmd.Parameters.AddWithValue("@limit", limit);
            cmd.Parameters.AddWithValue("@offset", offset);

            using var reader = await cmd.ExecuteReaderAsync();

            var items = new List<RechazoBobinaItem>();

            while (await reader.ReadAsync())
            {
                items.Add(
                    new RechazoBobinaItem
                    {
                        Id = reader["id"] != DBNull.Value ? Convert.ToInt32(reader["id"]) : 0,
                        FechaRegistro =
                            reader["fecha_registro"] != DBNull.Value
                                ? Convert.ToDateTime(reader["fecha_registro"])
                                : DateTime.MinValue,
                        Lote = reader["lote"]?.ToString() ?? "",
                        ItemCode = reader["item_code"]?.ToString() ?? "",
                        ItemName = reader["item_name"]?.ToString() ?? "",
                        Uom = reader["uom"]?.ToString() ?? "",
                        Quantity =
                            reader["quantity"] != DBNull.Value
                                ? Convert.ToDecimal(reader["quantity"])
                                : 0,
                        UbicacionBin = reader["ubicacion_bin"]?.ToString() ?? "",
                        Operador = reader["operador"]?.ToString() ?? "",
                        Maquina = reader["maquina"]?.ToString() ?? "",
                        MotivoRechazo = reader["motivo_rechazo"]?.ToString() ?? "",
                    }
                );
            }

            await reader.CloseAsync();

            string countSql = $@"SELECT COUNT(*) FROM rechazos_bobinas {whereSql};";

            using var countCmd = new MySqlCommand(countSql, conn);

            foreach (var p in parameters)
                countCmd.Parameters.Add(new MySqlParameter(p.ParameterName, p.Value));

            var total = Convert.ToInt32(await countCmd.ExecuteScalarAsync());

            result.Items = items;
            result.Total = total;
            result.Pages = (int)Math.Ceiling((double)total / limit);

            return result;
        }

        public async Task<RechazosBobinasKpiItem> ObtenerKpis()
        {
            using var conn = _db.GetConsumoPapelConnection();
            await conn.OpenAsync();

            var kpi = new RechazosBobinasKpiItem();

            string sql =
                @"
                SELECT
                    SUM(
                        CASE
                            WHEN fecha_registro >= CURDATE()
                             AND fecha_registro < CURDATE() + INTERVAL 1 DAY
                            THEN 1
                            ELSE 0
                        END
                    ) AS rechazosHoy,
                    COUNT(*) AS totalRechazos
                FROM rechazos_bobinas;
            ";

            using var cmd = new MySqlCommand(sql, conn);
            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                kpi.RechazosHoy =
                    reader["rechazosHoy"] != DBNull.Value
                        ? Convert.ToInt32(reader["rechazosHoy"])
                        : 0;

                kpi.TotalRechazos =
                    reader["totalRechazos"] != DBNull.Value
                        ? Convert.ToInt32(reader["totalRechazos"])
                        : 0;
            }

            await reader.CloseAsync();

            string lastSql =
                @"
    SELECT lote, operador
    FROM rechazos_bobinas
    ORDER BY id DESC
    LIMIT 1;
";

            using var lastCmd = new MySqlCommand(lastSql, conn);
            using var lastReader = await lastCmd.ExecuteReaderAsync();

            if (await lastReader.ReadAsync())
            {
                kpi.UltimoLote = lastReader["lote"]?.ToString() ?? "";
                kpi.UltimoOperador = lastReader["operador"]?.ToString() ?? "";
            }

            return kpi;
        }
    }
}
