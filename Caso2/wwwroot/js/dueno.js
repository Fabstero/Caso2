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

    const formatearTelefono = (tel) => {
        const limpio = String(tel || '').replace(/\D/g, '');
        return limpio.length === 8 ? `${limpio.slice(0, 4)}-${limpio.slice(4)}` : escaparHtml(tel);
    };

    const validarTelefono = (tel) => /^\d{4}-?\d{4}$/.test(String(tel || '').trim());

    const DuenoUI = {
        tabla: null,

        init() {
            this.inicializarTabla();
            this.registrarEventos();
        },

        inicializarTabla() {
            this.tabla = new DataTable('#tblDuenos', {
                ajax: {
                    url: '/Dueno/ObtenerDuenos',
                    dataSrc: '',
                    type: 'GET'
                },
                columns: [
                    { data: 'idDueno', title: 'ID' },
                    {
                        data: 'nombre',
                        title: 'Nombre Completo',
                        render: (data) => `<span class="fw-semibold">${escaparHtml(data)}</span>`
                    },
                    {
                        data: 'telefono',
                        title: 'Teléfono',
                        render: (data) => `<span class="font-monospace">${formatearTelefono(data)}</span>`
                    },
                    {
                        data: 'cantidadMascotas',
                        title: 'Mascotas',
                        render: (cantidad) => cantidad > 0
                            ? `<span class="badge rounded-pill text-bg-primary"><i class="bi bi-hearts me-1"></i>${cantidad} ${cantidad === 1 ? 'mascota' : 'mascotas'}</span>`
                            : '<span class="badge rounded-pill text-bg-secondary">Sin mascotas</span>'
                    },
                    {
                        data: null,
                        title: 'Acciones',
                        orderable: false,
                        searchable: false,
                        render: (_data, _type, row) => `
                            <div class="table-actions">
                                <button type="button" class="btn-action btn-action-info btn-ver-mascotas" data-id="${row.idDueno}" data-nombre="${escaparHtml(row.nombre)}" title="Ver mascotas del dueño" aria-label="Ver mascotas">
                                    <i class="bi bi-hearts"></i>
                                </button>
                                <button type="button" class="btn-action btn-action-edit btn-editar" data-id="${row.idDueno}" title="Editar dueño" aria-label="Editar dueño">
                                    <i class="bi bi-pencil-fill"></i>
                                </button>
                                <button type="button" class="btn-action btn-action-delete btn-eliminar" data-id="${row.idDueno}" title="Eliminar dueño" aria-label="Eliminar dueño">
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
            $('#formCrearDueno').on('submit', (e) => {
                e.preventDefault();
                this.crearDueno();
            });

            $('#formEditarDueno').on('submit', (e) => {
                e.preventDefault();
                this.actualizarDueno();
            });

            $('#tblDuenos').on('click', '.btn-ver-mascotas', (e) => {
                const btn = $(e.currentTarget);
                this.mostrarMascotasDeDueno(btn.data('id'), btn.data('nombre'));
            });

            $('#tblDuenos').on('click', '.btn-editar', (e) => {
                const id = $(e.currentTarget).data('id');
                this.cargarDueno(id);
            });

            $('#tblDuenos').on('click', '.btn-eliminar', (e) => {
                const id = $(e.currentTarget).data('id');
                this.confirmarEliminar(id);
            });

            $('#modalCrearDueno').on('show.bs.modal', () => {
                $('#formCrearDueno')[0].reset();
                this.ocultarMensaje('#mensajeCrearDueno');
            });

            $('#modalEditarDueno').on('show.bs.modal', () => {
                this.ocultarMensaje('#mensajeEditarDueno');
            });
        },

        async crearDueno() {
            const payload = {
                nombre: $('#crearNombreDueno').val().trim(),
                telefono: $('#crearTelefonoDueno').val().trim()
            };

            if (!payload.nombre || !payload.telefono) {
                this.mostrarMensaje('#mensajeCrearDueno', 'Complete el nombre y el número telefónico.', 'danger');
                return;
            }

            if (!validarTelefono(payload.telefono)) {
                this.mostrarMensaje('#mensajeCrearDueno', 'El teléfono debe tener un formato válido de 8 dígitos (ej. 88881234 o 8888-1234).', 'danger');
                return;
            }

            try {
                const res = await fetch('/Dueno/CrearDueno', {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify(payload)
                });

                const data = await res.json();
                if (!res.ok || !data.esCorrecto) {
                    this.mostrarMensaje('#mensajeCrearDueno', data.mensaje || 'No se pudo registrar el dueño.', 'danger');
                    return;
                }

                bootstrap.Modal.getOrCreateInstance(document.getElementById('modalCrearDueno')).hide();
                this.tabla.ajax.reload(null, false);
                Swal.fire({
                    icon: 'success',
                    title: 'Dueño registrado',
                    text: data.mensaje,
                    timer: 1800,
                    showConfirmButton: false
                });
            } catch {
                this.mostrarMensaje('#mensajeCrearDueno', 'Error de comunicación con el servidor.', 'danger');
            }
        },

        async cargarDueno(id) {
            try {
                const res = await fetch(`/Dueno/ObtenerDuenoPorId/${id}`);
                if (!res.ok) {
                    throw new Error();
                }

                const dueno = await res.json();
                $('#editarIdDueno').val(dueno.idDueno);
                $('#editarNombreDueno').val(dueno.nombre);
                $('#editarTelefonoDueno').val(dueno.telefono);

                bootstrap.Modal.getOrCreateInstance(document.getElementById('modalEditarDueno')).show();
            } catch {
                Swal.fire({
                    icon: 'error',
                    title: 'Error',
                    text: 'No se pudo cargar la información del dueño.'
                });
            }
        },

        async actualizarDueno() {
            const payload = {
                idDueno: parseInt($('#editarIdDueno').val(), 10),
                nombre: $('#editarNombreDueno').val().trim(),
                telefono: $('#editarTelefonoDueno').val().trim()
            };

            if (!payload.nombre || !payload.telefono) {
                this.mostrarMensaje('#mensajeEditarDueno', 'Complete el nombre y el número telefónico.', 'danger');
                return;
            }

            if (!validarTelefono(payload.telefono)) {
                this.mostrarMensaje('#mensajeEditarDueno', 'El teléfono debe tener un formato válido de 8 dígitos (ej. 88881234 o 8888-1234).', 'danger');
                return;
            }

            try {
                const res = await fetch('/Dueno/ActualizarDueno', {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify(payload)
                });

                const data = await res.json();
                if (!res.ok || !data.esCorrecto) {
                    this.mostrarMensaje('#mensajeEditarDueno', data.mensaje || 'No se pudo actualizar el dueño.', 'danger');
                    return;
                }

                bootstrap.Modal.getOrCreateInstance(document.getElementById('modalEditarDueno')).hide();
                this.tabla.ajax.reload(null, false);
                Swal.fire({
                    icon: 'success',
                    title: 'Dueño actualizado',
                    text: data.mensaje,
                    timer: 1800,
                    showConfirmButton: false
                });
            } catch {
                this.mostrarMensaje('#mensajeEditarDueno', 'Error de comunicación con el servidor.', 'danger');
            }
        },

        async mostrarMascotasDeDueno(idDueno, nombreDueno) {
            $('#tituloNombreDueno').text(nombreDueno);
            $('#enlaceAdministrarMascotas').attr('href', `/Mascota?idDueno=${idDueno}`);
            $('#contenedorMascotasDueno').html('<p class="text-muted mb-0">Cargando mascotas...</p>');

            bootstrap.Modal.getOrCreateInstance(document.getElementById('modalMascotasDueno')).show();

            try {
                const res = await fetch(`/Mascota/ObtenerPorDueno/${idDueno}`);
                if (!res.ok) {
                    throw new Error();
                }

                const mascotas = await res.json();
                if (!mascotas.length) {
                    $('#contenedorMascotasDueno').html(
                        '<div class="alert alert-info mb-0"><i class="bi bi-info-circle me-2"></i>Este dueño no tiene mascotas registradas actualmente.</div>'
                    );
                    return;
                }

                const filas = mascotas.map((m) => `
                    <tr>
                        <td>${m.idMascota}</td>
                        <td class="fw-semibold">${escaparHtml(m.nombre)}</td>
                        <td><span class="badge rounded-pill text-bg-light border">${escaparHtml(m.especie)}</span></td>
                        <td>${m.edad} ${m.edad === 1 ? 'año' : 'años'}</td>
                        <td>
                            <a href="/Cita?idMascota=${m.idMascota}" class="btn btn-sm btn-outline-primary">
                                <i class="bi bi-clipboard2-pulse me-1"></i>Historial (${m.cantidadCitas})
                            </a>
                        </td>
                    </tr>`).join('');

                $('#contenedorMascotasDueno').html(`
                    <div class="table-responsive p-0">
                        <table class="table table-hover align-middle mb-0">
                            <thead>
                                <tr>
                                    <th>ID</th>
                                    <th>Nombre</th>
                                    <th>Especie</th>
                                    <th>Edad</th>
                                    <th>Historial</th>
                                </tr>
                            </thead>
                            <tbody>${filas}</tbody>
                        </table>
                    </div>`);
            } catch {
                $('#contenedorMascotasDueno').html(
                    '<div class="alert alert-danger mb-0">No se pudieron cargar las mascotas del dueño.</div>'
                );
            }
        },

        confirmarEliminar(id) {
            Swal.fire({
                title: '¿Eliminar dueño?',
                text: 'Solo se puede eliminar un dueño si ya no tiene mascotas registradas.',
                icon: 'warning',
                showCancelButton: true,
                confirmButtonColor: '#dc3545',
                cancelButtonColor: '#6c757d',
                confirmButtonText: 'Sí, eliminar',
                cancelButtonText: 'Cancelar'
            }).then((result) => {
                if (result.isConfirmed) {
                    this.eliminarDueno(id);
                }
            });
        },

        async eliminarDueno(id) {
            try {
                const res = await fetch(`/Dueno/EliminarDueno/${id}`, {
                    method: 'DELETE'
                });
                const data = await res.json();

                if (!res.ok || !data.esCorrecto) {
                    Swal.fire({
                        icon: 'warning',
                        title: 'Operación bloqueada',
                        text: data.mensaje || 'No se pudo eliminar el dueño.'
                    });
                    return;
                }

                this.tabla.ajax.reload(null, false);
                Swal.fire({
                    icon: 'success',
                    title: 'Eliminado',
                    text: data.mensaje,
                    timer: 1800,
                    showConfirmButton: false
                });
            } catch {
                Swal.fire({
                    icon: 'error',
                    title: 'Error',
                    text: 'Ocurrió un error al intentar eliminar el dueño.'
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

    $(document).ready(() => DuenoUI.init());
})();
