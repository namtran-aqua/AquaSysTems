
using AquaSolution.Client.Modals.ManageMedicalRooms.WarehouseExports;
using AquaSolution.Client.Services;
using AquaSolution.Shared.CommonDto;
using AquaSolution.Shared.ManageMedicalRooms.WarehouseExports;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;

namespace AquaSolution.Client.Pages.ManageMedicalRooms.WarehouseExport
{
    public partial class WarehouseExport : IDisposable
    {
        #region Declaration
        [Inject] private HttpClient Http { get; set; }
        [Inject] private ItsmRealtimeClientService Realtime { get; set; } = default!;
        private IDisposable? _realtimeSub;
        private List<LoadWarehouseExportDto> _listWarehouseExport = new List<LoadWarehouseExportDto>();
        private WarehouseExportModal _warehouseExportModal { get; set; } = new();
        #endregion
        #region Innit
        protected override async Task OnInitializedAsync()
        {
            await LoadDataAsync();
            _realtimeSub = Realtime.Subscribe(LoadDataAsync, ItsmRealtimeTopics.WarehouseExport);
        }

        public void Dispose()
        {
            _realtimeSub?.Dispose();
        }
        private async Task LoadDataAsync()
        {
           _listWarehouseExport = await Http.GetFromJsonAsync<List<LoadWarehouseExportDto>>("api/WarehouseExport/get-all");
            await InvokeAsync(StateHasChanged);

        }
            #endregion
        #region Action
        private async Task ImportWarehouse()
        {
          await _warehouseExportModal.ShowModalAsync( new LoadWarehouseExportDto(),false);
        }
        private async Task View (LoadWarehouseExportDto loadWarehouseExport)
        {
           await _warehouseExportModal.ShowModalAsync(loadWarehouseExport, true);
        }
        #endregion
    }
}
