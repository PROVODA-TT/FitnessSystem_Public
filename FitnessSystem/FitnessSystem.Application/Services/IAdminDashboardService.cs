using FitnessSystem.Application.DTOs;

namespace FitnessSystem.Application.Services;

/// <summary>
/// Интерфейс сервиса для дашборда администратора
/// </summary>
public interface IAdminDashboardService
{
    Task<AdminDashboardDto> GetDashboardAsync();
    Task<List<ClientStatsDto>> GetClientStatsAsync();
    Task<List<RevenueByPeriodDto>> GetRevenueByPeriodAsync(DateTime start, DateTime end);
}

/// <summary>
/// Статистика по клиентам
/// </summary>
public class ClientStatsDto
{
    public DateTime Date { get; set; }
    public int NewClientsCount { get; set; }
    public int ActiveClientsCount { get; set; }
}

/// <summary>
/// Выручка по периодам
/// </summary>
public class RevenueByPeriodDto
{
    public DateTime Date { get; set; }
    public decimal Revenue { get; set; }
}
