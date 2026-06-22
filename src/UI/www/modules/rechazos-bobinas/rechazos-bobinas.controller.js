if (!window.RechazosBobinasController) {

    class RechazosBobinasController {

        constructor() {
            this.paginaActual = 1
            this.registrosPorPagina = 20
            this.rechazos = []
            this.cargando = false
            this.exportando = false
            this.autoRefreshTimer = null
            this._eventsBound = false
            this._clickHandler = null
        }

        async init() {
            this.bindEvents()
            this.iniciarCalendarios()

            await this.cargarRechazos()
            await this.cargarKpis()

            this.iniciarAutoRefresh()
        }

        bindEvents() {
            if (this._eventsBound) return
            this._eventsBound = true

            this._clickHandler = async (e) => {
                if (e.target.id === "btnFiltrar") {
                    this.aplicarFiltros()
                }

                if (e.target.id === "btnLimpiar") {
                    this.limpiarFiltros()
                }

                if (e.target.id === "btnExportar") {
                    this.exportarExcel()
                }

                if (e.target.id === "btnActualizar") {
                    await this.cargarRechazos()
                    await this.cargarKpis()
                }
            }

            document.addEventListener("click", this._clickHandler)
        }

        async cargarRechazos() {
            if (this.cargando) return

            this.cargando = true
            this.setLoading(true)
            this.ocultarSinDatos()

            try {
                const response = await window.PhotinoBridge.send({
                    action: "rechazos.obtenerRechazos",
                    data: {
                        page: this.paginaActual,
                        limit: this.registrosPorPagina,
                        fechaDesde: this.getValue("filtroFechaDesde"),
                        fechaHasta: this.getValue("filtroFechaHasta"),
                        lote: this.getValue("filtroLote"),
                        operador: this.getValue("filtroOperador")
                    }
                })

                if (!response || response.ok === false) {
                    throw new Error(response?.error || "Error backend")
                }

                const payload = response.data || {}
                const items = Array.isArray(payload.items) ? payload.items : []

                console.log("📦 Rechazos recibidos:", items)

                this.rechazos = items
                this.renderTabla(items)
                this.renderPaginacion(payload.pages || 1)

            } catch (err) {
                console.error("❌ cargarRechazos:", err)
                this.renderError(err.message || "Error cargando rechazos")
            } finally {
                this.cargando = false
                this.setLoading(false)
            }
        }

        async cargarKpis() {
            try {
                const response = await window.PhotinoBridge.send({
                    action: "rechazos.obtenerKpis"
                })

                if (!response || response.ok === false) return

                const d = response.data || {}

                this.setText("kpiRechazosHoy", Number(d.rechazosHoy || d.RechazosHoy || 0))
                this.setText("kpiTotalRechazos", Number(d.totalRechazos || d.TotalRechazos || 0))
                this.setText("kpiUltimoLote", d.ultimoLote || d.UltimoLote || "--")
                this.setText("kpiUltimoOperador", d.ultimoOperador || d.UltimoOperador || "--")

            } catch (err) {
                console.error("❌ cargarKpis rechazos:", err)
            }
        }

        renderTabla(data) {
            const tbody = document.getElementById("tablaRechazos")
            const sinDatos = document.getElementById("sinDatos")

            if (!tbody) return

            tbody.innerHTML = ""

            if (!Array.isArray(data) || data.length === 0) {
                tbody.innerHTML = `
                    <tr>
                        <td colspan="11" class="loading">Sin registros</td>
                    </tr>
                `

                if (sinDatos) sinDatos.style.display = "block"
                return
            }

            if (sinDatos) sinDatos.style.display = "none"

            data.forEach(row => {
                const id = this.pick(row, "id", "Id")
                const fechaRegistro = this.pick(row, "fechaRegistro", "FechaRegistro")
                const lote = this.pick(row, "lote", "Lote")
                const itemCode = this.pick(row, "itemCode", "ItemCode")
                const itemName = this.pick(row, "itemName", "ItemName")
                const uom = this.pick(row, "uom", "Uom")
                const quantity = this.pick(row, "quantity", "Quantity")
                const ubicacionBin = this.pick(row, "ubicacionBin", "UbicacionBin")
                const operador = this.pick(row, "operador", "Operador")
                const maquina = this.pick(row, "maquina", "Maquina")
                const motivoRechazo = this.pick(row, "motivoRechazo", "MotivoRechazo")

                const tr = document.createElement("tr")

                tr.innerHTML = `
                    <td>${this.escapeHtml(id)}</td>
                    <td>${this.escapeHtml(this.formatearFecha(fechaRegistro))}</td>
                    <td><span class="badge-danger">${this.escapeHtml(lote)}</span></td>
                    <td>${this.escapeHtml(itemCode)}</td>
                    <td title="${this.escapeHtml(itemName)}">${this.escapeHtml(itemName)}</td>
                    <td>${this.escapeHtml(uom)}</td>
                    <td>${this.escapeHtml(this.formatearNumero(quantity))}</td>
                    <td>${this.escapeHtml(ubicacionBin)}</td>
                    <td>${this.escapeHtml(operador)}</td>
                    <td>${this.escapeHtml(maquina)}</td>
                    <td title="${this.escapeHtml(motivoRechazo)}">${this.escapeHtml(motivoRechazo)}</td>
                `

                tbody.appendChild(tr)
            })
        }

        renderPaginacion(total) {
            const container = document.getElementById("pagination")
            if (!container) return

            container.innerHTML = ""

            total = Number(total || 1)

            if (total <= 1) return

            const maxVisible = 5
            let start = Math.max(1, this.paginaActual - 2)
            let end = Math.min(total, start + maxVisible - 1)

            if (end - start < maxVisible - 1) {
                start = Math.max(1, end - maxVisible + 1)
            }

            if (this.paginaActual > 1) {
                const prev = document.createElement("button")
                prev.textContent = "←"
                prev.onclick = async () => {
                    if (this.cargando) return
                    this.paginaActual--
                    await this.cargarRechazos()
                }
                container.appendChild(prev)
            }

            if (start > 1) {
                const dots = document.createElement("span")
                dots.textContent = "..."
                container.appendChild(dots)
            }

            for (let i = start; i <= end; i++) {
                const btn = document.createElement("button")
                btn.textContent = i

                if (i === this.paginaActual) {
                    btn.classList.add("active")
                }

                btn.onclick = async () => {
                    if (this.cargando) return
                    this.paginaActual = i
                    await this.cargarRechazos()
                }

                container.appendChild(btn)
            }

            if (end < total) {
                const dots = document.createElement("span")
                dots.textContent = "..."
                container.appendChild(dots)
            }

            if (this.paginaActual < total) {
                const next = document.createElement("button")
                next.textContent = "→"
                next.onclick = async () => {
                    if (this.cargando) return
                    this.paginaActual++
                    await this.cargarRechazos()
                }
                container.appendChild(next)
            }
        }

        async exportarExcel() {
            if (this.exportando) return

            this.exportando = true
            this.setButtonLoading("btnExportar", true, "📤 Exportando...")

            try {
                const res = await window.PhotinoBridge.send({
                    action: "rechazos.exportarExcel",
                    data: {
                        fechaDesde: this.getValue("filtroFechaDesde"),
                        fechaHasta: this.getValue("filtroFechaHasta"),
                        lote: this.getValue("filtroLote"),
                        operador: this.getValue("filtroOperador")
                    }
                })

                if (!res || res.ok === false) {
                    alert(res?.error || "Error al exportar")
                    return
                }

                alert("✅ Excel generado correctamente\n\n📂 Ubicación:\n" + (res.data?.path || ""))
            } catch (err) {
                console.error("❌ exportarExcel rechazos:", err)
                alert("Error al exportar: " + (err.message || err))
            } finally {
                this.exportando = false
                this.setButtonLoading("btnExportar", false, "📤 Exportar")
            }
        }

        aplicarFiltros() {
            this.paginaActual = 1
            this.cargarRechazos()
            this.cargarKpis()
        }

        limpiarFiltros() {
            [
                "filtroFechaDesde",
                "filtroFechaHasta",
                "filtroLote",
                "filtroOperador"
            ].forEach(id => {
                const el = document.getElementById(id)
                if (el) el.value = ""
            })

            this.paginaActual = 1
            this.cargarRechazos()
            this.cargarKpis()
        }

        iniciarCalendarios() {
            if (window.flatpickr) {
                flatpickr("#filtroFechaDesde", {
                    altInput: true,
                    altFormat: "d/m/Y",
                    dateFormat: "Y-m-d",
                    allowInput: true
                })

                flatpickr("#filtroFechaHasta", {
                    altInput: true,
                    altFormat: "d/m/Y",
                    dateFormat: "Y-m-d",
                    allowInput: true
                })
            }
        }

        iniciarAutoRefresh() {
            this.autoRefreshTimer = setInterval(async () => {
                if (!this.cargando && !this.exportando) {
                    await this.cargarRechazos()
                    await this.cargarKpis()
                }
            }, 15000)
        }

        destroy() {
            console.log("🧹 Destroy RechazosBobinasController")

            if (this.autoRefreshTimer) {
                clearInterval(this.autoRefreshTimer)
                this.autoRefreshTimer = null
            }

            if (this._clickHandler) {
                document.removeEventListener("click", this._clickHandler)
            }

            this._eventsBound = false
            this._clickHandler = null
            this.cargando = false
            this.exportando = false
        }

        pick(row, camel, pascal) {
            if (!row) return ""
            return row[camel] ?? row[pascal] ?? ""
        }

        setLoading(isLoading) {
            const tbody = document.getElementById("tablaRechazos")
            if (!tbody) return

            if (isLoading && (!this.rechazos || this.rechazos.length === 0)) {
                tbody.innerHTML = `
                    <tr>
                        <td colspan="11"class="loading">⏳ Cargando rechazos...</td>
                    </tr>
                `
            }
        }

        renderError(message) {
            const tbody = document.getElementById("tablaRechazos")
            if (!tbody) return

            tbody.innerHTML = `
                <tr>
                    <td colspan="11"class="loading">❌ ${this.escapeHtml(message)}</td>
                </tr>
            `
        }

        ocultarSinDatos() {
            const sinDatos = document.getElementById("sinDatos")
            if (sinDatos) sinDatos.style.display = "none"
        }

        getValue(id) {
            return document.getElementById(id)?.value?.trim() || ""
        }

        setText(id, value) {
            const el = document.getElementById(id)
            if (el) el.innerText = value
        }

        setButtonLoading(id, loading, text) {
            const btn = document.getElementById(id)
            if (!btn) return

            btn.disabled = loading
            btn.innerText = text
        }

        formatearFecha(value) {
            if (!value) return ""

            const d = new Date(value)

            if (isNaN(d)) return value

            return d.toLocaleString()
        }

        formatearNumero(value) {
            if (value === null || value === undefined || value === "") return ""

            const n = Number(value)

            if (Number.isNaN(n)) return ""

            return n.toFixed(2)
        }

        escapeHtml(value) {
            return String(value ?? "")
                .replaceAll("&", "&amp;")
                .replaceAll("<", "&lt;")
                .replaceAll(">", "&gt;")
                .replaceAll('"', "&quot;")
                .replaceAll("'", "&#039;")
        }
    }

    window.RechazosBobinasController = RechazosBobinasController
}
