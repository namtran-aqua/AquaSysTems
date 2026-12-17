using AquaSolution.Shared.CommonDto;
using AquaSolution.Shared.Pages;

namespace AquaSolution.Server.Services.Administration.PageManagement
{
    public interface IPageService
    {
        Task<Guid>GetPageByURL(string url);
        Task<List<BaseDto>>GetPagesByMenu(Guid menuId);
        Task<bool>CreatedPage(HandlePageDto handlePageDto);
        Task<bool> UpdatePage(HandlePageDto handlePageDto);
        Task<bool> TogglePageActive(Guid id, bool isActive);
        Task<List<BaseDto>>GetAllPage();
    }
}
