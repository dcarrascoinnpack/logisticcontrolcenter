using LogisticControlCenter.Repositories.Formularios;

namespace LogisticControlCenter.Modules.Formularios
{
    public class FormulariosService
    {
        private readonly InspeccionVehicularRepository _inspeccionRepo;
        private readonly RevisionCamionJornadaRepository _revisionCamionRepo;
        private readonly ChecklistBodegaCajasRepository _checklistBodegaRepo;
        private readonly RevisionBodegaOficinasRepository _revisionBodegaRepo;

        public FormulariosService(
            InspeccionVehicularRepository inspeccionRepo,
            RevisionCamionJornadaRepository revisionCamionRepo,
            ChecklistBodegaCajasRepository checklistBodegaRepo,
            RevisionBodegaOficinasRepository revisionBodegaRepo
        )
        {
            _inspeccionRepo = inspeccionRepo;
            _revisionCamionRepo = revisionCamionRepo;
            _checklistBodegaRepo = checklistBodegaRepo;
            _revisionBodegaRepo = revisionBodegaRepo;
        }

        // =========================================
        // INSPECCIONES VEHICULARES - LISTADO
        // =========================================
        public async Task<List<InspeccionVehicularResumen>>
            ObtenerInspeccionesVehiculares(
                InspeccionVehicularFiltro filtro
            )
        {
            return await _inspeccionRepo.ObtenerInspecciones(filtro);
        }

        // =========================================
        // INSPECCIONES VEHICULARES - DETALLE
        // =========================================
        public async Task<List<InspeccionVehicularDetalle>>
            ObtenerDetalleInspeccionVehicular(
                int inspeccionId
            )
        {
            return await _inspeccionRepo.ObtenerDetalle(inspeccionId);
        }

        // =========================================
        // REVISION CAMION JORNADA
        // =========================================
        public async Task<List<RevisionCamionJornadaResumen>>
            ObtenerRevisionCamionJornada(
                RevisionCamionJornadaFiltro filtro
            )
        {
            return await _revisionCamionRepo.ObtenerRevisiones(filtro);
        }

        // =========================================
        // CHECKLIST BODEGA CAJAS
        // =========================================
        public async Task<List<ChecklistBodegaCajasResumen>>
            ObtenerChecklistBodegaCajas(
                ChecklistBodegaCajasFiltro filtro
            )
        {
            return await _checklistBodegaRepo
                .ObtenerRegistros(filtro);
        }

        // =========================================
        // REVISION BODEGA OFICINAS
        // =========================================
        public async Task<List<RevisionBodegaOficinasResumen>>
            ObtenerRevisionBodegaOficinas(
                RevisionBodegaOficinasFiltro filtro
            )
        {
            return await _revisionBodegaRepo
                .ObtenerRegistros(filtro);
        }
                // =========================================
        // CHECKLIST BODEGA CAJAS - DETALLE
        // =========================================
        public async Task<List<ChecklistBodegaCajasDetalle>>
            ObtenerDetalleChecklistBodegaCajas(int revisionId)
        {
            return await _checklistBodegaRepo.ObtenerDetalle(revisionId);
        }

        // =========================================
        // REVISION BODEGA OFICINAS - DETALLE
        // =========================================
        public async Task<List<RevisionBodegaOficinasDetalle>>
            ObtenerDetalleRevisionBodegaOficinas(int revisionId)
        {
            return await _revisionBodegaRepo.ObtenerDetalle(revisionId);
        }
    }
}
