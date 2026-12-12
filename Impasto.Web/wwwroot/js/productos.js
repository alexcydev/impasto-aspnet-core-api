(function () {
    const categoria = document.getElementById('IdCategoria');
    const grupoTamanio = document.getElementById('grupoTamanio');
    const tamanio = document.getElementById('IdTamanio');

    if (!categoria || !grupoTamanio || !tamanio) {
        return;
    }

    function actualizar() {
        const opcion = categoria.options[categoria.selectedIndex];
        const requiere = opcion && opcion.dataset.tieneTamanio === 'true';

        grupoTamanio.classList.toggle('d-none', !requiere);

        if (!requiere) {
            tamanio.value = '';
        }
    }

    categoria.addEventListener('change', actualizar);
    actualizar();
})();