using AntDesign;
using AquaSolution.Client.Modals.KPI.QuaterCalculated;
using AquaSolution.Client.Services;
using AquaSolution.Shared.CommonDto;
using AquaSolution.Shared.KPI.QuaterCalculated;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System.Net.Http.Json;


namespace AquaSolution.Client.Pages.KPI.QuaterCalculated
{
    public partial class QuaterCalculatedManagement : IDisposable
    {

        #region Declaration
        [Inject] private HttpClient Http { get; set; }
        [Inject] private ItsmRealtimeClientService Realtime { get; set; } = default!;
        private IDisposable? _realtimeSub;
        private List<QuaterCalculatedDto> DataSource = new();
        private Table<QuaterCalculatedDto> tableRef;
        private QuaterCalculatedModal quaterCalculatedModal;
        #endregion
        #region Innit
        protected override async Task OnInitializedAsync()
        {
            await LoadData();
            _realtimeSub = Realtime.Subscribe(async () =>
            {
                await LoadData();
                await InvokeAsync(StateHasChanged);
            }, ItsmRealtimeTopics.KpiQuarterCalculated);
        }

        public void Dispose()
        {
            _realtimeSub?.Dispose();
        }
        private async Task LoadData()
        {
            var result = await Http.GetFromJsonAsync<List<QuaterCalculatedDto>>("api/QuarterCalculated/get-list");

            if (result is not null)
            {
                DataSource = result;
            }
            else
            {
                DataSource = new();
            }

            StateHasChanged();
        }
        #endregion
        #region Actions
        private async Task CreatedAsync()
        {

            await quaterCalculatedModal.ShowModal();
        }
        private async Task EditAsync(QuaterCalculatedDto QuaterCalculatedDto)
        {
            await quaterCalculatedModal.ShowModal(true, QuaterCalculatedDto);
        }
        private async Task DeleteAsync(QuaterCalculatedDto QuaterCalculatedDto)
        {
            var confirm = await JS.InvokeAsync<bool>("confirm", "Bạn có chắc chắn muốn xóa không?");
            if (!confirm)
                return;
            var response = await Http.DeleteAsync($"api/QuarterCalculated/delete/{QuaterCalculatedDto.Id}");

            if (response.IsSuccessStatusCode)
            {
                await LoadData();
                await Message.Success("Deleted successfully");
            }
            else
            {
                await Message.Error("An unexpected error occurred");
            }
        }

        #endregion
      
    }
}
