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

    const formatearParaInputLocal = (valorIso) => {
        if (!valorIso) return '';
        const match = String(valorIso).match(/^(\d{4}-\d{2}-\d{2}T\d{2}:\d{2})/);
        if (match) return match[1];
        const fecha = new Date(valorIso);
        if (Number.isNaN(fecha.getTime())) return '';
        const pad = (n) => String(n).padStart(2, '0');
        return `${fecha.getFullYear()}-${pad(fecha.getMonth() + 1)}-${pad(fecha.getDate())}T${pad(fecha.getHours())}:${pad(fecha.getMinutes())}`;
    };

    const renderMotivoConNotas = (motivo, notas) => {
        const motivoHtml = `<div>${escaparHtml(motivo)}</div>`;
        return notas
            ? `${motivoHtml}<small class="text-muted"><i class="bi bi-journal-text me-1"></i>${escaparHtml(notas)}</small>`
            : motivoHtml;
    };

    const renderBadgeEstado = (estado) => {
        if (estado === 'Completed') {
            return '<span class="badge rounded-pill text-bg-success"><i class="bi bi-check-circle me-1"></i>Completada</span>';
        }
        if (estado === 'Cancelled') {
            return '<span class="badge rounded-pill text-bg-danger"><i class="bi bi-x-circle me-1"></i>Cancelada</span>';
        }
        return '<span class="badge rounded-pill text-bg-primary"><i class="bi bi-clock me-1"></i>Programada</span>';
    };

    const CitaUI = {
        tablaFuturas: null,
        tablaTodas: null,
        mascotas: [],

        async init() {
            await this.cargarMascotas();
            this.inicializarTablas();
            this.registrarEventos();

            const idMascotaInicial = $('#selectMascotaHistorial').data('initial-mascota');
            if (idMascotaInicial) {
                $('#selectMascotaHistorial').val(String(idMascotaInicial));
                const tabHistorial = bootstrap.Tab.getOrCreateInstance(document.getElementById('tab-historial-btn'));
                tabHistorial.show();
                await this.cargarHistorialPorMascota(parseInt(idMascotaInicial, 10));
            }
        },

        async cargarMascotas() {
            try {
                const res = await fetch('/Mascota/ObtenerMascotas');
                if (!res.ok) {
                    throw new Error();
                }

                this.mascotas = await res.json();
                this.poblarSelectoresMascotas();
            } catch {
                this.mascotas = [];
            }
        },

        poblarSelectoresMascotas() {
            const opciones = this.mascotas
                .map((m) => `<option value="${m.idMascota}">${escaparHtml(m.nombre)} (${escaparHtml(m.especie)}) - ${escaparHtml(m.nombreDueno)}</option>`)
                .join('');

            const seleccionHistorial = $('#selectMascotaHistorial').val();
            $('#selectMascotaHistorial').html(`<option value="">-- Seleccione una mascota --</option>${opciones}`);
            if (seleccionHistorial) {
                $('#selectMascotaHistorial').val(seleccionHistorial);
            }

            $('#crearIdMascotaCita').html(`<option value="">Seleccione una mascota...</option>${opciones}`);
            $('#editarIdMascotaCita').html(`<option value="">Seleccione una mascota...</option>${opciones}`);
        },

        inicializarTablas() {
            this.tablaFuturas = new DataTable('#tblCitasFuturas', {
                ajax: {
                    url: '/Cita/ObtenerFuturas',
                    dataSrc: '',
                    type: 'GET'
                },
                order: [[1, 'asc']],
                columns: [
                    { data: 'idCita', title: 'ID' },
                    {
                        data: 'fechaHora',
                        title: 'Fecha y Hora',
                        render: (data, type) => type === 'sort' || type === 'type'
                            ? data
                            : `<span class="fw-semibold font-monospace text-primary">${formatearFechaHora(data)}</span>`
                    },
                    {
                        data: 'nombreMascota',
                        title: 'Mascota',
                        render: (data, _type, row) => `
                            <span class="fw-semibold">${escaparHtml(data)}</span>
                            <span class="badge rounded-pill text-bg-light border ms-1">${escaparHtml(row.especieMascota)}</span>`
                    },
                    {
                        data: 'nombreDueno',
                        title: 'Dueño',
                        render: (data, _type, row) => `
                            <div>
                                <div>${escaparHtml(data)}</div>
                                <small class="text-muted font-monospace">${escaparHtml(row.telefonoDueno)}</small>
                            </div>`
                    },
                    {
                        data: 'motivo',
                        title: 'Motivo',
                        render: (data, _type, row) => renderMotivoConNotas(data, row.notas)
                    },
                    {
                        data: null,
                        title: 'Acciones',
                        orderable: false,
                        searchable: false,
                        render: (_data, _type, row) => `
                            <div class="table-actions">
                                <button type="button" class="btn-action btn-action-edit btn-editar-cita" data-id="${row.idCita}" title="Editar cita" aria-label="Editar cita">
                                    <i class="bi bi-pencil-fill"></i>
                                </button>
                                <button type="button" class="btn-action btn-action-delete btn-eliminar-cita" data-id="${row.idCita}" title="Eliminar cita" aria-label="Eliminar cita">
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

            this.tablaTodas = new DataTable('#tblTodasCitas', {
                ajax: {
                    url: '/Cita/ObtenerCitas',
                    dataSrc: '',
                    type: 'GET'
                },
                order: [[1, 'desc']],
                columns: [
                    { data: 'idCita', title: 'ID' },
                    {
                        data: 'fechaHora',
                        title: 'Fecha y Hora',
                        render: (data, type) => type === 'sort' || type === 'type'
                            ? data
                            : `<span class="fw-semibold font-monospace">${formatearFechaHora(data)}</span>`
                    },
                    {
                        data: 'nombreMascota',
                        title: 'Mascota',
                        render: (data, _type, row) => `
                            <span class="fw-semibold">${escaparHtml(data)}</span>
                            <span class="badge rounded-pill text-bg-light border ms-1">${escaparHtml(row.especieMascota)}</span>`
                    },
                    {
                        data: 'nombreDueno',
                        title: 'Dueño',
                        render: (data) => escaparHtml(data)
                    },
                    {
                        data: 'motivo',
                        title: 'Motivo',
                        render: (data, _type, row) => renderMotivoConNotas(data, row.notas)
                    },
                    {
                        data: 'estado',
                        title: 'Estado',
                        render: (estado) => renderBadgeEstado(estado)
                    },
                    {
                        data: null,
                        title: 'Acciones',
                        orderable: false,
                        searchable: false,
                        render: (_data, _type, row) => `
                            <div class="table-actions">
                                <button type="button" class="btn-action btn-action-edit btn-editar-cita" data-id="${row.idCita}" title="Editar cita" aria-label="Editar cita">
                                    <i class="bi bi-pencil-fill"></i>
                                </button>
                                <button type="button" class="btn-action btn-action-delete btn-eliminar-cita" data-id="${row.idCita}" title="Eliminar cita" aria-label="Eliminar cita">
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
            $('#formCrearCita').on('submit', (e) => {
                e.preventDefault();
                this.crearCita();
            });

            $('#formEditarCita').on('submit', (e) => {
                e.preventDefault();
                this.actualizarCita();
            });

            $('#tblCitasFuturas, #tblTodasCitas, #contenedorTablaHistorial').on('click', '.btn-editar-cita', (e) => {
                const id = $(e.currentTarget).data('id');
                this.cargarCita(id);
            });

            $('#tblCitasFuturas, #tblTodasCitas, #contenedorTablaHistorial').on('click', '.btn-eliminar-cita', (e) => {
                const id = $(e.currentTarget).data('id');
                this.confirmarEliminar(id);
            });

            $('#selectMascotaHistorial').on('change', async (e) => {
                const id = parseInt($(e.currentTarget).val(), 10);
                if (!id) {
                    $('#resumenMascotaHistorial').addClass('d-none');
                    $('#contenedorTablaHistorial').html(
                        '<p class="text-muted mb-0">Seleccione una mascota para visualizar todas sus citas pasadas y futuras.</p>'
                    );
                    return;
                }

                await this.cargarHistorialPorMascota(id);
            });

            $('#modalCrearCita').on('show.bs.modal', async () => {
                await this.cargarMascotas();
                $('#formCrearCita')[0].reset();
                const idHistorial = $('#selectMascotaHistorial').val();
                if (idHistorial) {
                    $('#crearIdMascotaCita').val(idHistorial);
                }
                this.ocultarMensaje('#mensajeCrearCita');
            });

            $('#modalEditarCita').on('show.bs.modal', () => {
                this.ocultarMensaje('#mensajeEditarCita');
            });
        },

        async recargarTodo() {
            this.tablaFuturas.ajax.reload(null, false);
            this.tablaTodas.ajax.reload(null, false);

            const idHistorial = parseInt($('#selectMascotaHistorial').val(), 10);
            if (idHistorial) {
                await this.cargarHistorialPorMascota(idHistorial);
            }
        },

        async cargarHistorialPorMascota(idMascota) {
            const mascota = this.mascotas.find((m) => m.idMascota === idMascota);
            if (mascota) {
                $('#histNombreMascota').text(`${mascota.nombre} (${mascota.especie})`);
                $('#histDetalleMascota').text(`Edad: ${mascota.edad} ${mascota.edad === 1 ? 'año' : 'años'} · Dueño: ${mascota.nombreDueno} (${mascota.telefonoDueno})`);
                $('#resumenMascotaHistorial').removeClass('d-none');
            }

            $('#contenedorTablaHistorial').html('<p class="text-muted mb-0">Cargando historial médico...</p>');

            try {
                const res = await fetch(`/Cita/ObtenerHistorialPorMascota/${idMascota}`);
                if (!res.ok) {
                    throw new Error();
                }

                const citas = await res.json();
                if (!citas.length) {
                    $('#contenedorTablaHistorial').html(
                        '<div class="alert alert-info mb-0"><i class="bi bi-info-circle me-2"></i>Esta mascota no tiene citas registradas todavía.</div>'
                    );
                    return;
                }

                const filas = citas.map((c) => `
                    <tr>
                        <td>${c.idCita}</td>
                        <td class="fw-semibold font-monospace">${formatearFechaHora(c.fechaHora)}</td>
                        <td>${renderMotivoConNotas(c.motivo, c.notas)}</td>
                        <td>${renderBadgeEstado(c.estado)}</td>
                        <td>
                            <div class="table-actions">
                                <button type="button" class="btn-action btn-action-edit btn-editar-cita" data-id="${c.idCita}" title="Editar cita" aria-label="Editar cita">
                                    <i class="bi bi-pencil-fill"></i>
                                </button>
                                <button type="button" class="btn-action btn-action-delete btn-eliminar-cita" data-id="${c.idCita}" title="Eliminar cita" aria-label="Eliminar cita">
                                    <i class="bi bi-trash3-fill"></i>
                                </button>
                            </div>
                        </td>
                    </tr>`).join('');

                $('#contenedorTablaHistorial').html(`
                    <div class="table-responsive p-0">
                        <table class="table table-hover align-middle mb-0">
                            <thead>
                                <tr>
                                    <th>ID</th>
                                    <th>Fecha y Hora</th>
                                    <th>Motivo y Notas</th>
                                    <th>Estado</th>
                                    <th>Acciones</th>
                                </tr>
                            </thead>
                            <tbody>${filas}</tbody>
                        </table>
                    </div>`);
            } catch {
                $('#contenedorTablaHistorial').html(
                    '<div class="alert alert-danger mb-0">No se pudo cargar el historial de citas de la mascota.</div>'
                );
            }
        },

        async crearCita() {
            const payload = {
                idMascota: parseInt($('#crearIdMascotaCita').val(), 10) || 0,
                fechaHora: $('#crearFechaHoraCita').val(),
                motivo: $('#crearMotivoCita').val().trim(),
                notas: $('#crearNotasCita').val().trim() || null,
                estado: 'Scheduled'
            };

            if (payload.idMascota <= 0 || !payload.fechaHora || !payload.motivo) {
                this.mostrarMensaje('#mensajeCrearCita', 'Complete la mascota, la fecha y hora, y el motivo de la cita.', 'danger');
                return;
            }

            try {
                const res = await fetch('/Cita/CrearCita', {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify(payload)
                });

                const data = await res.json();
                if (!res.ok || !data.esCorrecto) {
                    this.mostrarMensaje('#mensajeCrearCita', data.mensaje || 'No se pudo agendar la cita.', 'danger');
                    return;
                }

                bootstrap.Modal.getOrCreateInstance(document.getElementById('modalCrearCita')).hide();
                await this.recargarTodo();
                Swal.fire({
                    icon: 'success',
                    title: 'Cita agendada',
                    text: data.mensaje,
                    timer: 1800,
                    showConfirmButton: false
                });
            } catch {
                this.mostrarMensaje('#mensajeCrearCita', 'Error de comunicación con el servidor.', 'danger');
            }
        },

        async cargarCita(id) {
            try {
                await this.cargarMascotas();
                const res = await fetch(`/Cita/ObtenerCitaPorId/${id}`);
                if (!res.ok) {
                    throw new Error();
                }

                const cita = await res.json();
                $('#editarIdCita').val(cita.idCita);
                $('#editarIdMascotaCita').val(String(cita.idMascota));
                $('#editarFechaHoraCita').val(formatearParaInputLocal(cita.fechaHora));
                $('#editarEstadoCita').val(cita.estado || 'Scheduled');
                $('#editarMotivoCita').val(cita.motivo);
                $('#editarNotasCita').val(cita.notas || '');

                bootstrap.Modal.getOrCreateInstance(document.getElementById('modalEditarCita')).show();
            } catch {
                Swal.fire({
                    icon: 'error',
                    title: 'Error',
                    text: 'No se pudo cargar la información de la cita.'
                });
            }
        },

        async actualizarCita() {
            const payload = {
                idCita: parseInt($('#editarIdCita').val(), 10),
                idMascota: parseInt($('#editarIdMascotaCita').val(), 10) || 0,
                fechaHora: $('#editarFechaHoraCita').val(),
                motivo: $('#editarMotivoCita').val().trim(),
                notas: $('#editarNotasCita').val().trim() || null,
                estado: $('#editarEstadoCita').val() || 'Scheduled'
            };

            if (payload.idMascota <= 0 || !payload.fechaHora || !payload.motivo) {
                this.mostrarMensaje('#mensajeEditarCita', 'Complete todos los campos obligatorios.', 'danger');
                return;
            }

            try {
                const res = await fetch('/Cita/ActualizarCita', {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify(payload)
                });

                const data = await res.json();
                if (!res.ok || !data.esCorrecto) {
                    this.mostrarMensaje('#mensajeEditarCita', data.mensaje || 'No se pudo actualizar la cita.', 'danger');
                    return;
                }

                bootstrap.Modal.getOrCreateInstance(document.getElementById('modalEditarCita')).hide();
                await this.recargarTodo();
                Swal.fire({
                    icon: 'success',
                    title: 'Cita actualizada',
                    text: data.mensaje,
                    timer: 1800,
                    showConfirmButton: false
                });
            } catch {
                this.mostrarMensaje('#mensajeEditarCita', 'Error de comunicación con el servidor.', 'danger');
            }
        },

        confirmarEliminar(id) {
            Swal.fire({
                title: '¿Eliminar cita médica?',
                text: 'La cita seleccionada será eliminada permanentemente.',
                icon: 'warning',
                showCancelButton: true,
                confirmButtonColor: '#dc3545',
                cancelButtonColor: '#6c757d',
                confirmButtonText: 'Sí, eliminar',
                cancelButtonText: 'Cancelar'
            }).then((result) => {
                if (result.isConfirmed) {
                    this.eliminarCita(id);
                }
            });
        },

        async eliminarCita(id) {
            try {
                const res = await fetch(`/Cita/EliminarCita/${id}`, {
                    method: 'DELETE'
                });
                const data = await res.json();

                if (!res.ok || !data.esCorrecto) {
                    Swal.fire({
                        icon: 'warning',
                        title: 'No se pudo eliminar',
                        text: data.mensaje || 'No se pudo eliminar la cita.'
                    });
                    return;
                }

                await this.recargarTodo();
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
                    text: 'Ocurrió un error al intentar eliminar la cita.'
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

    $(document).ready(() => CitaUI.init());
})();
