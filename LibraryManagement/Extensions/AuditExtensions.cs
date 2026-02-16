using LibraryManagement.Models;
using LibraryManagement.Application.Interfaces;

namespace LibraryManagement.Extensions;
public static class AuditExtensions
{

    public static void SetCreateAudit(this Base entity, IAuditServices auditService, Guid? userId = null)
    {
        auditService.SetCreateAuditFields(entity, userId);
    }
    
    public static void SetUpdateAudit(this Base entity, IAuditServices auditService, Guid? userId = null)
    {
        auditService.SetUpdateAuditFields(entity, userId);
    }

    public static void SetAudit(this Base entity, IAuditServices auditService, Guid? userId = null)
    {
        auditService.SetAuditFields(entity, userId);
    }
}