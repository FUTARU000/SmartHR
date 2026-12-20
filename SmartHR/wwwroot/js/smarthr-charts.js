// ---------------------------------------------------------------
// SmartHR charts (Chart.js)
//
// Any <canvas data-chart="bar|hbar|line"> is drawn from its attributes:
//   data-labels='["Jan 2026", ...]'  data-values='[3, 5, ...]'
//   data-format="number|currency|percent"  data-label="Jours d'absence"
// Colors come from the theme (--hr-chart, --hr-muted, --hr-border), and
// charts are redrawn when the light/dark mode changes.
// ---------------------------------------------------------------
(function () {
    if (typeof Chart === "undefined") return;

    var charts = [];

    function css(name) {
        return getComputedStyle(document.documentElement).getPropertyValue(name).trim();
    }

    function formatter(format) {
        var nf = new Intl.NumberFormat("fr-FR", { maximumFractionDigits: 2 });
        if (format === "currency") {
            var mad = new Intl.NumberFormat("fr-FR", { maximumFractionDigits: 0 });
            return function (v) { return mad.format(v) + " MAD"; };
        }
        if (format === "percent") return function (v) { return nf.format(v) + " %"; };
        return function (v) { return nf.format(v); };
    }

    function draw(canvas) {
        var type = canvas.dataset.chart;
        var labels = JSON.parse(canvas.dataset.labels || "[]");
        var values = JSON.parse(canvas.dataset.values || "[]");
        var fmt = formatter(canvas.dataset.format);
        var horizontal = type === "hbar";

        var color = css("--hr-chart");
        var muted = css("--hr-muted");
        var grid = css("--hr-border");
        var surface = css("--hr-surface");
        var ink = css("--hr-ink");

        var dataset = {
            label: canvas.dataset.label || "",
            data: values,
            backgroundColor: color,
            borderColor: color,
            hoverBackgroundColor: css("--hr-primary-hover"),
            borderWidth: type === "line" ? 2 : 0,
            borderRadius: type === "line" ? 0 : 4,
            borderSkipped: "start",
            maxBarThickness: 28,
            pointRadius: type === "line" ? 4 : 0,
            pointHoverRadius: 6,
            pointBackgroundColor: color,
            pointBorderColor: surface,
            pointBorderWidth: 2,
            cubicInterpolationMode: "monotone", // smooth, never draws values that are not in the data
            fill: false
        };

        var valueAxis = {
            // Bars start at zero; a line shows the trend within its own range.
            beginAtZero: type !== "line",
            grace: type === "line" ? "10%" : 0,
            grid: { color: grid, drawTicks: false },
            border: { display: false },
            ticks: { color: muted, padding: 8, callback: function (v) { return fmt(v); }, precision: canvas.dataset.format === "number" ? 0 : undefined }
        };
        var categoryAxis = {
            grid: { display: false },
            border: { color: grid },
            ticks: { color: muted, padding: 6, autoSkip: true, maxRotation: 0 }
        };

        return new Chart(canvas, {
            type: type === "line" ? "line" : "bar",
            data: { labels: labels, datasets: [dataset] },
            options: {
                indexAxis: horizontal ? "y" : "x",
                responsive: true,
                maintainAspectRatio: false,
                interaction: { mode: "index", intersect: false },
                plugins: {
                    legend: { display: false },
                    tooltip: {
                        backgroundColor: surface,
                        titleColor: ink,
                        bodyColor: ink,
                        borderColor: grid,
                        borderWidth: 1,
                        padding: 10,
                        displayColors: false,
                        callbacks: {
                            label: function (ctx) {
                                var v = horizontal ? ctx.parsed.x : ctx.parsed.y;
                                return (dataset.label ? dataset.label + " : " : "") + fmt(v);
                            }
                        }
                    }
                },
                scales: horizontal ? { x: valueAxis, y: categoryAxis } : { x: categoryAxis, y: valueAxis },
                font: { family: getComputedStyle(document.body).fontFamily }
            }
        });
    }

    function drawAll() {
        charts.forEach(function (c) { c.destroy(); });
        charts = [];
        Chart.defaults.font.family = getComputedStyle(document.body).fontFamily;
        document.querySelectorAll("canvas[data-chart]").forEach(function (canvas) {
            charts.push(draw(canvas));
        });
    }

    drawAll();

    // Redraw with the new colors when dark mode is switched.
    new MutationObserver(drawAll).observe(document.documentElement, {
        attributes: true,
        attributeFilter: ["data-bs-theme"]
    });
})();
