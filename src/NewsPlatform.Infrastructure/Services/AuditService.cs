using System.Text.Json;
using NewsPlatform.Application.Services;
using NewsPlatform.Domain.Entities;
using NewsPlatform.Domain.Interfaces;

namespace NewsPlatform.Infrastructure.Services;

public class AuditService : IAuditService
{
    private readonly IUnitOfWork _unitOfWork;

    public AuditService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task LogAsync(Guid userId, string action, string entityType,
        Guid? entityId = null, object? oldValues = null, object? newValues = null,
        string? ipAddress = null, string? userAgent = null,
        CancellationToken cancellationToken = default)
    {
        var log = AuditLog.Create(
            userId, action, entityType, entityId,
            oldValues != null ? JsonSerializer.Serialize(oldValues) : null,
            newValues != null ? JsonSerializer.Serialize(newValues) : null,
            ipAddress, userAgent);

        await _unitOfWork.AuditLogs.AddAsync(log, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
