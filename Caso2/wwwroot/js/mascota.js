(() => {
    const escaparHtml = (valor) => {
        if (valor === null || valor === undefined) return '';
        return String(valor)
            .replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;')
            .replace(/'/g, '&#39;');
    };

    const formatearFechaHora = (valorIso) => {
        if (!valorIso) return '';
        const fecha = new Date(valorIso);
        if (Number.isNaN(fecha.getTime())) return escaparHtml(valorIso);
        return fecha.toLocaleString('es-CR', {
            year: 'numeric',
            month: '2-digit',
            day: '2-digit',
            hour: '2-digit',
            minute: '2-digit',
            hour12: false
        });
    };

    const MascotaUI = {
        tabla: null,
        duenos: [],

        async init() {
            await this.cargarDuenos();
            const filtroInicial = $('#filtroDueno').data('initial-dueno');
            if (filtroInicial) {
                $('#filtroDueno').val(String(filtroInicial));
            }

            this.inicializarTabla();
            this.registrarEventos();
        },

        async cargarDuenos() {
            try {
                const res = await fetch('/Dueno/ObtenerDuenos');
                if (!res.ok) {
                    throw new Error();
                }

                this.duenos = await res.json();
                this.poblarSelectoresDuenos();
            } catch {
                this.duenos = [];
            }
        },

        poblarSelectoresDuenos() {
            const opciones = this.duenos
                .map((d) => `<option value="${d.idDueno}">${escaparHtml(d.nombre)} (${escaparHtml(d.telefono)})</option>`)
                .join('');

            $('#filtroDueno').html(`<option value="">Todos los dueños</option>${opciones}`);
            $('#crearIdDuenoMascota').html(`<option value="">Seleccione un dueño...</option>${opciones}`);
            $('#editarIdDuenoMascota').html(`<option value="">Seleccione un dueño...</option>${opciones}`);
        },

        obtenerUrlListado() {
            const idDueno = $('#filtroDueno').val();
            return idDueno ? `/Mascota/ObtenerMascotas?idDueno=${encodeURIComponent(idDueno)}` : '/Mascota/ObtenerMascotas';
        },

        inicializarTabla() {
            this.tabla = new DataTable('#tblMascotas', {
                ajax: {
                    url: this.obtenerUrlListado(),
                    dataSrc: '',
                    type: 'GET'
                },
                columns: [
                    { data: 'idMascota', title: 'ID' },
                    {
                        data: 'nombre',
                        title: 'Nombre',
                        render: (data) => `<span class="fw-semibold">${escaparHtml(data)}</span>`
                    },
                    {
                        data: 'especie',
                        title: 'Especie',
                        render: (data) => `<span class="badge rounded-pill text-bg-light border">${escaparHtml(data)}</span>`
                    },
                    {
                        data: 'edad',
                        title: 'Edad',
                        render: (edad) => `${edad} ${edad === 1 ? 'año' : 'años'}`
                    },
                    {
                        data: 'nombreDueno',
                        title: 'Dueño',
                        render: (data, _type, row) => `
                            <div>
                                <div class="fw-semibold">${escaparHtml(data)}</div>
                                <small class="text-muted font-monospace">${escaparHtml(row.telefonoDueno)}</small>
                            </div>`
                    },
                    {
                        data: 'cantidadCitas',
                        title: 'Citas',
                        render: (cantidad) => cantidad > 0
                            ? `<span class="badge rounded-pill text-bg-info">${cantidad} ${cantidad === 1 ? 'cita' : 'citas'}</span>`
                            : '<span class="badge rounded-pill text-bg-secondary">Sin citas</span>'
                    },
                    {
                        data: null,
                        title: 'Acciones',
                        orderable: false,
                        searchable: false,
                        render: (_data, _type, row) => `
                            <div class="table-actions">
                                <button type="button" class="btn-action btn-action-info btn-historial" data-id="${row.idMascota}" data-nombre="${escaparHtml(row.nombre)}" data-especie="${escaparHtml(row.especie)}" data-dueno="${escaparHtml(row.nombreDueno)}" title="Ver historial médico" aria-label="Ver historial">
                                    <i class="bi bi-clipboard2-pulse-fill"></i>
                                </button>
                                <button type="button" class="btn-action btn-action-edit btn-editar" data-id="${row.idMascota}" title="Editar mascota" aria-label="Editar mascota">
                                    <i class="bi bi-pencil-fill"></i>
                                </button>
                                <button type="button" class="btn-action btn-action-delete btn-eliminar" data-id="${row.idMascota}" title="Eliminar mascota" aria-label="Eliminar mascota">
                                    <i class="bi bi-trash3-fill"></i>
                                </button>
                            </div>`
                    }
                ],
                language: {
                    url: 'https://cdn.datatables.net/plug-ins/2.1.8/i18n/es-ES.json'
                },
                pageLength: 10
            });
        },

        registrarEventos() {
            $('#filtroDueno').on('change', () => {
                this.recargarTabla();
            });

            $('#btnLimpiarFiltroDueno').on('click', () => {
                $('#filtroDueno').val('');
                this.recargarTabla();
            });

            $('#formCrearMascota').on('submit', (e) => {
                e.preventDefault();
                this.crearMascota();
            });

            $('#formEditarMascota').on('submit', (e) => {
                e.preventDefault();
                this.actualizarMascota();
            });

            $('#tblMascotas').on('click', '.btn-historial', (e) => {
                const btn = $(e.currentTarget);
                this.mostrarHistorial(btn.data('id'), btn.data('nombre'), btn.data('especie'), btn.data('dueno'));
            });

            $('#tblMascotas').on('click', '.btn-editar', (e) => {
                const id = $(e.currentTarget).data('id');
                this.cargarMascota(id);
            });

            $('#tblMascotas').on('click', '.btn-eliminar', (e) => {
                const id = $(e.currentTarget).data('id');
                this.confirmarEliminar(id);
            });

            $('#modalCrearMascota').on('show.bs.modal', async () => {
                await this.cargarDuenos();
                $('#formCrearMascota')[0].reset();
                const filtroActual = $('#filtroDueno').val();
                if (filtroActual) {
                    $('#crearIdDuenoMascota').val(filtroActual);
                }
                this.ocultarMensaje('#mensajeCrearMascota');
            });

            $('#modalEditarMascota').on('show.bs.modal', () => {
                this.ocultarMensaje('#mensajeEditarMascota');
            });
        },

        recargarTabla() {
            this.tabla.ajax.url(this.obtenerUrlListado()).load(null, false);
        },

        async crearMascota() {
            const edadRaw = $('#crearEdadMascota').val();
            const payload = {
                idDueno: parseInt($('#crearIdDuenoMascota').val(), 10) || 0,
                nombre: $('#crearNombreMascota').val().trim(),
                especie: $('#crearEspecieMascota').val(),
                edad: edadRaw === '' ? -1 : parseInt(edadRaw, 10)
            };

            if (payload.idDueno <= 0 || !payload.nombre || !payload.especie) {
                this.mostrarMensaje('#mensajeCrearMascota', 'Complete todos los campos obligatorios.', 'danger');
                return;
            }

            if (Number.isNaN(payload.edad) || payload.edad < 0) {
                this.mostrarMensaje('#mensajeCrearMascota', 'La edad de la mascota no puede ser negativa (debe ser >= 0).', 'danger');
                return;
            }

            try {
                const res = await fetch('/Mascota/CrearMascota', {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify(payload)
                });

                const data = await res.json();
                if (!res.ok || !data.esCorrecto) {
                    this.mostrarMensaje('#mensajeCrearMascota', data.mensaje || 'No se pudo registrar la mascota.', 'danger');
                    return;
                }

                bootstrap.Modal.getOrCreateInstance(document.getElementById('modalCrearMascota')).hide();
                this.recargarTabla();
                Swal.fire({
                    icon: 'success',
                    title: 'Mascota registrada',
                    text: data.mensaje,
                    timer: 1800,
                    showConfirmButton: false
                });
            } catch {
                this.mostrarMensaje('#mensajeCrearMascota', 'Error de comunicación con el servidor.', 'danger');
            }
        },

        async cargarMascota(id) {
            try {
                await this.cargarDuenos();
                const res = await fetch(`/Mascota/ObtenerMascotaPorId/${id}`);
                if (!res.ok) {
                    throw new Error();
                }

                const mascota = await res.json();
                $('#editarIdMascota').val(mascota.idMascota);
                $('#editarIdDuenoMascota').val(String(mascota.idDueno));
                $('#editarNombreMascota').val(mascota.nombre);
                $('#editarEspecieMascota').val(mascota.especie);
                $('#editarEdadMascota').val(mascota.edad);

                bootstrap.Modal.getOrCreateInstance(document.getElementById('modalEditarMascota')).show();
            } catch {
                Swal.fire({
                    icon: 'error',
                    title: 'Error',
                    text: 'No se pudo cargar la información de la mascota.'
                });
            }
        },

        async actualizarMascota() {
            const edadRaw = $('#editarEdadMascota').val();
            const payload = {
                idMascota: parseInt($('#editarIdMascota').val(), 10),
                idDueno: parseInt($('#editarIdDuenoMascota').val(), 10) || 0,
                nombre: $('#editarNombreMascota').val().trim(),
                especie: $('#editarEspecieMascota').val(),
                edad: edadRaw === '' ? -1 : parseInt(edadRaw, 10)
            };

            if (payload.idDueno <= 0 || !payload.nombre || !payload.especie) {
                this.mostrarMensaje('#mensajeEditarMascota', 'Complete todos los campos obligatorios.', 'danger');
                return;
            }

            if (Number.isNaN(payload.edad) || payload.edad < 0) {
                this.mostrarMensaje('#mensajeEditarMascota', 'La edad de la mascota no puede ser negativa (debe ser >= 0).', 'danger');
                return;
            }

            try {
                const res = await fetch('/Mascota/ActualizarMascota', {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify(payload)
                });

                const data = await res.json();
                if (!res.ok || !data.esCorrecto) {
                    this.mostrarMensaje('#mensajeEditarMascota', data.mensaje || 'No se pudo actualizar la mascota.', 'danger');
                    return;
                }

                bootstrap.Modal.getOrCreateInstance(document.getElementById('modalEditarMascota')).hide();
                this.recargarTabla();
                Swal.fire({
                    icon: 'success',
                    title: 'Mascota actualizada',
                    text: data.mensaje,
                    timer: 1800,
                    showConfirmButton: false
                });
            } catch {
                this.mostrarMensaje('#mensajeEditarMascota', 'Error de comunicación con el servidor.', 'danger');
            }
        },

        async mostrarHistorial(idMascota, nombre, especie, dueno) {
            $('#tituloNombreMascotaHistorial').text(nombre);
            $('#subtituloHistorialMascota').text(`${especie} · Dueño: ${dueno}`);
            $('#enlaceIrACitasMascota').attr('href', `/Cita?idMascota=${idMascota}`);
            $('#contenedorHistorialMascota').html('<p class="text-muted mb-0">Cargando historial médico...</p>');

            bootstrap.Modal.getOrCreateInstance(document.getElementById('modalHistorialMascota')).show();

            try {
                const res = await fetch(`/Cita/ObtenerHistorialPorMascota/${idMascota}`);
                if (!res.ok) {
                    throw new Error();
                }

                const citas = await res.json();
                if (!citas.length) {
                    $('#contenedorHistorialMascota').html(
                        '<div class="alert alert-info mb-0"><i class="bi bi-info-circle me-2"></i>Esta mascota todavía no tiene citas registradas en su historial médico.</div>'
                    );
                    return;
                }

                const badgeEstado = (estado) => {
                    if (estado === 'Completed') {
                        return '<span class="badge rounded-pill text-bg-success"><i class="bi bi-check-circle me-1"></i>Completada</span>';
                    }
                    if (estado === 'Cancelled') {
                        return '<span class="badge rounded-pill text-bg-danger"><i class="bi bi-x-circle me-1"></i>Cancelada</span>';
                    }
                    return '<span class="badge rounded-pill text-bg-primary"><i class="bi bi-clock me-1"></i>Programada</span>';
                };

                const filas = citas.map((c) => `
                    <tr>
                        <td class="fw-semibold font-monospace">${formatearFechaHora(c.fechaHora)}</td>
                        <td>
                            <div>${escaparHtml(c.motivo)}</div>
                            ${c.notas ? `<small class="text-muted"><i class="bi bi-journal-text me-1"></i>${escaparHtml(c.notas)}</small>` : ''}
                        </td>
                        <td>${badgeEstado(c.estado)}</td>
                    </tr>`).join('');

                $('#contenedorHistorialMascota').html(`
                    <div class="table-responsive p-0">
                        <table class="table table-hover align-middle mb-0">
                            <thead>
                                <tr>
                                    <th>Fecha y Hora</th>
                                    <th>Motivo</th>
                                    <th>Estado</th>
                                </tr>
                            </thead>
                            <tbody>${filas}</tbody>
                        </table>
                    </div>`);
            } catch {
                $('#contenedorHistorialMascota').html(
                    '<div class="alert alert-danger mb-0">No se pudo cargar el historial médico de la mascota.</div>'
                );
            }
        },

        confirmarEliminar(id) {
            Swal.fire({
                title: '¿Eliminar mascota?',
                text: 'Esta acción eliminará la mascota y su historial de citas asociado.',
                icon: 'warning',
                showCancelButton: true,
                confirmButtonColor: '#dc3545',
                cancelButtonColor: '#6c757d',
                confirmButtonText: 'Sí, eliminar',
                cancelButtonText: 'Cancelar'
            }).then((result) => {
                if (result.isConfirmed) {
                    this.eliminarMascota(id);
                }
            });
        },

        async eliminarMascota(id) {
            try {
                const res = await fetch(`/Mascota/EliminarMascota/${id}`, {
                    method: 'DELETE'
                });
                const data = await res.json();

                if (!res.ok || !data.esCorrecto) {
                    Swal.fire({
                        icon: 'warning',
                        title: 'No se pudo eliminar',
                        text: data.mensaje || 'No se pudo eliminar la mascota.'
                    });
                    return;
                }

                this.recargarTabla();
                Swal.fire({
                    icon: 'success',
                    title: 'Eliminada',
                    text: data.mensaje,
                    timer: 1800,
                    showConfirmButton: false
                });
            } catch {
                Swal.fire({
                    icon: 'error',
                    title: 'Error',
                    text: 'Ocurrió un error al intentar eliminar la mascota.'
                });
            }
        },

        mostrarMensaje(selector, mensaje, tipo) {
            $(selector)
                .removeClass('d-none alert-danger alert-success alert-warning')
                .addClass(`alert-${tipo}`)
                .text(mensaje);
        },

        ocultarMensaje(selector) {
            $(selector).addClass('d-none').removeClass('alert-danger alert-success alert-warning').text('');
        }
    };

    $(document).ready(() => MascotaUI.init());
})();
