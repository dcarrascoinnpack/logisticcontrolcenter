using LogisticControlCenter.Repositories.RechazosBobinas;
using LogisticControlCenter.Services;

namespace LogisticControlCenter.Modules.RechazosBobinas
{
    public class RechazosBobinasService
    {
        private readonly RechazosBobinasRepository _repository;

        public RechazosBobinasService(DbService db)
        {
            _repository = new RechazosBobinasRepository(db);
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
            if (page <= 0)
                page = 1;

            if (limit <= 0)
                limit = 20;

            if (limit > 100000)
                limit = 100000;

            return await _repository.ObtenerRechazos(
                page,
                limit,
                fechaDesde?.Trim() ?? "",
                fechaHasta?.Trim() ?? "",
                lote?.Trim() ?? "",
                operador?.Trim() ?? ""
            );
        }

        public async Task<RechazosBobinasKpiItem> ObtenerKpis()
        {
            return await _repository.ObtenerKpis();
        }
    }
}
