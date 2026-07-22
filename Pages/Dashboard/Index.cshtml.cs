@page
@model TradinProJournal.Pages.Dashboard.IndexModel
@{
    ViewData["Title"] = "Trader Dashboard";
    
    // Null safety references
    var metrics = Model.Metrics ?? new TradinProJournal.Models.DashboardMetricsViewModel();
    var recentTrades = Model.RecentTrades ?? new List<TradinProJournal.Models.Trade>();
    var equityPoints = Model.EquityPoints ?? new List<TradinProJournal.Models.EquityPoint>();

    // Serialize Equity Data safely to JSON string
    var equityJson = System.Text.Json.JsonSerializer.Serialize(equityPoints, new System.Text.Json.JsonSerializerOptions { 
        PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase 
    });
}

<div class="d-flex justify-content-between align-items-center mb-4">
    <div>
        <h1 class="h3 fw-bold text-white mb-1">Dashboard Overview</h1>
        <p class="text-secondary small mb-0">Real-time performance metrics and trading summary.</p>
    </div>
    <div class="d-flex gap-2">
        <a asp-page="/Trades/Create" class="btn btn-primary d-flex align-items-center gap-2">
            <i class="fa-solid fa-plus"></i> Add Trade
        </a>
    </div>
</div>

<!-- Metrics Cards Row -->
<div class="row g-4 mb-4">
    <div class="col-xl-3 col-sm-6">
        <div class="card-custom h-100">
            <div class="d-flex justify-content-between align-items-start mb-2">
                <span class="text-secondary text-uppercase fs-7 fw-semibold">Net P&L</span>
                <div class="p-2 rounded-2 bg-dark text-primary">
                    <i class="fa-solid fa-wallet"></i>
                </div>
            </div>
            <h2 class="fw-bold mb-0 @(metrics.IsProfitable ? "text-success-custom" : "text-danger-custom")">
                @(metrics.NetPnL >= 0 ? "+" : "")@metrics.FormattedNetPnL
            </h2>
            <span class="text-secondary fs-7">Overall closed profit & loss</span>
        </div>
    </div>

    <div class="col-xl-3 col-sm-6">
        <div class="card-custom h-100">
            <div class="d-flex justify-content-between align-items-start mb-2">
                <span class="text-secondary text-uppercase fs-7 fw-semibold">Win Rate</span>
                <div class="p-2 rounded-2 bg-dark text-success-custom">
                    <i class="fa-solid fa-bullseye"></i>
                </div>
            </div>
            <h2 class="fw-bold text-white mb-0">@metrics.FormattedWinRate</h2>
            <span class="text-secondary fs-7">@metrics.WinningTrades Wins / @metrics.LosingTrades Losses</span>
        </div>
    </div>

    <div class="col-xl-3 col-sm-6">
        <div class="card-custom h-100">
            <div class="d-flex justify-content-between align-items-start mb-2">
                <span class="text-secondary text-uppercase fs-7 fw-semibold">Profit Factor</span>
                <div class="p-2 rounded-2 bg-dark text-info">
                    <i class="fa-solid fa-scale-balanced"></i>
                </div>
            </div>
            <h2 class="fw-bold text-white mb-0">@metrics.FormattedProfitFactor</h2>
            <span class="text-secondary fs-7">Gross profit / Gross loss</span>
        </div>
    </div>

    <div class="col-xl-3 col-sm-6">
        <div class="card-custom h-100">
            <div class="d-flex justify-content-between align-items-start mb-2">
                <span class="text-secondary text-uppercase fs-7 fw-semibold">Total Trades</span>
                <div class="p-2 rounded-2 bg-dark text-warning">
                    <i class="fa-solid fa-chart-bar"></i>
                </div>
            </div>
            <h2 class="fw-bold text-white mb-0">@metrics.TotalTrades</h2>
            <span class="text-secondary fs-7">Executed journal entries</span>
        </div>
    </div>
</div>

<!-- Charts Row -->
<div class="row g-4 mb-4">
    <div class="col-xl-8">
        <div class="card-custom h-100">
            <div class="d-flex justify-content-between align-items-center mb-4">
                <h5 class="fw-bold text-white mb-0"><i class="fa-solid fa-arrow-trend-up text-primary me-2"></i> Equity Growth</h5>
                <span class="badge bg-secondary bg-opacity-15 text-secondary">Live Performance</span>
            </div>
            <!-- Data Attribute for Safe Script Injection -->
            <div id="chartContainer" style="height: 300px; position: relative;" data-equity='@equityJson'>
                <canvas id="equityChart"></canvas>
            </div>
        </div>
    </div>
    
    <!-- Risk Metrics -->
    <div class="col-xl-4">
        <div class="card-custom h-100 d-flex flex-column justify-content-between">
            <div>
                <h5 class="fw-bold text-white mb-3"><i class="fa-solid fa-shield-halved text-warning me-2"></i> Risk Metrics</h5>
                
                <div class="mb-3">
                    <div class="d-flex justify-content-between text-secondary fs-7 mb-1">
                        <span>Max Drawdown</span>
                        <span class="text-danger-custom fw-bold">-$@metrics.MaxDrawdown.ToString("N2")</span>
                    </div>
                    <!-- Fixed Percentage calculation for Progress Bar -->
                    <div class="progress bg-dark" style="height: 6px;">
                        <div class="progress-bar bg-danger" role="progressbar" style="width: @(Math.Min(metrics.MaxDrawdownPercentage, 100))%"></div>
                    </div>
                </div>

                <div class="mb-3">
                    <div class="d-flex justify-content-between text-secondary fs-7 mb-1">
                        <span>Current Win Rate</span>
                        <span class="text-success-custom fw-bold">@metrics.FormattedWinRate</span>
                    </div>
                    <div class="progress bg-dark" style="height: 6px;">
                        <div class="progress-bar bg-success" role="progressbar" style="width: @(Math.Min(metrics.WinRate, 100))%"></div>
                    </div>
                </div>

                <div class="mb-3">
                    <div class="d-flex justify-content-between text-secondary fs-7 mb-1">
                        <span>Expectancy</span>
                        <span class="@(metrics.Expectancy >= 0 ? "text-success-custom" : "text-danger-custom") fw-bold">@metrics.FormattedExpectancy</span>
                    </div>
                </div>
            </div>

            <div class="p-3 rounded-2 bg-dark bg-opacity-50 border border-secondary border-opacity-25 mt-3">
                <div class="d-flex align-items-center gap-2 text-secondary small">
                    <i class="fa-solid fa-lightbulb text-warning"></i>
                    <span>Pro-tip: Maintain strict adherence to your risk-to-reward parameters on every trade session.</span>
                </div>
            </div>
        </div>
    </div>
</div>

<!-- Recent Trades Table -->
<div class="card-custom">
    <div class="d-flex justify-content-between align-items-center mb-4">
        <h5 class="fw-bold text-white mb-0"><i class="fa-solid fa-clock-rotate-left text-primary me-2"></i> Recent Trades</h5>
        <a asp-page="/Trades/Index" class="text-decoration-none text-primary fs-7 fw-semibold">View All Trades <i class="fa-solid fa-arrow-right ms-1"></i></a>
    </div>

    @if (!recentTrades.Any())
    {
        <div class="text-center py-5 text-secondary">
            <i class="fa-solid fa-folder-open fa-3x mb-3 opacity-50"></i>
            <p>No trades recorded yet. Start by adding your first trade entry.</p>
            <a asp-page="/Trades/Create" class="btn btn-sm btn-outline-primary">Add Trade Now</a>
        </div>
    }
    else
    {
        <div class="table-responsive">
            <table class="table table-custom align-middle">
                <thead>
                    <tr>
                        <th>Date</th>
                        <th>Symbol</th>
                        <th>Type</th>
                        <th>Entry</th>
                        <th>Exit</th>
                        <th>Net P&L</th>
                        <th>Status</th>
                        <th class="text-end">Actions</th>
                    </tr>
                </thead>
                <tbody>
                    @foreach (var trade in recentTrades)
                    {
                        var isOpen = trade.Status == TradinProJournal.Models.TradeStatus.Open;
                        <tr>
                            <td class="text-secondary small">@trade.EntryDate.ToString("yyyy-MM-dd HH:mm")</td>
                            <td class="fw-bold text-white">@trade.Symbol</td>
                            <td>
                                <span class="badge @(trade.Type == TradinProJournal.Models.TradeType.Buy ? "bg-primary bg-opacity-15 text-primary" : "bg-warning bg-opacity-15 text-warning")">
                                    @trade.Type
                                </span>
                            </td>
                            <td>$@trade.EntryPrice.ToString("N2")</td>
                            <td>@(trade.ExitPrice.HasValue ? $"${trade.ExitPrice.Value:N2}" : "-")</td>
                            <td class="fw-semibold @(isOpen ? "text-secondary" : (trade.NetPnL >= 0 ? "text-success-custom" : "text-danger-custom"))">
                                @if (isOpen)
                                {
                                    <span>-</span>
                                }
                                else
                                {
                                    @((trade.NetPnL >= 0 ? "+" : "") + trade.NetPnL.ToString("C"))
                                }
                            </td>
                            <td>
                                @if (trade.Status == TradinProJournal.Models.TradeStatus.Win)
                                {
                                    <span class="badge-win">Win</span>
                                }
                                else if (trade.Status == TradinProJournal.Models.TradeStatus.Loss)
                                {
                                    <span class="badge-loss">Loss</span>
                                }
                                else if (trade.Status == TradinProJournal.Models.TradeStatus.BreakEven)
                                {
                                    <span class="badge-breakeven">Break Even</span>
                                }
                                else
                                {
                                    <span class="badge bg-secondary bg-opacity-25 text-secondary">Open</span>
                                }
                            </td>
                            <td class="text-end">
                                <a asp-page="/Trades/Details" asp-route-id="@trade.Id" class="btn btn-sm btn-dark text-secondary" title="View Details">
                                    <i class="fa-solid fa-eye"></i>
                                </a>
                            </td>
                        </tr>
                    }
                </tbody>
            </table>
        </div>
    }
</div>

@section Scripts {
    <script>
        document.addEventListener('DOMContentLoaded', function () {
            const container = document.getElementById('chartContainer');
            const ctx = document.getElementById('equityChart');
            
            if (!container || !ctx) return;

            // Retrieve data safely from data-attribute
            let equityData = [];
            try {
                equityData = JSON.parse(container.getAttribute('data-equity') || '[]');
            } catch (e) {
                console.error("Failed to parse equity chart data", e);
            }

            if (!equityData || equityData.length === 0) {
                container.innerHTML = '<div class="d-flex align-items-center justify-content-center h-100 text-secondary">No equity curve data available.</div>';
                return;
            }

            const labels = equityData.map(p => new Date(p.date).toLocaleDateString());
            const dataValues = equityData.map(p => p.balance);

            new Chart(ctx.getContext('2d'), {
                type: 'line',
                data: {
                    labels: labels,
                    datasets: [{
                        label: 'Account Equity ($)',
                        data: dataValues,
                        borderColor: '#3b82f6',
                        backgroundColor: 'rgba(59, 130, 246, 0.08)',
                        borderWidth: 2.5,
                        fill: true,
                        tension: 0.3,
                        pointRadius: 3,
                        pointBackgroundColor: '#3b82f6'
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: {
                        legend: { display: false },
                        tooltip: {
                            mode: 'index',
                            intersect: false,
                            backgroundColor: '#111827',
                            titleColor: '#f9fafb',
                            bodyColor: '#9ca3af',
                            borderColor: '#374151',
                            borderWidth: 1
                        }
                    },
                    scales: {
                        x: {
                            grid: { display: false, drawBorder: false },
                            ticks: { color: '#9ca3af', font: { size: 11 } }
                        },
                        y: {
                            grid: { color: 'rgba(55, 65, 81, 0.3)', drawBorder: false },
                            ticks: { color: '#9ca3af', font: { size: 11 } }
                        }
                    }
                }
            });
        });
    </script>
}