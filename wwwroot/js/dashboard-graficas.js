// Funciones que usan las gráficas del dashboard (BlazorExpress.ChartJS las llama por nombre desde C#).
(function () {
    const graficas = window.blazorexpress && window.blazorexpress.chartjs;
    if (!graficas || !graficas.registerFunction) {
        console.error('dashboard-graficas.js debe cargarse después de blazorexpress.chartjs.js');
        return;
    }

    const numero = new Intl.NumberFormat('es-DO', { maximumFractionDigits: 0 });

    const corto = (valor) => {
        const n = Number(valor) || 0;
        const abs = Math.abs(n);
        if (abs >= 1e6) return (n / 1e6).toFixed(1).replace(/\.0$/, '') + 'M';
        if (abs >= 1e3) return (n / 1e3).toFixed(1).replace(/\.0$/, '') + 'K';
        return numero.format(n);
    };

    // Valor de un punto sin importar el tipo de gráfica (barras horizontales, dona, polar...).
    const valor = (ctx) => {
        const p = ctx.parsed;
        if (typeof p === 'number') return p;
        if (p && typeof p.r === 'number') return p.r;
        return ctx.chart.options.indexAxis === 'y' ? p.x : p.y;
    };

    const degradado = (rgb) => (context) => {
        const { ctx, chartArea } = context.chart;
        if (!chartArea) return `rgba(${rgb}, 0.15)`;
        const g = ctx.createLinearGradient(0, chartArea.top, 0, chartArea.bottom);
        g.addColorStop(0, `rgba(${rgb}, 0.35)`);
        g.addColorStop(1, `rgba(${rgb}, 0)`);
        return g;
    };

    graficas.registerFunction('dleonEjeMoneda', (v) => 'RD$ ' + corto(v));
    graficas.registerFunction('dleonEjeNumero', (v) => corto(v));
    graficas.registerFunction('dleonTooltipMoneda', (ctx) => `${ctx.dataset.label}: RD$ ${numero.format(valor(ctx))}`);
    graficas.registerFunction('dleonTooltipUnidades', (ctx) => `${ctx.label}: ${numero.format(valor(ctx))} uds.`);
    graficas.registerFunction('dleonTooltipVentas', (ctx) => `${ctx.dataset.label}: ${numero.format(valor(ctx))}`);
    graficas.registerFunction('dleonDegradadoNaranja', degradado('214, 106, 32'));
    graficas.registerFunction('dleonDegradadoOscuro', degradado('43, 43, 43'));
})();
