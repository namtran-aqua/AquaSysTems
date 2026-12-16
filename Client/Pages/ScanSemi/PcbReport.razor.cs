using AntDesign;
using AquaSolution.Client.Common.ExcelHelper;
using AquaSolution.Client.Services;
using AquaSolution.Shared.CommonDto;
using AquaSolution.Shared.SemiReport;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Org.BouncyCastle.Bcpg;
using System.Net.Http.Json;

namespace AquaSolution.Client.Pages.ScanSemi
{
    public partial class PcbReport : IDisposable
    {

        #region Declaration
        [Inject] private HttpClient? Http { get; set; }
        [Inject] private ItsmRealtimeClientService Realtime { get; set; } = default!;
        private List<PcbReportDto>? _pcb = new();
        private List<PcbReportDto>? _pcbFilter = new();
        private IDisposable? _realtimeSub;
        [Inject] NavigationManager NavigationManager { get; set; }
        private bool _isLoading = true;
        private bool _isInitialized;
        #endregion
        #region Innit
        protected override async Task OnInitializedAsync()
        {
            if (_isInitialized) return;
            _isInitialized = true;

            await LoadData();
            SignalRReload();
        }
        private void SignalRReload()
        {
            _realtimeSub?.Dispose();
            _realtimeSub = Realtime.Subscribe(async () =>
            {
                await LoadData();
                await Search();
                await InvokeAsync(StateHasChanged);
            }, ItsmRealtimeTopics.PcbReport);
        }
        public void Dispose()
        {
            _realtimeSub?.Dispose();
        }
        private async Task LoadData()
        {
            _isLoading = true;

            try
            {
                var data = await Http.GetFromJsonAsync<List<PcbReportDto>>(
                    "api/pcbreport/get-all-pcb-data");

                _pcb = data ?? new List<PcbReportDto>();
                _pcbFilter = _pcb.ToList();
            }
            finally
            {
                _isLoading = false;
            }
        }
        #endregion

        #region Search
        private string? PcbCode { get; set; }
        private string? IntermediateCode { get; set; }
        private async Task HandleKeyDown(KeyboardEventArgs e)
        {
            if (e.Key == "Enter")
            {
                await Search();
            }
        }
        private void PcbCodeInputChanged(ChangeEventArgs e)
        {
            PcbCode = e.Value?.ToString();
        }
        private void IntermediateCodeInputChanged(ChangeEventArgs e)
        {
            IntermediateCode = e.Value?.ToString();
        }
        private Task Search()
        {
            try
            {
                var pcbCode = StringHelper.NormalizeText(PcbCode?.Trim());
                var intermediateCode = StringHelper.NormalizeText(IntermediateCode?.Trim());

                if (_pcb != null)
                {
                    var filtered = _pcb
                        .Where(x =>
                            (string.IsNullOrWhiteSpace(pcbCode) || (!string.IsNullOrEmpty(x.PcbCode) && StringHelper.NormalizeText(x.PcbCode).Contains(pcbCode))) &&
                            (string.IsNullOrWhiteSpace(intermediateCode) || (!string.IsNullOrEmpty(x.IntermediateCode) && StringHelper.NormalizeText(x.IntermediateCode).Contains(intermediateCode)))
                            )
                        .ToList();

                    if (string.IsNullOrWhiteSpace(pcbCode) &&
                        string.IsNullOrWhiteSpace(intermediateCode))
                    {
                        filtered = _pcb;
                    }

                    _pcbFilter = filtered;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi trong Search(): " + ex.Message);
            }

            return Task.CompletedTask;
        }
        private async Task Reset()
        {
            PcbCode = null;
            IntermediateCode = null;
            _pcbFilter = _pcb;
            _tableRef?.ReloadData();
            await InvokeAsync(StateHasChanged);
        }
        private Table<PcbReportDto>? _tableRef;
        #endregion
        #region Export
        private async Task ExportExcel()
        {
            try
            {
                var data = _pcbFilter;
                string[] excludeProperties = { "" };
                var excelBytes = ExcelFileGenerator.GenerateExcelFile(data, null, excludeProperties);
                await JS.InvokeVoidAsync("saveAsFileRoll", $"Report_{DateTime.Now:yyyyMMdd_HHmmss}.xls",
                    Convert.ToBase64String(excelBytes));

            }
            catch (System.Exception ex)
            {
                throw ex;
            }

        }
        #endregion

    }
}
