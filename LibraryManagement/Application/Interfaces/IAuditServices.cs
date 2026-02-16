namespace LibraryManagement.Application.Interfaces;

public interface IAuditServices
{
    Guid GetCurrentUserId();
    void SetAuditFields(Models.Base entity, Guid? userId = null);
    void SetCreateAuditFields(Models.Base entity, Guid? userId = null);
    void SetUpdateAuditFields(Models.Base entity, Guid? userId = null);
}