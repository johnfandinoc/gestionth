// =========================================================
// menu.js - Abre/cierra el menú flotante y marca la página actual
// Va en archivo aparte (no onclick en el HTML) para poder usar CSP
// =========================================================
$(function () {
    const $app = $('#app');

    // Abre (true) o cierra (false) el menú
    function menu(abrir) {
        $app.toggleClass('menu-abierto', abrir);
        $('#btnMenu').attr('aria-expanded', abrir); // accesibilidad
    }

    $('#btnMenu').on('click', () => menu(!$app.hasClass('menu-abierto')));
    $('#btnCerrarMenu, #menuFondo').on('click', () => menu(false));
    $(document).on('keydown', e => { if (e.key === 'Escape') menu(false); });

    // Marca el ítem de la página actual comparando la URL
    const ruta = location.pathname.toLowerCase();
    $('.menu-item').each(function () {
        const href = ($(this).attr('href') || '').toLowerCase();
        // "/" solo es actual si estamos exactamente en el inicio
        if ((href === '/' && ruta === '/') || (href !== '/' && ruta.startsWith(href))) {
            $(this).addClass('menu-actual');
        }
    });
});