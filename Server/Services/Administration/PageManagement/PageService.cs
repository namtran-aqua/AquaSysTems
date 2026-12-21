using AquaSolution.Data.Data.Entities.Admin;
using AquaSolution.Data.Repositories;
using AquaSolution.Shared.CommonDto;
using AquaSolution.Shared.Pages;
using System.Security.Claims;

namespace AquaSolution.Server.Services.Administration.PageManagement
{
    public class PageService : IPageService
    {
        private readonly IRepository<Page> _pageRepo;
        public PageService( IRepository<Page> pageRepo )
        {
            _pageRepo = pageRepo;
        }
        public async Task<Guid> GetPageByURL(string url)
        {
            string fullPath = "/" + url.TrimStart('/'); ;
            var listPage = await _pageRepo.WhereAsync( x => x.Url.Trim() == fullPath.Trim() );
            if( listPage.Count==0)
            {
                return Guid.Empty;
            }

            var pageId = listPage.First().Id;
           return pageId;
        }

        public async Task<List<BaseDto>> GetPagesByMenu(Guid menuId)
        {
            var pages = await _pageRepo.GetQueryableAsync();
            var data = from page in pages  where page.MenuId == menuId 
                       select new BaseDto
                       {
                           Id = page.Id,
                           Name = page.Name,
                       };
            var dataReturn = data.ToList(); 

            return dataReturn;
        }
        private static string NormalizeUrl(string? url)
        {
            return "/" + (url ?? string.Empty).Trim().TrimStart('/');
        }

        public async Task<bool> CreatedPage(HandlePageDto handlePageDto)
        {
            var maxOrder = await _pageRepo.GetMaxAsync(m => m.Order) ?? 0;
            var page = new Page
            {
                Id = Guid.NewGuid(),
                MenuId = handlePageDto.MenuId,
                Name = handlePageDto.PageName.Trim(),
                Url = NormalizeUrl(handlePageDto.URL),
                Order = handlePageDto.Order ?? (maxOrder + 1),
                Icon = handlePageDto.Icon?.Trim(),
                Description = handlePageDto.Description?.Trim(),
                IsActive = handlePageDto.IsActive
            };
            await _pageRepo.InsertAsync(page);
            return await _pageRepo.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdatePage(HandlePageDto handlePageDto)
        {
            if (handlePageDto.Id == Guid.Empty ||
                string.IsNullOrWhiteSpace(handlePageDto.PageName) ||
                string.IsNullOrWhiteSpace(handlePageDto.URL))
            {
                return false;
            }

            var page = await _pageRepo.GetByIdAsync(handlePageDto.Id);
            if (page == null)
                return false;

            page.MenuId = handlePageDto.MenuId != Guid.Empty ? handlePageDto.MenuId : page.MenuId;
            page.Name = handlePageDto.PageName.Trim();
            page.Url = NormalizeUrl(handlePageDto.URL);
            page.Icon = handlePageDto.Icon?.Trim();
            page.Order = handlePageDto.Order;
            page.Description = handlePageDto.Description?.Trim();
            page.IsActive = handlePageDto.IsActive;

            await _pageRepo.SaveChangesAsync();
            return true;
        }

        public async Task<bool> TogglePageActive(Guid id, bool isActive)
        {
            if (id == Guid.Empty)
                return false;

            var page = await _pageRepo.GetByIdAsync(id);
            if (page == null)
                return false;

            page.IsActive = isActive;
            await _pageRepo.SaveChangesAsync();
            return true;
        }

        public async Task<List<BaseDto>> GetAllPage()
        {
           var pages = await _pageRepo.GetQueryableAsync();
            var data = from page in pages
                       orderby page.Order
                       select new BaseDto
                       {
                           Id = page.Id,
                           Name = page.Name,
                       };
            var dataReturn = data.ToList();
            return dataReturn;
        }
    }
}
