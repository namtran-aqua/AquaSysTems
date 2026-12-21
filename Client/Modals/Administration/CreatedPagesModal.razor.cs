using AntDesign;
using AquaSolution.Shared.Menus;
using AquaSolution.Shared.Pages;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;

namespace AquaSolution.Client.Modals.Administration
{
    public partial class CreatedPagesModal
    {
        #region Declaration
        [Inject] private HttpClient Http { get; set; } = new();
        private bool IsModalVisible = false;
        private HandlePageDto HandlePageDto = new HandlePageDto();
        [Parameter] public EventCallback OnSave { get; set; }
        private Form<HandlePageDto> formRef = new();
        private bool _visible = false;
        private bool _isEditMode = false;
        private Guid MenuId { get; set; }
        private List<MenuDto> _menus = new();
        #endregion
        #region Innit 
        public void ShowModal(Guid menuId, List<MenuDto>? menus = null)
        {
            _isEditMode = false;
            MenuId = menuId;
            _menus = menus ?? new List<MenuDto>();
            IsModalVisible = true;
            HandlePageDto = new HandlePageDto
            {
                MenuId = menuId,
                IsActive = true
            };
            StateHasChanged();
        }

        public void ShowEditModal(PageDto page, Guid menuId, List<MenuDto>? menus = null)
        {
            _isEditMode = true;
            MenuId = menuId;
            _menus = menus ?? new List<MenuDto>();
            IsModalVisible = true;
            HandlePageDto = new HandlePageDto
            {
                Id = page.Id,
                MenuId = menuId,
                PageName = page.Name,
                URL = page.Url,
                Icon = page.Icon,
                Order = page.Order,
                Description = page.DesCription,
                IsActive = page.IsActive
            };
            StateHasChanged();
        }
        #endregion
        #region Action
        private async Task SaveAsync()
        {
            var valid = formRef.Validate();
            if (!valid ||
                string.IsNullOrWhiteSpace(HandlePageDto.PageName) ||
                string.IsNullOrWhiteSpace(HandlePageDto.URL))
            {
                if (string.IsNullOrWhiteSpace(HandlePageDto.PageName) || string.IsNullOrWhiteSpace(HandlePageDto.URL))
                {
                    await Message.Warning("Page Name and URL are required.");
                }
                return;
            }

            if (HandlePageDto.MenuId == Guid.Empty)
            {
                HandlePageDto.MenuId = MenuId;
            }

            HttpResponseMessage response;
            if (_isEditMode)
            {
                response = await Http.PutAsJsonAsync("api/page/update", HandlePageDto);
            }
            else
            {
                response = await Http.PostAsJsonAsync("api/page/create", HandlePageDto);
            }

            if (response.IsSuccessStatusCode)
            {
                await Message.Success(_isEditMode ? "Page updated successfully." : "Page created successfully.");
                IsModalVisible = false;
                await OnSave.InvokeAsync();
            }
            else
            {
                await Message.Error(_isEditMode ? "Failed to update Page." : "Failed to create Page.");
            }
        }
        private void Close()
        {
            IsModalVisible = false;
            StateHasChanged();
        }
        #endregion
    }
}
