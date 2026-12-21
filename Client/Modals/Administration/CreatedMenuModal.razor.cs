using AntDesign;
using AquaSolution.Shared.Enum;
using AquaSolution.Shared.Menus;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;

namespace AquaSolution.Client.Modals.Administration
{
    public partial class CreatedMenuModal
    {
        #region Declaration
        [Inject] private HttpClient Http { get; set; } = new();
        private bool IsModalVisible = false;
        private HandleMenuDto HandleMenuDto = new HandleMenuDto();
        [Parameter] public EventCallback OnSave { get; set; }
        private Form<HandleMenuDto> formRef = new();
        private bool _visible = false;
        private bool _isEditMode = false;
        #endregion
        #region Innit 
        public void ShowModal()
        {
            _isEditMode = false;
            IsModalVisible = true;
            HandleMenuDto = new HandleMenuDto
            {
                IsActive = true
            };
            StateHasChanged();
        }

        public void ShowEditModal(MenuDto menu)
        {
            _isEditMode = true;
            IsModalVisible = true;
            HandleMenuDto = new HandleMenuDto
            {
                Id = menu.Id,
                Name = menu.Name,
                Icon = menu.Icon,
                Order = menu.Order,
                IsActive = menu.IsActive,
                Action = PermissionActionType.View,
                Type = PermissionType.Menu
            };
            StateHasChanged();
        }
        #endregion
        #region Action
        private async Task SaveAsync()
        {
            var valid = formRef.Validate();
            if (!valid || string.IsNullOrWhiteSpace(HandleMenuDto.Name))
            {
                if (string.IsNullOrWhiteSpace(HandleMenuDto.Name))
                {
                    await Message.Warning("Menu Name is required.");
                }
                return;
            }

            HandleMenuDto.Action = PermissionActionType.View;
            HandleMenuDto.Type = PermissionType.Menu;

            HttpResponseMessage response;
            if (_isEditMode)
            {
                response = await Http.PutAsJsonAsync("api/menu/update", HandleMenuDto);
            }
            else
            {
                response = await Http.PostAsJsonAsync("api/menu/create", HandleMenuDto);
            }

            if (response.IsSuccessStatusCode)
            {
                await Message.Success(_isEditMode ? "Menu updated successfully." : "Menu created successfully.");
                IsModalVisible = false;
                await OnSave.InvokeAsync();
            }
            else
            {
                await Message.Error(_isEditMode ? "Failed to update Menu." : "Failed to create Menu.");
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
