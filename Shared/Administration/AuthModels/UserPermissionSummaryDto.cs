namespace AquaSolution.Shared.AuthModels
{
    public class UserPermissionSummaryDto
    {
        public bool IsAdmin { get; set; }
        public List<string> Roles { get; set; } = new();
        public List<string> Permissions { get; set; } = new();
    }
}
