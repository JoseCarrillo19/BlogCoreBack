using BlogCoreBack.Application.DTOs.Admin;

namespace BlogCoreBack.Application.Interfaces.Admin;

public interface IDashboardService
{
    Task<DashboardDto> ObtenerResumenAsync();
}
