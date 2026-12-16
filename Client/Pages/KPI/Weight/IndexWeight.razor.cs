using AntDesign;
using AquaSolution.Client.Modals.KPI.IndexWeight;
using AquaSolution.Client.Services;
using AquaSolution.Shared.CommonDto;
using AquaSolution.Shared.Enum;
using AquaSolution.Shared.Enum.KPIType;
using AquaSolution.Shared.KPI.IndexWeight;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;


namespace AquaSolution.Client.Pages.KPI.Weight
{
    public partial class IndexWeight : IDisposable
    {

        #region Declaration
        [Inject] private HttpClient Http { get; set; }
        [Inject] private ItsmRealtimeClientService Realtime { get; set; } = default!;
        private IDisposable? _realtimeSub;
        private List<PositionType> ListPositionType = new List<PositionType>();
        private List<IndexWeightDto> DataSource = new();
        private IndexWeightModal indexWeightModal = new();
        #endregion
        #region Innit
        protected override async Task OnInitializedAsync()
        {
            await LoadData();
            await GetEnum();
            _realtimeSub = Realtime.Subscribe(async () =>
            {
                await LoadData();
                await InvokeAsync(StateHasChanged);
            }, ItsmRealtimeTopics.KpiIndexWeight);
        }

        public void Dispose()
        {
            _realtimeSub?.Dispose();
        }
        private async Task LoadData()
        {
            var result = await Http.GetFromJsonAsync<List<IndexWeightDto>>("api/IndexWeight/index-weight");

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
        #region Load Data
        private async Task GetEnum()
        {
            ListPositionType = Enum.GetValues(typeof(PositionType))
                    .Cast<PositionType>()
                    .ToList(); 
        }
        #endregion
        #region Actions
        private async Task CreatedAsync(PositionType type)
        {
            await indexWeightModal.ShowModal(
                 IsEdit: true,
                 indexWeightDto: null,
                 positionType: type
             );
        }
        #endregion

    }
}
