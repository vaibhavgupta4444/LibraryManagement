using System.Security.Claims;
using LibraryManagement.Application.Interfaces;

namespace LibraryManagement.Application.Services;

public class AuditService : IAuditServices
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuditService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid GetCurrentUserId()
    {
        var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (string.IsNullOrEmpty(userIdClaim))
        {
            userIdClaim = _httpContextAccessor.HttpContext?.Session?.GetString("UserId");
        }

        if (Guid.TryParse(userIdClaim, out var userId))
        {
            return userId;
        }

        return Guid.Empty;
    }

    public void SetAuditFields(Models.Base entity, Guid? userId = null)
    {
        var currentUserId = userId ?? GetCurrentUserId();
        var now = DateTime.UtcNow;

        if (entity.Id == Guid.Empty || entity.CreatedAt == default)
        {
            SetCreateAuditFields(entity, currentUserId);
        }
        else
        {
            SetUpdateAuditFields(entity, currentUserId);
        }
    }

    public void SetCreateAuditFields(Models.Base entity, Guid? userId = null)
    {
        var currentUserId = userId ?? GetCurrentUserId();
        var now = DateTime.UtcNow;

        entity.CreatedAt = now;
        entity.UpdatedAt = now;
        entity.CreatedBy = currentUserId;
        entity.UpdatedBy = currentUserId;
    }

    public void SetUpdateAuditFields(Models.Base entity, Guid? userId = null)
    {
        var currentUserId = userId ?? GetCurrentUserId();
        
        entity.UpdatedAt = DateTime.UtcNow;
        entity.UpdatedBy = currentUserId;
    }
}