using ApiWatch.Application.Monitors;
using ApiWatch.Application.Monitors.Dtos;
using ApiWatch.Domain.Entities;
using ApiWatch.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ApiWatch.Infrastructure.Monitors
{
    public sealed class MonitorService : IMonitorService
    {
        private readonly ApiWatchDbContext _db;
        private readonly TimeProvider _timeProvider;

        public MonitorService(ApiWatchDbContext db, TimeProvider timeProvider)
        {
            _db = db;
            _timeProvider = timeProvider;
        }

        public async Task<IReadOnlyList<MonitorResponse>> GetAllAsync(CancellationToken cancellationToken)
        {
            var monitors = await _db.Monitors
                .AsNoTracking()
                .Include(m => m.Assertions)
                .OrderBy(m => m.CreatedAt)
                .ToListAsync(cancellationToken);

            return monitors.Select(ToResponse).ToList();
        }

        public async Task<MonitorResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            var monitor = await _db.Monitors
                .AsNoTracking()
                .Include(m => m.Assertions)
                .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

            return monitor is null ? null : ToResponse(monitor);
        }

        public async Task<MonitorResponse> CreateAsync(CreateMonitorRequest request, CancellationToken cancellationToken)
        {
            var now = _timeProvider.GetUtcNow();

            var monitor = new ApiMonitor
            {
                Id = Guid.CreateVersion7(),
                OrganizationId = Guid.Empty, // TODO: Aşama 4'te giriş yapan kullanıcının organizasyonu gelecek
                Name = request.Name.Trim(),
                Url = request.Url.Trim(),
                Method = request.Method,
                IntervalSeconds = request.IntervalSeconds,
                TimeoutMs = request.TimeoutMs,
                Enabled = true,
                NextRunAt = now,
                CreatedAt = now,
                Assertions = ToAssertionEntities(request.Assertions)
            };

            _db.Monitors.Add(monitor);
            await _db.SaveChangesAsync(cancellationToken);

            return ToResponse(monitor);
        }

        public async Task<MonitorResponse?> UpdateAsync(Guid id, UpdateMonitorRequest request, CancellationToken cancellationToken)
        {
            var monitor = await _db.Monitors
                .Include(m => m.Assertions)
                .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

            if (monitor is null)
            {
                return null;
            }

            var wasEnabled = monitor.Enabled;

            monitor.Name = request.Name.Trim();
            monitor.Url = request.Url.Trim();
            monitor.Method = request.Method;
            monitor.IntervalSeconds = request.IntervalSeconds;
            monitor.TimeoutMs = request.TimeoutMs;
            monitor.Enabled = request.Enabled;
            monitor.Assertions.Clear();
            monitor.Assertions.AddRange(ToAssertionEntities(request.Assertions));
            // Kapalı bir monitör tekrar açıldıysa beklemeden hemen çalışsın
            if (!wasEnabled && request.Enabled)
            {
                monitor.NextRunAt = _timeProvider.GetUtcNow();
            }

            await _db.SaveChangesAsync(cancellationToken);

            return ToResponse(monitor);
        }

        public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            var affectedRows = await _db.Monitors
                .Where(m => m.Id == id)
                .ExecuteDeleteAsync(cancellationToken);

            return affectedRows > 0;
        }


        public async Task<IReadOnlyList<MonitorExecutionResponse>?> GetExecutionsAsync(Guid monitorId, int limit, CancellationToken cancellationToken)
        {
            var monitorExists = await _db.Monitors
                .AnyAsync(m => m.Id == monitorId, cancellationToken);

            if (!monitorExists)
            {
                return null;
            }

            return await _db.Executions
                .AsNoTracking()
                .Where(e => e.MonitorId == monitorId)
                .OrderByDescending(e => e.StartedAt)
                .Take(limit)
                .Select(e => new MonitorExecutionResponse(
                    e.Id,
                    e.StartedAt,
                    e.DurationMs,
                    e.StatusCode,
                    e.IsSuccess,
                    e.ErrorMessage))
                .ToListAsync(cancellationToken);
        }
        private static MonitorResponse ToResponse(ApiMonitor m) => new(
    m.Id,
    m.Name,
    m.Url,
    m.Method,
    m.IntervalSeconds,
    m.TimeoutMs,
    m.Enabled,
    m.NextRunAt,
    m.CreatedAt,
    m.Assertions.Select(ToAssertionResponse).ToList());

        private static AssertionResponse ToAssertionResponse(MonitorAssertion a) => new(
            a.Id,
            a.Type,
            a.JsonPath,
            a.Operator,
            a.ExpectedValue);

        private static List<MonitorAssertion> ToAssertionEntities(IReadOnlyList<AssertionRequest>? requests) =>
            requests?
                .Select(r => new MonitorAssertion
                {
                    Type = r.Type,
                    JsonPath = r.JsonPath?.Trim(),
                    Operator = r.Operator,
                    ExpectedValue = r.ExpectedValue.Trim()
                })
                .ToList()
            ?? new List<MonitorAssertion>();

    }
}