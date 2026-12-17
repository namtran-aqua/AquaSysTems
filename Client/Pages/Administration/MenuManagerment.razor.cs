using AntDesign;
using AquaSolution.Client.Modals.Administration;
using AquaSolution.Client.Services;
using AquaSolution.Shared.CommonDto;
using AquaSolution.Shared.Menus;
using AquaSolution.Shared.Pages;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;

namespace AquaSolution.Client.Pages.Administration
{
    public partial class MenuManagerment : IDisposable
    {
        #region Declaration
        [Inject] private ItsmRealtimeClientService Realtime { get; set; } = default!;
        [Inject] private IMessageService Message { get; set; } = default!;
        private IDisposable? _realtimeSub;
        List<MenuDto>? Menus = new();
        private CreatedMenuModal? createdMenuModal;
        private CreatedPagesModal? createdPagesModal;
        private string _statusFilter = "ALL";
        private readonly HashSet<Guid> _togglingMenuIds = new();
        private readonly HashSet<Guid> _togglingPageIds = new();

        private IEnumerable<MenuDto> FilteredMenus => (Menus ?? Enumerable.Empty<MenuDto>())
            .Where(m => _statusFilter switch
            {
                "ACTIVE" => m.IsActive,
                "HIDDEN" => !m.IsActive,
                _ => true
            });

        #endregion
        protected override async Task OnInitializedAsync()
        {
            await LoadMenu();
            _realtimeSub = Realtime.Subscribe(async () =>
            {
                await LoadMenu();
                await InvokeAsync(StateHasChanged);
            }, ItsmRealtimeTopics.Menus);
        }

        public void Dispose()
        {
            _realtimeSub?.Dispose();
        }
        private async Task LoadMenu()
        {
            var menuTree = await HttpClient.GetFromJsonAsync<List<MenuDto>>("api/Menu/GetAllMenu?includeInactive=true");
            Menus = menuTree;
        }
        private Task CreatedMenu()
        {
            createdMenuModal?.ShowModal();
            return Task.CompletedTask;
        }

        private Task EditMenu(MenuDto menuDto)
        {
            createdMenuModal?.ShowEditModal(menuDto);
            return Task.CompletedTask;
        }

        private Task CreatedPage(MenuDto menuDto)
        {
            createdPagesModal?.ShowModal(menuDto.Id, Menus);
            return Task.CompletedTask;
        }

        private Task EditPage(PageDto pageDto, Guid menuId)
        {
            createdPagesModal?.ShowEditModal(pageDto, menuId, Menus);
            return Task.CompletedTask;
        }

        private async Task ToggleMenuActiveAsync(MenuDto menuDto, bool isActive)
        {
            if (!_togglingMenuIds.Add(menuDto.Id))
                return;

            try
            {
                var response = await HttpClient.PutAsync($"api/Menu/toggle-active/{menuDto.Id}?isActive={isActive}", null);
                if (response.IsSuccessStatusCode)
                {
                    menuDto.IsActive = isActive;
                    await Message.Success(isActive ? $"Đã hiện menu \"{menuDto.Name}\"." : $"Đã ẩn menu \"{menuDto.Name}\".");
                }
                else
                {
                    await Message.Error("Không thể cập nhật trạng thái hiển thị menu.");
                }
            }
            catch
            {
                await Message.Error("Lỗi kết nối khi cập nhật trạng thái menu.");
            }
            finally
            {
                _togglingMenuIds.Remove(menuDto.Id);
            }
        }

        private async Task TogglePageActiveAsync(PageDto pageDto, bool isActive)
        {
            if (!_togglingPageIds.Add(pageDto.Id))
                return;

            try
            {
                var response = await HttpClient.PutAsync($"api/Page/toggle-active/{pageDto.Id}?isActive={isActive}", null);
                if (response.IsSuccessStatusCode)
                {
                    pageDto.IsActive = isActive;
                    await Message.Success(isActive ? $"Đã hiện trang \"{pageDto.Name}\"." : $"Đã ẩn trang \"{pageDto.Name}\".");
                }
                else
                {
                    await Message.Error("Không thể cập nhật trạng thái hiển thị trang.");
                }
            }
            catch
            {
                await Message.Error("Lỗi kết nối khi cập nhật trạng thái trang.");
            }
            finally
            {
                _togglingPageIds.Remove(pageDto.Id);
            }
        }

    }
}
