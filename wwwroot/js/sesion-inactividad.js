// Cierre de sesión por inactividad.
// - La última actividad se guarda en localStorage, así cuenta la actividad de todas las pestañas
//   y también se respeta si el usuario cierra el navegador y vuelve más tarde.
// - Un minuto antes del cierre se muestra un aviso con cuenta regresiva (modal #modalInactividad).
// - Mientras hay actividad se avisa al servidor cada pocos minutos para renovar la cookie.
// Los minutos se configuran en Components/Shared/CierreSesion.razor.
(function () {
    const CLAVE_ACTIVIDAD = 'dleon:ultimaActividad';
    const CLAVE_CIERRE = 'dleon:sesionCerrada';
    const URL_MANTENER = '/Account/MantenerSesion';
    const CADA_CUANTO_RENOVAR = 5 * 60 * 1000;

    let ultimaRenovacion = 0;
    let ultimoGuardado = 0;
    let cerrando = false;

    const formulario = () => document.getElementById('form-cerrar-sesion');
    const leerActividad = () => Number(localStorage.getItem(CLAVE_ACTIVIDAD)) || 0;

    function configuracion(form) {
        return {
            limite: Number(form.dataset.minutosInactividad || 30) * 60 * 1000,
            aviso: Number(form.dataset.segundosAviso || 60) * 1000
        };
    }

    function registrarActividad(forzar) {
        const ahora = Date.now();
        // Se guarda como mucho cada 5 segundos para no escribir en cada movimiento del mouse.
        if (!forzar && ahora - ultimoGuardado < 5000) return;
        ultimoGuardado = ahora;
        localStorage.setItem(CLAVE_ACTIVIDAD, String(ahora));

        if (ahora - ultimaRenovacion > CADA_CUANTO_RENOVAR && formulario()) {
            ultimaRenovacion = ahora;
            fetch(URL_MANTENER, { method: 'GET', credentials: 'same-origin', cache: 'no-store' }).catch(() => { });
        }
    }

    function modalAviso() {
        const elemento = document.getElementById('modalInactividad');
        return elemento && window.bootstrap ? bootstrap.Modal.getOrCreateInstance(elemento) : null;
    }

    function cerrarSesion(motivo) {
        const form = formulario();
        if (!form || cerrando) return;
        cerrando = true;
        form.querySelector('input[name="motivo"]').value = motivo;
        localStorage.setItem(CLAVE_CIERRE, `${motivo}:${Date.now()}`);
        localStorage.removeItem(CLAVE_ACTIVIDAD);
        form.submit();
    }

    function formatear(ms) {
        const segundos = Math.max(0, Math.ceil(ms / 1000));
        return `${Math.floor(segundos / 60)}:${String(segundos % 60).padStart(2, '0')}`;
    }

    function revisar() {
        const form = formulario();
        if (!form) {
            // En el login se reinicia el contador para la próxima sesión. Otras páginas sin el
            // formulario (por ejemplo, las que usan LandingLayout) no tocan el contador.
            if (location.pathname.toLowerCase().startsWith('/account/login')) {
                localStorage.removeItem(CLAVE_ACTIVIDAD);
                cerrando = false;
            }
            return;
        }

        if (!leerActividad()) registrarActividad(true);

        const { limite, aviso } = configuracion(form);
        const restante = limite - (Date.now() - leerActividad());
        const modal = modalAviso();
        const visible = document.getElementById('modalInactividad')?.classList.contains('show');

        if (restante <= 0) {
            cerrarSesion('inactividad');
        } else if (restante <= aviso) {
            const cuenta = document.getElementById('sesion-cuenta-regresiva');
            if (cuenta) cuenta.textContent = formatear(restante);
            if (!visible) modal?.show();
        } else if (visible) {
            modal?.hide();
        }
    }

    // Con el aviso abierto, mover el mouse no cuenta: hay que confirmar con el botón.
    function alInteractuar() {
        if (document.getElementById('modalInactividad')?.classList.contains('show')) return;
        registrarActividad(false);
    }

    ['mousemove', 'mousedown', 'keydown', 'wheel', 'scroll', 'touchstart'].forEach(evento =>
        document.addEventListener(evento, alInteractuar, { passive: true, capture: true }));

    document.addEventListener('click', (e) => {
        if (e.target.closest('#btn-seguir-conectado')) {
            ultimaRenovacion = 0; // renueva también la cookie en el servidor
            registrarActividad(true);
            modalAviso()?.hide();
        }
    });

    // Si la sesión se cierra en otra pestaña, esta también sale.
    window.addEventListener('storage', (e) => {
        if (e.key === CLAVE_CIERRE && e.newValue && formulario() && !cerrando) {
            cerrando = true;
            const motivo = e.newValue.split(':')[0] === 'inactividad' ? 'inactividad' : 'salida';
            window.location.href = `/Account/Login?motivo=${motivo}`;
        }
    });

    // Al volver a la pestaña (o reabrir el navegador) se revisa enseguida.
    document.addEventListener('visibilitychange', () => { if (!document.hidden) revisar(); });

    // Al entrar al sistema se revisa si la última actividad guardada ya venció.
    function iniciar() {
        const form = formulario();
        if (form) {
            const { limite } = configuracion(form);
            const ultima = leerActividad();
            if (ultima && Date.now() - ultima >= limite) {
                cerrarSesion('inactividad');
                return;
            }
        }
        revisar();
    }

    if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', iniciar);
    else iniciar();
    setInterval(revisar, 1000);
})();
