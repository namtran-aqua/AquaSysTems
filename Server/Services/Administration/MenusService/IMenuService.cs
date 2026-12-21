using AquaSolution.Shared.CommonDto;
using AquaSolution.Shared.Menus;

namespace AquaSolution.Server.Services.Administration.MenusService
{

        public interface IMenuService
        {
            Task<List<MenuDto>> GetMenuTreeByUserId(Guid userId);
            Task<List<MenuDto>> GetAllMenuTree(bool includeInactive = true);
            Task<List<BaseDto>> GetAllMenu();
            Task<bool> CreatedMenu(HandleMenuDto handleMenuDto);
            Task<bool> UpdateMenu(HandleMenuDto handleMenuDto);
            Task<bool> ToggleMenuActive(Guid id, bool isActive);
        }
    
}
