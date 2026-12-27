window.renderEnrollmentChart = (canvasId, dataPoints) => {
    const ctx = document.getElementById(canvasId);
    if (!ctx) return;

    // Destroy previous instance if it exists to avoid duplicate charts
    if (ctx._chartInstance) ctx._chartInstance.destroy();

    const labels = [];
    for (let i = 5; i >= 0; i--) {
        const d = new Date();
        d.setMonth(d.getMonth() - i);
        labels.push(d.toLocaleString('default', { month: 'short', year: '2-digit' }));
    }

    const gradient = ctx.getContext('2d').createLinearGradient(0, 0, 0, 300);
    gradient.addColorStop(0, 'rgba(99,102,241,0.85)');
    gradient.addColorStop(1, 'rgba(139,92,246,0.25)');

    ctx._chartInstance = new Chart(ctx, {
        type: 'bar',
        data: {
            labels,
            datasets: [{
                label: 'New Enrollments',
                data: dataPoints,
                backgroundColor: gradient,
                borderRadius: 10,
                borderSkipped: false,
                borderColor: 'rgba(99,102,241,0)',
                hoverBackgroundColor: 'rgba(99,102,241,1)'
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            animation: { duration: 900, easing: 'easeOutQuart' },
            plugins: {
                legend: { display: false },
                tooltip: {
                    backgroundColor: '#1E293B',
                    titleColor: '#94A3B8',
                    bodyColor: '#fff',
                    padding: 12,
                    cornerRadius: 10,
                    callbacks: {
                        label: ctx => ` ${ctx.parsed.y} enrollment${ctx.parsed.y !== 1 ? 's' : ''}`
                    }
                }
            },
            scales: {
                x: {
                    grid: { display: false },
                    ticks: { color: '#94A3B8', font: { size: 12, weight: '600' } },
                    border: { display: false }
                },
                y: {
                    beginAtZero: true,
                    ticks: { precision: 0, color: '#94A3B8', font: { size: 11 } },
                    grid: { color: 'rgba(226,232,240,0.6)', drawBorder: false },
                    border: { display: false }
                }
            }
        }
    });
};