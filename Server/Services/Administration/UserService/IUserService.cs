using AquaService.Shared.AuthModels;
using AquaSolution.Shared.Administration.UserManagements;
using AquaSolution.Shared.AuthModels;
using AquaSolution.Shared.CommonDto;
using AquaSolution.Shared.UserManagements;

namespace AquaSolution.Server.Services.Administration.UserService
{
    public interface IUserService
    {
        Task<LoginResponse?> LoginAsync(LoginRequest loginRequest);
        Task<UserPermissionSummaryDto> GetUserPermissionsAsync(Guid userId);
        Task<UserDto?> GetCurrentUserAsync(Guid userId);
        Task<List<UserDto?>> GetAllUser();
        Task LogoutAsync();
        Task<bool> CreatedAsync(CreatedAndUpdateUserDto createdUserDto);
        Task<bool> DeleteAsync(Guid userId);
        Task<bool> UpdateAsync(CreatedAndUpdateUserDto createdUserDto);
        Task<bool> UpdateHaveKpiAsync(Guid userId, bool haveKpi);
        Task<bool> ChangePasswordAsync(ChangePassRequest changePassRequest);
        Task<bool> ChangeAvataAsync(AvataDto avataDto);
        Task<List<UserContributerDto>> GetContributer();
        Task<List<UserSelectedDto>> LoadUserSelected();
        Task<bool> ResetPasswordAsync(ResetPassword request);
        Task<bool> SendOtpAsync(ForgotPasswordRequest request);
        Task<string> VerifyOtpAsync(VerifyOtpRequest request);
        Task<bool> ResetPasswordWithTokenAsync(ResetPasswordRequest request);
    }
}
