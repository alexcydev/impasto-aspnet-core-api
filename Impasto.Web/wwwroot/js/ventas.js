(function () {
    const app = document.getElementById('ventaApp');
    if (!app) return;

    const urlBuscar = app.dataset.urlBuscar;
    const urlRegistrar = app.dataset.urlRegistrar;
    const urlBoleta = app.dataset.urlBoleta;
    const urlLogin = app.dataset.urlLogin;

    const carrito = new Map(); // idProducto -> { id, nombre, precio, stock, cantidad }
    let estadoCliente = null;   // null | 'encontrado' | 'nuevo'

    const $ = (id) => document.getElementById(id);
    const dinero = (n) => 'S/ ' + n.toFixed(2);
    const redondear = (n) => Math.round((n + Number.EPSILON) * 100) / 100;

    function mostrarMensaje(texto, tipo) {
        const caja = $('mensaje');
        caja.textContent = texto;
        caja.className = 'alert alert-' + (tipo || 'danger');
    }

    function ocultarMensaje() {
        $('mensaje').className = 'alert d-none';
    }

    function totales() {
        let total = 0;
        carrito.forEach((i) => { total += i.precio * i.cantidad; });
        total = redondear(total);
        const subtotal = redondear(total / 1.18);
        return { total, subtotal, igv: redondear(total - subtotal) };
    }

    function pintarCarrito() {
        const cuerpo = $('cuerpoCarrito');
        cuerpo.innerHTML = '';

        carrito.forEach((item) => {
            const fila = document.createElement('tr');
            fila.dataset.id = item.id;

            const celdaNombre = document.createElement('td');
            celdaNombre.textContent = item.nombre;

            const celdaCant = document.createElement('td');
            celdaCant.className = 'text-nowrap';
            celdaCant.innerHTML =
                '<button type="button" class="btn btn-sm btn-outline-secondary btn-menos">-</button> ' +
                '<span class="mx-1"></span> ' +
                '<button type="button" class="btn btn-sm btn-outline-secondary btn-mas">+</button>';
            celdaCant.querySelector('span').textContent = item.cantidad;

            const celdaImporte = document.createElement('td');
            celdaImporte.className = 'text-end';
            celdaImporte.textContent = dinero(item.precio * item.cantidad);

            const celdaQuitar = document.createElement('td');
            celdaQuitar.innerHTML = '<button type="button" class="btn btn-sm btn-outline-danger btn-quitar">&times;</button>';

            fila.append(celdaNombre, celdaCant, celdaImporte, celdaQuitar);
            cuerpo.appendChild(fila);
        });

        const hayItems = carrito.size > 0;
        $('tablaCarrito').classList.toggle('d-none', !hayItems);
        $('carritoVacio').classList.toggle('d-none', hayItems);

        const t = totales();
        $('txtSubtotal').textContent = dinero(t.subtotal);
        $('txtIgv').textContent = dinero(t.igv);
        $('txtTotal').textContent = dinero(t.total);
        actualizarVuelto();
    }

    function actualizarVuelto() {
        const recibido = parseFloat($('montoRecibido').value);
        const t = totales().total;
        const vuelto = isNaN(recibido) ? 0 : Math.max(0, redondear(recibido - t));
        $('txtVuelto').textContent = dinero(vuelto);
    }

    // ---- Productos ----
    $('buscarProducto').addEventListener('input', function () {
        const texto = this.value.trim().toLowerCase();
        document.querySelectorAll('#tablaProductos tbody tr').forEach((fila) => {
            const visible = fila.dataset.nombre.toLowerCase().includes(texto);
            fila.classList.toggle('d-none', !visible);
        });
    });

    $('tablaProductos').addEventListener('click', function (e) {
        const boton = e.target.closest('.btn-agregar');
        if (!boton) return;

        const fila = boton.closest('tr');
        const id = parseInt(fila.dataset.id, 10);
        const stock = parseInt(fila.dataset.stock, 10);
        const maximo = Math.min(20, stock);
        const existente = carrito.get(id);

        ocultarMensaje();

        if (existente) {
            if (existente.cantidad >= maximo) {
                mostrarMensaje('No hay más unidades disponibles de ' + existente.nombre + ' (máximo ' + maximo + ').', 'warning');
                return;
            }
            existente.cantidad++;
        } else {
            carrito.set(id, {
                id: id,
                nombre: fila.dataset.nombre,
                precio: parseFloat(fila.dataset.precio),
                stock: stock,
                cantidad: 1
            });
        }
        pintarCarrito();
    });

    // ---- Carrito ----
    $('cuerpoCarrito').addEventListener('click', function (e) {
        const fila = e.target.closest('tr');
        if (!fila) return;
        const item = carrito.get(parseInt(fila.dataset.id, 10));
        if (!item) return;

        ocultarMensaje();

        if (e.target.closest('.btn-mas')) {
            if (item.cantidad < Math.min(20, item.stock)) {
                item.cantidad++;
            } else {
                mostrarMensaje('No hay más unidades disponibles de ' + item.nombre + '.', 'warning');
            }
        } else if (e.target.closest('.btn-menos')) {
            item.cantidad--;
            if (item.cantidad <= 0) carrito.delete(item.id);
        } else if (e.target.closest('.btn-quitar')) {
            carrito.delete(item.id);
        } else {
            return;
        }
        pintarCarrito();
    });

    // ---- Pago ----
    $('metodoPago').addEventListener('change', function () {
        $('grupoEfectivo').classList.toggle('d-none', this.value !== 'Efectivo');
    });
    $('montoRecibido').addEventListener('input', actualizarVuelto);

    // ---- Cliente ----
    function reiniciarCliente() {
        estadoCliente = null;
        $('infoCliente').textContent = '';
        $('datosClienteNuevo').classList.add('d-none');
        $('nombres').value = '';
        $('apellidos').value = '';
    }

    $('dni').addEventListener('input', function () {
        this.value = this.value.replace(/\D/g, '');
        reiniciarCliente();
    });

    async function buscarCliente() {
        const dni = $('dni').value.trim();
        ocultarMensaje();

        if (!/^\d{8}$/.test(dni)) {
            mostrarMensaje('El DNI debe tener 8 dígitos.');
            return;
        }

        const respuesta = await fetch(urlBuscar + '?dni=' + encodeURIComponent(dni));

        if (respuesta.status === 401) {
            window.location.href = urlLogin;
            return;
        }

        const datos = await respuesta.json();

        if (!datos.exito) {
            mostrarMensaje(datos.mensaje || 'No se pudo buscar el cliente.');
            return;
        }

        if (datos.encontrado) {
            estadoCliente = 'encontrado';
            $('datosClienteNuevo').classList.add('d-none');
            $('infoCliente').textContent = 'Cliente: ' + datos.nombres + ' ' + datos.apellidos;
        } else {
            estadoCliente = 'nuevo';
            $('datosClienteNuevo').classList.remove('d-none');
            $('infoCliente').textContent = 'DNI no registrado: ingrese nombres y apellidos.';
        }
    }

    $('btnBuscarCliente').addEventListener('click', buscarCliente);

    // ---- Registrar ----
    $('btnRegistrar').addEventListener('click', async function () {
        ocultarMensaje();

        if (carrito.size === 0) {
            mostrarMensaje('Agregue al menos un producto.');
            return;
        }

        const t = totales();
        const metodo = $('metodoPago').value;
        let montoRecibido = null;

        if (metodo === 'Efectivo') {
            montoRecibido = parseFloat($('montoRecibido').value);
            if (isNaN(montoRecibido) || montoRecibido < t.total) {
                mostrarMensaje('El monto recibido debe ser igual o mayor al total.');
                return;
            }
        }

        const dni = $('dni').value.trim();

        if (dni) {
            if (!/^\d{8}$/.test(dni)) {
                mostrarMensaje('El DNI debe tener 8 dígitos.');
                return;
            }
            if (estadoCliente === null) {
                await buscarCliente();
                if (estadoCliente === null) return;
                if (estadoCliente === 'nuevo') {
                    mostrarMensaje('Complete nombres y apellidos del cliente y vuelva a registrar.', 'warning');
                    return;
                }
            }
            if (estadoCliente === 'nuevo' && (!$('nombres').value.trim() || !$('apellidos').value.trim())) {
                mostrarMensaje('Ingrese nombres y apellidos del cliente.');
                return;
            }
        }

        const cuerpo = {
            tipoAtencion: $('tipoAtencion').value,
            metodoPago: metodo,
            montoRecibido: montoRecibido,
            dni: dni || null,
            nombres: estadoCliente === 'nuevo' ? $('nombres').value.trim() : null,
            apellidos: estadoCliente === 'nuevo' ? $('apellidos').value.trim() : null,
            items: Array.from(carrito.values()).map((i) => ({ idProducto: i.id, cantidad: i.cantidad }))
        };

        const token = document.querySelector('input[name="__RequestVerificationToken"]').value;
        this.disabled = true;

        try {
            const respuesta = await fetch(urlRegistrar, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken': token
                },
                body: JSON.stringify(cuerpo)
            });

            if (respuesta.status === 401) {
                window.location.href = urlLogin;
                return;
            }

            const datos = await respuesta.json();

            if (!datos.exito) {
                mostrarMensaje(datos.mensaje || 'La venta no pudo registrarse.');
                this.disabled = false;
                return;
            }

            if (datos.numeroBoleta) {
                window.location.href = urlBoleta + '/' + datos.idVenta;
            } else {
                mostrarMensaje('Venta registrada. Total: ' + dinero(datos.total), 'success');
                setTimeout(function () { window.location.reload(); }, 1800);
            }
        } catch (error) {
            mostrarMensaje('No se pudo conectar con el servidor.');
            this.disabled = false;
        }
    });

    pintarCarrito();
})();
