class FormulariosController {

    constructor() {
        this.inspecciones = [];
        this.inspeccionSeleccionada = null;
        this.fpFechaDesde = null;
        this.fpFechaHasta = null;
    }

    init() {
        console.log("📋 FormulariosController init");

        this.inicializarCalendarios();
        this.bindEventos();
        this.buscar();
    }

    destroy() {
        console.log("🧹 FormulariosController destroy");
    }
    inicializarCalendarios() {
        if (typeof flatpickr === "undefined") {
            console.warn("flatpickr no disponible");
            return;
        }

        const localeEs = {
            firstDayOfWeek: 1,
            weekdays: {
                shorthand: ["Dom", "Lun", "Mar", "Mié", "Jue", "Vie", "Sáb"],
                longhand: ["Domingo", "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado"]
            },
            months: {
                shorthand: ["Ene", "Feb", "Mar", "Abr", "May", "Jun", "Jul", "Ago", "Sep", "Oct", "Nov", "Dic"],
                longhand: ["Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio", "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre"]
            }
        };

        this.fpFechaDesde = flatpickr("#filtroFechaDesde", {
            dateFormat: "Y-m-d",
            altInput: true,
            altFormat: "d-m-Y",
            allowInput: true,
            locale: localeEs
        });

        this.fpFechaHasta = flatpickr("#filtroFechaHasta", {
            dateFormat: "Y-m-d",
            altInput: true,
            altFormat: "d-m-Y",
            allowInput: true,
            locale: localeEs
        });
    }

    bindEventos() {

        document.getElementById("btnFormulariosBuscar")
            ?.addEventListener("click", () => this.buscar());

        document.getElementById("formularioSeleccionado")
            ?.addEventListener("change", () => {

                this.inspeccionSeleccionada = null;

                const detalleCard =
                    document.getElementById("detalleInspeccionCard");

                if (detalleCard) {
                    detalleCard.style.display = "none";
                }

                this.buscar();
            });

        document.getElementById("btnFormulariosLimpiar")
            ?.addEventListener("click", () => this.limpiarFiltros());

        document.getElementById("btnFormulariosExportar")
            ?.addEventListener("click", () => this.exportarExcel());

        document.getElementById("btnAbrirPdfDetalle")
            ?.addEventListener("click", () => this.abrirPdfSeleccionado());

        const modulo = document.querySelector(".formularios-module");

        if (modulo) {
            modulo.addEventListener("keydown", (e) => {
                if (e.key === "Enter") {
                    e.preventDefault();
                    this.buscar();
                }
            });
        }
    }

    async buscar() {
        try {
            const formulario =
                document.getElementById("formularioSeleccionado")?.value;

            const filtros = {
                fechaDesde: this.obtenerFechaIso(this.fpFechaDesde),
                fechaHasta: this.obtenerFechaIso(this.fpFechaHasta),
                patente: document.getElementById("filtroPatente")?.value || "",
                conductor: document.getElementById("filtroConductor")?.value || "",
                estado: document.getElementById("filtroEstado")?.value || ""
            };

            console.log("FILTROS ENVIADOS:", filtros);

            this.setLoadingTabla();

            let action = "";

            switch (formulario) {
                case "inspeccionesVehiculares":
                    action = "formularios.inspeccionesVehiculares.listar";
                    break;

                case "revisionCamionJornada":
                    action = "formularios.revisionCamionJornada.listar";
                    break;

                case "checklistBodegaCajas":
                    action = "formularios.checklistBodegaCajas.listar";
                    break;

                case "revisionBodegaOficinas":
                    action = "formularios.revisionBodegaOficinas.listar";
                    break;

                default:
                    throw new Error("Formulario no soportado");
            }

            const response = await window.PhotinoBridge.send({
                action,
                data: filtros
            });

            if (!response || !response.ok) {
                throw new Error(response?.error || "Error cargando inspecciones");
            }

            if (formulario === "inspeccionesVehiculares") {

                this.inspecciones = (response.data || []).map(x => ({
                    id: x.id ?? x.Id,
                    conductor: x.conductor ?? x.Conductor ?? "",
                    patente: x.patente ?? x.Patente ?? "",
                    fechaInspeccion:
                        x.creadoEn ??
                        x.CreadoEn ??
                        x.fechaInspeccion ??
                        x.FechaInspeccion, responsable: x.responsable ?? x.Responsable ?? "",
                    firmaPath: x.firmaPath ?? x.FirmaPath ?? "",
                    pdfPath: x.pdfPath ?? x.PdfPath ?? "",
                    estado: x.estado ?? x.Estado ?? "",
                    creadoEn: x.creadoEn ?? x.CreadoEn,
                    actualizadoEn: x.actualizadoEn ?? x.ActualizadoEn,
                    totalItems: x.totalItems ?? x.TotalItems ?? 0,
                    totalCumple: x.totalCumple ?? x.TotalCumple ?? 0,
                    totalNoCumple: x.totalNoCumple ?? x.TotalNoCumple ?? 0,
                    tieneNoCumple: x.tieneNoCumple ?? x.TieneNoCumple ?? false
                }));

            }
            else if (formulario === "revisionCamionJornada") {

                this.inspecciones = (response.data || []).map(x => ({
                    id: x.id ?? x.Id,
                    conductor: x.conductor ?? x.Conductor ?? "",
                    responsable: x.conductor ?? x.Conductor ?? "",
                    patente: x.patentes ?? x.Patentes ?? "",
                    fechaInspeccion: x.creadoEn ?? x.CreadoEn,
                    llavesPorteria: x.llavesPorteria ?? x.LlavesPorteria ?? "",
                    camionCerrado: x.camionCerrado ?? x.CamionCerrado ?? "",
                    comentario: x.comentario ?? x.Comentario ?? "",
                    pdfPath: x.pdfPath ?? x.PdfPath ?? ""
                }));

            }
            else if (formulario === "checklistBodegaCajas") {

                this.inspecciones = (response.data || []).map(x => ({
                    id: x.id ?? x.Id,
                    responsable: x.revisadoPor ?? x.RevisadoPor ?? "",
                    fechaInspeccion: x.creadoEn ?? x.CreadoEn,
                    estadoCalles: x.estadoCalles ?? x.EstadoCalles ?? "",
                    observaciones: x.observaciones ?? x.Observaciones ?? "",
                    requiereTicketSg: x.requiereTicketSg ?? x.RequiereTicketSg ?? false,
                    totalItems: x.totalItems ?? x.TotalItems ?? 0,
                    totalNoCumple: x.totalNc ?? x.TotalNc ?? 0,
                    pdfPath: x.pdfPath ?? x.PdfPath ?? ""
                }));

            }
            else if (formulario === "revisionBodegaOficinas") {

                this.inspecciones = (response.data || []).map(x => ({
                    id: x.id ?? x.Id,
                    responsable: x.revisadoPor ?? x.RevisadoPor ?? "",
                    fechaInspeccion: x.creadoEn ?? x.CreadoEn,
                    observacionesPasillos: x.observacionesPasillos ?? x.ObservacionesPasillos ?? "",
                    observacionesBodega: x.observacionesBodega ?? x.ObservacionesBodega ?? "",
                    observacionesOficinas: x.observacionesOficinas ?? x.ObservacionesOficinas ?? "",
                    observacionesExterior: x.observacionesExterior ?? x.ObservacionesExterior ?? "",
                    enviarTicketSg: x.enviarTicketSg ?? x.EnviarTicketSg ?? false,
                    totalItems: x.totalItems ?? x.TotalItems ?? 0,
                    totalNoCumple: x.totalNc ?? x.TotalNc ?? 0,
                    pdfPath: x.pdfPath ?? x.PdfPath ?? ""
                }));

            }

            // Ordenar por ID descendente (último registro arriba)
            this.inspecciones.sort((a, b) =>
                Number(b.id) - Number(a.id)
            );

            this.renderTabla();
            this.renderKpis();

        } catch (error) {
            console.error("❌ Error buscar formularios:", error);
            alert("Error cargando formularios: " + error.message);
            this.renderTablaVacia("Error cargando datos");
        }
    }

    async verDetalle(id) {
        try {
            const formulario = document.getElementById("formularioSeleccionado")?.value;
            const inspeccion = this.inspecciones.find(x => Number(x.id) === Number(id));

            if (!inspeccion) {
                alert("Registro no encontrado");
                return;
            }

            this.inspeccionSeleccionada = inspeccion;

            const card = document.getElementById("detalleInspeccionCard");
            if (card) card.style.display = "block";

            const titulo = document.getElementById("detalleInspeccionTitulo");
            if (titulo) {
                titulo.innerText = `ID ${inspeccion.id} · ${inspeccion.responsable || inspeccion.conductor || "-"} · ${this.formatearFecha(inspeccion.fechaInspeccion)}`;
            }

            this.setLoadingDetalle();

            let action = "";
            let data = {};

            if (formulario === "inspeccionesVehiculares") {
                action = "formularios.inspeccionesVehiculares.detalle";
                data = { inspeccionId: id };
            } else if (formulario === "checklistBodegaCajas") {
                action = "formularios.checklistBodegaCajas.detalle";
                data = { revisionId: id };
            } else if (formulario === "revisionBodegaOficinas") {
                action = "formularios.revisionBodegaOficinas.detalle";
                data = { revisionId: id };
            } else {
                throw new Error("Este formulario no tiene detalle disponible");
            }

            const response = await window.PhotinoBridge.send({
                action,
                data
            });

            if (!response || !response.ok) {
                throw new Error(response?.error || "Error cargando detalle");
            }

            const detalle = (response.data || []).map((x, index) => ({
                id: x.id ?? x.Id,
                itemNumero: x.itemNumero ?? x.ItemNumero ?? index + 1,
                descripcion:
                    x.descripcion ??
                    x.Descripcion ??
                    x.item ??
                    x.Item ??
                    "",
                cumple:
                    x.cumple ??
                    x.Cumple ??
                    x.respuesta ??
                    x.Respuesta ??
                    "",
                observacion:
                    x.observacion ??
                    x.Observacion ??
                    x.ubicacion ??
                    x.Ubicacion ??
                    "",
                seccion: x.seccion ?? x.Seccion ?? "",
                grupo: x.grupo ?? x.Grupo ?? ""
            }));

            this.renderDetalle(detalle);

        } catch (error) {
            console.error("❌ Error detalle formulario:", error);
            alert("Error cargando detalle: " + error.message);
            this.renderDetalle([]);
        }
    }


    renderTabla() {
        const tbody = document.getElementById("tbodyInspeccionesVehiculares");
        const info = document.getElementById("formulariosResultadoInfo");

        const formulario =
            document.getElementById("formularioSeleccionado")?.value;
        const thead =
            document.getElementById("formulariosTableHead");
        if (!tbody) return;

        if (!this.inspecciones.length) {
            this.renderTablaVacia("No se encontraron inspecciones");
            return;
        }

        if (formulario === "revisionCamionJornada") {

            if (thead) {
                thead.innerHTML = `
                    <tr>
                        <th>ID</th>
                        <th>Fecha</th>
                        <th>Patente</th>
                        <th>Conductor</th>
                        <th>Responsable</th>
                        <th>Llaves</th>
                        <th>Vehiculo Cerrado</th>
                        <th>Comentario</th>
                        <th>PDF</th>
                        <th>Acción</th>
                    </tr>
                `;
            }

            tbody.innerHTML = this.inspecciones.map(item => {

                const pdfDisponible =
                    item.pdfPath &&
                    item.pdfPath.trim() !== "";

                return `
                    <tr>
                        <td>${item.id}</td>

                        <td>
                            ${this.formatearFecha(item.fechaInspeccion)}
                        </td>

                        <td>
                            <strong>
                                ${this.escapeHtml(item.patente || "-")}
                            </strong>
                        </td>

                        <td>
                            ${this.escapeHtml(item.conductor || "-")}
                        </td>

                        <td>
                            ${this.escapeHtml(item.responsable || "-")}
                        </td>

                        <td>
                            ${this.escapeHtml(item.llavesPorteria || "-")}
                        </td>

                        <td>
                            ${this.escapeHtml(item.camionCerrado || "-")}
                        </td>

                        <td>
                            ${this.escapeHtml(item.comentario || "-")}
                        </td>

                        <td>
                            ${pdfDisponible ? "✅" : "—"}
                        </td>

                        <td>
                            ${pdfDisponible ? `
                                <button
                                    class="btn-secondary"
                                    style="padding:6px 10px;"
                                    onclick="window.formulariosController.abrirPdfPorId(${item.id})">
                                    PDF
                                </button>
                            ` : ""}
                        </td>
                    </tr>
                `;
            }).join("");

            if (info) {
                info.innerText =
                    `${this.inspecciones.length} revisión(es) cargada(s)`;
            }

            return;
        }
        if (formulario === "checklistBodegaCajas") {

            if (thead) {
                thead.innerHTML = `
                    <tr>
                        <th>ID</th>
                        <th>Fecha</th>
                        <th>Responsable</th>
                        <th>Estado Calles</th>
                        <th>Ítems</th>
                        <th>NC</th>
                        <th>Observaciones</th>
                        <th>Ticket SG</th>
                        <th>PDF</th>
                        <th>Acción</th>
                    </tr>
                `;
            }

            tbody.innerHTML = this.inspecciones.map(item => {
                const totalNC = Number(item.totalNoCumple || 0);
                const tieneNC = totalNC > 0;
                const pdfDisponible = item.pdfPath && item.pdfPath.trim() !== "";

                return `
                    <tr style="${tieneNC ? "background:#FEF2F2;" : ""}">
                        <td>${item.id}</td>
                        <td>${this.formatearFecha(item.fechaInspeccion)}</td>
                        <td>${this.escapeHtml(item.responsable || "-")}</td>
                        <td>${this.escapeHtml(item.estadoCalles || "-")}</td>
                        <td>${item.totalItems || 0}</td>
                        <td>
                            <span style="
                                padding:4px 8px;
                                border-radius:999px;
                                font-size:12px;
                                background:${tieneNC ? "#FEE2E2" : "#DCFCE7"};
                                color:${tieneNC ? "#991B1B" : "#166534"};
                                font-weight:700;">
                                ${totalNC}
                            </span>
                        </td>
                        <td>${this.escapeHtml(item.observaciones || "-")}</td>
                        <td>${item.requiereTicketSg ? "SI" : "NO"}</td>
                        <td>${pdfDisponible ? "✅" : "—"}</td>
                        <td>
    <button
        class="btn-primary"
        style="padding:6px 10px;"
        onclick="window.formulariosController.verDetalle(${item.id})">
        Ver
    </button>

    ${pdfDisponible ? `
        <button
            class="btn-secondary"
            style="padding:6px 10px;margin-left:4px;"
            onclick="window.formulariosController.abrirPdfPorId(${item.id})">
            PDF
        </button>
    ` : ""}
</td>
                    </tr>
                `;
            }).join("");

            if (info) {
                info.innerText = `${this.inspecciones.length} checklist(s) cargado(s)`;
            }

            return;
        }

        if (formulario === "revisionBodegaOficinas") {

            if (thead) {
                thead.innerHTML = `
                    <tr>
                        <th>ID</th>
                        <th>Fecha</th>
                        <th>Responsable</th>
                        <th>Ítems</th>
                        <th>NC</th>
                        <th>Obs. Pasillos</th>
                        <th>Obs. Bodega</th>
                        <th>Obs. Oficinas</th>
                        <th>Obs. Exterior</th>
                        <th>Ticket SG</th>
                        <th>PDF</th>
                        <th>Acción</th>
                    </tr>
                `;
            }

            tbody.innerHTML = this.inspecciones.map(item => {
                const totalNC = Number(item.totalNoCumple || 0);
                const tieneNC = totalNC > 0;
                const pdfDisponible = item.pdfPath && item.pdfPath.trim() !== "";

                return `
                    <tr style="${tieneNC ? "background:#FEF2F2;" : ""}">
                        <td>${item.id}</td>
                        <td>${this.formatearFecha(item.fechaInspeccion)}</td>
                        <td>${this.escapeHtml(item.responsable || "-")}</td>
                        <td>${item.totalItems || 0}</td>
                        <td>
                            <span style="
                                padding:4px 8px;
                                border-radius:999px;
                                font-size:12px;
                                background:${tieneNC ? "#FEE2E2" : "#DCFCE7"};
                                color:${tieneNC ? "#991B1B" : "#166534"};
                                font-weight:700;">
                                ${totalNC}
                            </span>
                        </td>
                        <td>${this.escapeHtml(item.observacionesPasillos || "-")}</td>
                        <td>${this.escapeHtml(item.observacionesBodega || "-")}</td>
                        <td>${this.escapeHtml(item.observacionesOficinas || "-")}</td>
                        <td>${this.escapeHtml(item.observacionesExterior || "-")}</td>
                        <td>${item.enviarTicketSg ? "SI" : "NO"}</td>
                        <td>${pdfDisponible ? "✅" : "—"}</td>
                        <td>
    <button
        class="btn-primary"
        style="padding:6px 10px;"
        onclick="window.formulariosController.verDetalle(${item.id})">
        Ver
    </button>

    ${pdfDisponible ? `
        <button
            class="btn-secondary"
            style="padding:6px 10px;margin-left:4px;"
            onclick="window.formulariosController.abrirPdfPorId(${item.id})">
            PDF
        </button>
    ` : ""}
</td>
                    </tr>
                `;
            }).join("");

            if (info) {
                info.innerText = `${this.inspecciones.length} revisión(es) cargada(s)`;
            }

            return;
        }
        if (thead) {
            thead.innerHTML = `
                <tr>
                    <th>ID</th>
                    <th>Fecha</th>
                    <th>Patente</th>
                    <th>Conductor</th>
                    <th>Responsable</th>
                    <th>Estado</th>
                    <th>Ítems</th>
                    <th>NC</th>
                    <th>PDF</th>
                    <th>Acción</th>
                </tr>
            `;
        }

        tbody.innerHTML = this.inspecciones.map(item => {

            const totalNC = Number(item.totalNoCumple || 0);
            const tieneNC = totalNC > 0;
            const pdfDisponible =
                item.pdfPath &&
                item.pdfPath.trim() !== "";

            return `
                <tr style="${tieneNC ? "background:#FEF2F2;" : ""}">
                    <td>${item.id}</td>

                    <td>
                        ${this.formatearFecha(item.fechaInspeccion)}
                    </td>

                    <td>
                        <strong>
                            ${this.escapeHtml(item.patente || "-")}
                        </strong>
                    </td>

                    <td>
                        ${this.escapeHtml(item.conductor || "-")}
                    </td>

                    <td>
                        ${this.escapeHtml(item.responsable || "-")}
                    </td>

                    <td>
                        <span style="
                            padding:4px 8px;
                            border-radius:999px;
                            font-size:12px;
                            background:#E0F2FE;
                            color:#075985;
                            font-weight:600;">
                            ${this.escapeHtml(item.estado || "-")}
                        </span>
                    </td>

                    <td>
                        ${item.totalItems || 0}
                    </td>

                    <td>
                        <span style="
                            padding:4px 8px;
                            border-radius:999px;
                            font-size:12px;
                            background:${tieneNC ? "#FEE2E2" : "#DCFCE7"};
                            color:${tieneNC ? "#991B1B" : "#166534"};
                            font-weight:700;">
                            ${totalNC}
                        </span>
                    </td>

                    <td>
                        ${pdfDisponible ? "✅" : "—"}
                    </td>

                    <td>
                        <button
                            class="btn-primary"
                            style="padding:6px 10px;"
                            onclick="window.formulariosController.verDetalle(${item.id})">
                            Ver
                        </button>

                        ${pdfDisponible ? `
                            <button
                                class="btn-secondary"
                                style="padding:6px 10px;margin-left:4px;"
                                onclick="window.formulariosController.abrirPdfPorId(${item.id})">
                                PDF
                            </button>
                        ` : ""}
                    </td>
                </tr>
            `;
        }).join("");
        if (info) {
            info.innerText = `${this.inspecciones.length} inspección(es) cargada(s)`;
        }
    }

    renderDetalle(detalle) {
        const tbody = document.getElementById("tbodyDetalleInspeccion");

        if (!tbody) return;

        if (!detalle.length) {
            tbody.innerHTML = `
                <tr>
                    <td colspan="4" style="text-align:center;color:#64748B;padding:20px;">
                        Sin detalle disponible
                    </td>
                </tr>
            `;
            return;
        }

        tbody.innerHTML = detalle.map(item => {
            const esNC = String(item.cumple || "").toUpperCase() === "NC";

            return `
                <tr style="${esNC ? "background:#FEF2F2;" : ""}">
                    <td><strong>${item.itemNumero}</strong></td>
                    <td>${this.escapeHtml(item.descripcion || "-")}</td>
                    <td>
                        <span style="
                            padding:4px 10px;
                            border-radius:999px;
                            font-size:12px;
                            background:${esNC ? "#FEE2E2" : "#DCFCE7"};
                            color:${esNC ? "#991B1B" : "#166534"};
                            font-weight:700;">
                            ${this.escapeHtml(item.cumple || "-")}
                        </span>
                    </td>
                    <td>${this.escapeHtml(item.observacion || "-")}</td>
                </tr>
            `;
        }).join("");
    }

    renderKpis() {
        const total = this.inspecciones.length;
        const conNC = this.inspecciones.filter(x => Number(x.totalNoCumple || 0) > 0).length;
        const sinNC = total - conNC;
        const pdf = this.inspecciones.filter(x => x.pdfPath && x.pdfPath.trim() !== "").length;

        this.setText("kpiTotalInspecciones", total);
        this.setText("kpiConNC", conNC);
        this.setText("kpiSinNC", sinNC);
        this.setText("kpiPdf", pdf);
    }

    limpiarFiltros() {
        try {
            if (this.fpFechaDesde) {
                this.fpFechaDesde.clear();
            } else {
                this.setValue("filtroFechaDesde", "");
            }

            if (this.fpFechaHasta) {
                this.fpFechaHasta.clear();
            } else {
                this.setValue("filtroFechaHasta", "");
            }

            this.setValue("filtroPatente", "");
            this.setValue("filtroConductor", "");
            this.setValue("filtroEstado", "");

            this.inspeccionSeleccionada = null;

            const detalleCard = document.getElementById("detalleInspeccionCard");
            if (detalleCard) {
                detalleCard.style.display = "none";
            }

            this.buscar();

        } catch (error) {
            console.error("❌ Error limpiando filtros:", error);
            alert("No se pudieron limpiar los filtros");
        }
    }

    abrirPdfSeleccionado() {
        if (!this.inspeccionSeleccionada) {
            alert("Selecciona una inspección primero");
            return;
        }

        this.abrirPdf(this.inspeccionSeleccionada.pdfPath);
    }

    abrirPdfPorId(id) {
        const inspeccion = this.inspecciones.find(x => Number(x.id) === Number(id));

        if (!inspeccion) {
            alert("Inspección no encontrada");
            return;
        }

        this.abrirPdf(inspeccion.pdfPath);
    }

    async abrirPdf(pdfPath) {
        if (!pdfPath || pdfPath.trim() === "") {
            alert("Esta inspección no tiene PDF asociado");
            return;
        }

        const baseUrlPdf = "https://solicitudes.faret.cl/app/formularios/";

        let url = pdfPath.trim();

        if (!url.startsWith("http://") && !url.startsWith("https://")) {
            url = baseUrlPdf + url.replace(/^\/+/, "");
        }

        console.log("ABRIENDO PDF POR C#:", url);

        const response = await window.PhotinoBridge.send({
            action: "formularios.abrirPdf",
            data: {
                url: url
            }
        });

        if (!response || !response.ok) {
            alert(response?.error || "No se pudo abrir el PDF");
        }
    }

    async exportarExcel() {
        const btn = document.getElementById("btnFormulariosExportar");

        try {
            if (!this.inspecciones.length) {
                alert("No hay datos para exportar");
                return;
            }

            if (typeof XLSX === "undefined") {
                alert("Librería Excel no disponible");
                return;
            }

            if (btn) {
                btn.disabled = true;
                btn.innerText = "Exportando...";
            }

            const data = this.inspecciones.map(x => ({
                ID: x.id,
                Fecha: this.formatearFecha(x.fechaInspeccion),
                Patente: x.patente || "",
                Conductor: x.conductor || "",
                Responsable: x.responsable || "",
                Estado: x.estado || "",
                Items: x.totalItems || 0,
                Cumple: x.totalCumple || 0,
                NoCumple: x.totalNoCumple || 0,
                PdfPath: x.pdfPath || ""
            }));

            const ws = XLSX.utils.json_to_sheet(data);

            ws["!cols"] = [
                { wch: 8 },
                { wch: 14 },
                { wch: 16 },
                { wch: 24 },
                { wch: 24 },
                { wch: 14 },
                { wch: 10 },
                { wch: 10 },
                { wch: 12 },
                { wch: 60 }
            ];

            const wb = XLSX.utils.book_new();
            XLSX.utils.book_append_sheet(wb, ws, "Inspecciones");

            const arrayBuffer = XLSX.write(wb, {
                bookType: "xlsx",
                type: "array"
            });

            const base64 = this.arrayBufferToBase64(arrayBuffer);

            const fecha = new Date()
                .toISOString()
                .replaceAll(":", "-")
                .slice(0, 19);

            const fileName = `inspecciones_vehiculares_${fecha}.xlsx`;

            const response = await window.PhotinoBridge.send({
                action: "formularios.guardarAbrirExcel",
                data: {
                    fileName,
                    base64
                }
            });

            if (!response || !response.ok) {
                throw new Error(response?.error || "No se pudo exportar Excel");
            }

        } catch (error) {
            console.error("❌ Error exportando Excel:", error);
            alert("Error exportando Excel: " + error.message);
        } finally {
            if (btn) {
                btn.disabled = false;
                btn.innerText = "Exportar Excel";
            }
        }
    }
    arrayBufferToBase64(buffer) {
        let binary = "";
        const bytes = new Uint8Array(buffer);
        const chunkSize = 0x8000;

        for (let i = 0; i < bytes.length; i += chunkSize) {
            const chunk = bytes.subarray(i, i + chunkSize);
            binary += String.fromCharCode.apply(null, chunk);
        }

        return btoa(binary);
    }

    setLoadingTabla() {
        const tbody = document.getElementById("tbodyInspeccionesVehiculares");
        if (!tbody) return;

        tbody.innerHTML = `
            <tr>
                <td colspan="10" style="text-align:center;color:#64748B;padding:20px;">
                    Cargando inspecciones...
                </td>
            </tr>
        `;
    }

    setLoadingDetalle() {
        const tbody = document.getElementById("tbodyDetalleInspeccion");
        if (!tbody) return;

        tbody.innerHTML = `
            <tr>
                <td colspan="4" style="text-align:center;color:#64748B;padding:20px;">
                    Cargando detalle...
                </td>
            </tr>
        `;
    }

    renderTablaVacia(mensaje) {
        const tbody = document.getElementById("tbodyInspeccionesVehiculares");
        const info = document.getElementById("formulariosResultadoInfo");

        if (tbody) {
            tbody.innerHTML = `
                <tr>
                    <td colspan="10" style="text-align:center;color:#64748B;padding:20px;">
                        ${this.escapeHtml(mensaje)}
                    </td>
                </tr>
            `;
        }

        if (info) {
            info.innerText = mensaje;
        }

        this.inspecciones = [];
        this.renderKpis();
    }

    setText(id, value) {
        const el = document.getElementById(id);
        if (el) el.innerText = value;
    }

    setValue(id, value) {
        const el = document.getElementById(id);
        if (el) el.value = value;
    }

    obtenerFechaIso(instance) {
        if (!instance || !instance.selectedDates || !instance.selectedDates.length) {
            return "";
        }

        return instance.formatDate(instance.selectedDates[0], "Y-m-d");
    }

    formatearFecha(value) {
        if (!value) return "-";

        const texto = String(value).trim();

        // Soporta formatos tipo:
        // 2026-06-12
        // 2026-06-12 14:35:20
        // 2026-06-12T14:35:20
        const fecha = texto.substring(0, 10);
        const hora = texto.length >= 16
            ? texto.substring(11, 16)
            : "";

        const partes = fecha.split("-");

        if (partes.length !== 3) {
            return texto;
        }

        const fechaFormateada = `${partes[2]}-${partes[1]}-${partes[0]}`;

        return hora
            ? `${fechaFormateada} ${hora}`
            : fechaFormateada;
    }

    escapeHtml(value) {
        return String(value)
            .replaceAll("&", "&amp;")
            .replaceAll("<", "&lt;")
            .replaceAll(">", "&gt;")
            .replaceAll('"', "&quot;")
            .replaceAll("'", "&#039;");
    }
}

window.FormulariosController = FormulariosController;
window.formulariosController = null;

const originalInit = FormulariosController.prototype.init;

FormulariosController.prototype.init = function () {
    window.formulariosController = this;
    originalInit.call(this);
};
