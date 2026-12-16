using AquaSolution.Client.Modals.Administration;
using AquaSolution.Client.Services;
using AquaSolution.Shared.CommonDto;
using AquaSolution.Shared.Menus;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;

namespace AquaSolution.Client.Pages.Administration
{
    public partial class MenuManagerment : IDisposable
    {
        #region Declaration
        [Inject] private ItsmRealtimeClientService Realtime { get; set; } = default!;
        private IDisposable? _realtimeSub;
        List<MenuDto>? Menus = new();
        private CreatedMenuModal? createdMenuModal;
        private CreatedPagesModal? createdPagesModal;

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
            var menuTree = await HttpClient.GetFromJsonAsync<List<MenuDto>>($"api/Menu/GetAllMenu");
            Menus = menuTree;
        }
        private Task CreatedMenu()
        {
            createdMenuModal?.ShowModal();
            return Task.CompletedTask;
        }
 
        private Task CreatedPage(MenuDto menuDto)
        {
            createdPagesModal?.ShowModal(menuDto.Id);
            return Task.CompletedTask;
        }

    }
}
