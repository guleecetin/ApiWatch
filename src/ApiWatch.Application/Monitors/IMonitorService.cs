using ApiWatch.Application.Monitors.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApiWatch.Application.Monitors
{
    public interface IMonitorService
    {

        Task<IReadOnlyList<MonitorResponse>> GetAllAsync(CancellationToken cancellationToken);
        Task<MonitorResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<MonitorResponse> CreateAsync(CreateMonitorRequest request, CancellationToken cancellationToken);
        Task<MonitorResponse?> UpdateAsync(Guid id, UpdateMonitorRequest request, CancellationToken cancellationToken);
        Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
        Task<IReadOnlyList<MonitorExecutionResponse>?> GetExecutionsAsync(Guid monitorId, int limit, CancellationToken cancellationToken);

    }
}
