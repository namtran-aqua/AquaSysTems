using AntDesign;
using AquaSolution.Client.Modals.ManageMedicalRooms.ReportInventory;
using AquaSolution.Client.Services;
using AquaSolution.Shared.CommonDto;
using AquaSolution.Shared.ManageMedicalRooms.Inventories;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using System.Net.Http.Json;

namespace AquaSolution.Client.Pages.ManageMedicalRooms.Inventories
{
    public partial class Inventory : IDisposable
    {
        #region Declaration
        [Inject] private HttpClient Http { get; set; }
        [Inject] private ItsmRealtimeClientService Realtime { get; set; } = default!;
        private IDisposable? _realtimeSub;
        private List<InventoryDto> _listInventory = new ();
        private List<InventoryDto> _listInventoryFilter = new ();
        private ReportInventoryModal reportInventoryModal;
        private Table<InventoryDto> tableRef;
        #endregion
        #region Innit
        protected override async Task OnInitializedAsync()
        {
            await LoadDataAsync();
            _realtimeSub = Realtime.Subscribe(async () =>
            {
                await LoadDataAsync();
                if (!string.IsNullOrWhiteSpace(ProductName))
                    await Search();
            }, ItsmRealtimeTopics.Inventory);
        }

        public void Dispose()
        {
            _realtimeSub?.Dispose();
        }
        private async Task LoadDataAsync()
        {
            _listInventory = await Http.GetFromJsonAsync<List<InventoryDto>>("api/Inventory/get-all-list");
            _listInventoryFilter =_listInventory;
            await InvokeAsync(StateHasChanged);
        }
        #endregion
        #region Action
        private async Task ExportReportMonth()
        {
            await reportInventoryModal.ShowModal();
        }
        #endregion
        #region Search
        private async Task HandleKeyDown(KeyboardEventArgs e)
        {
            if (e.Key == "Enter")
            {
                await Search();
            }
        }
        private string? ProductName { get; set; }
        private void ProductNameChange(ChangeEventArgs e)
        {
            ProductName = e.Value?.ToString();
        }
        private async Task Search()
        {
            var productName = StringHelper.NormalizeText(ProductName?.Trim());
            var filtered = _listInventory
                .Where(x =>
                    (string.IsNullOrWhiteSpace(productName) ||
                    (!string.IsNullOrEmpty(x.ProductName) && 
                    StringHelper.NormalizeText(x.ProductName).Contains(productName)))
                )
                .ToList();

            if (string.IsNullOrWhiteSpace(productName))
            {
                filtered = _listInventory;
            }
           // _listInventory= filtered;
            _listInventoryFilter = filtered;
        }

        private async Task Reset()
        {
            ProductName = null;
            _listInventoryFilter = _listInventory;
            tableRef?.ReloadData();
            await InvokeAsync(StateHasChanged);
        }
        #endregion
    }
}
