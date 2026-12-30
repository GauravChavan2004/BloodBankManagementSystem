
namespace BloodBankManagementSystem.Services.Interfaces
{
    public interface IActivityLogService
    {
        Task LogAsync(
            string action,
            string description,
            string module,
            string? entityName = null,
            string? entityId = null,
            bool isSuccessful = true
        );
    }
}
