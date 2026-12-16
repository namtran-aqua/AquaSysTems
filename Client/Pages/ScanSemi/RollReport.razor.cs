using AntDesign;
using AquaSolution.Client.Common.ExcelHelper;
using AquaSolution.Client.Services;
using AquaSolution.Shared.CommonDto;
using AquaSolution.Shared.SemiReport;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using System.Net.Http.Json;

namespace AquaSolution.Client.Pages.ScanSemi
{
    public partial class RollReport : IDisposable
    {

        #region Declaration
        [Inject] private HttpClient? Http { get; set; }
        [Inject] private ItsmRealtimeClientService Realtime { get; set; } = default!;
        private List<RollReportDto>? _roll = new();
        private List<RollReportDto>? _rollFilter = new();
        private IDisposable? _realtimeSub;
        [Inject] NavigationManager NavigationManager { get; set; }
        private bool _isLoading = true;
        private bool _isInitialized;
        private Guid PageId { get; set; }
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
            }, ItsmRealtimeTopics.RollReport);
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
                var data = await Http.GetFromJsonAsync<List<RollReportDto>>(
                    "api/rollreport/get-all-roll-data");

                _roll = data ?? new List<RollReportDto>();
                _rollFilter = _roll.ToList();
            }
            finally
            {
                _isLoading = false;
            }
        }
        #endregion

        #region Search
        private string? PackNo { get; set; }
        private async Task HandleKeyDown(KeyboardEventArgs e)
        {
            if (e.Key == "Enter")
            {
                await Search();
            }
        }
        private void PackNoInputChanged(ChangeEventArgs e)
        {
            PackNo = e.Value?.ToString();
        }
        private Task Search()
        {
            try
            {
                var packNo = StringHelper.NormalizeText(PackNo?.Trim());

                if (_roll != null)
                {
                    var filtered = _roll
                        .Where(x =>
                            (string.IsNullOrWhiteSpace(packNo) || (!string.IsNullOrEmpty(x.PackNo) && StringHelper.NormalizeText(x.PackNo).Contains(packNo)))                         )
                        .ToList();

                    if (string.IsNullOrWhiteSpace(packNo))
                    {
                        filtered = _roll;
                    }

                    _rollFilter = filtered;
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
            PackNo = null;
            _rollFilter = _roll;
            _tableRef?.ReloadData();
            await InvokeAsync(StateHasChanged);
        }
        private Table<RollReportDto>? _tableRef;
        #endregion
        #region Load Filter Data
        private async Task LoadDataFilterAsync()
        {
            //    if (Http != null)
            //    {
            //        _listDepartment = await Http.GetFromJsonAsync<List<DepartmentDto>>("api/department/get-all") ??
            //                          new List<DepartmentDto>();
            //        _departmentFilter = _listDepartment
            //            .Where(x => !string.IsNullOrWhiteSpace(x.Name)) // loại bỏ null/empty
            //            .Select(x => new TableFilter<string>
            //            {
            //                Text = x.Name,
            //                Value = x.Name,
            //                Selected = false
            //            })
            //            .ToArray();

            //        _listFactory = await Http.GetFromJsonAsync<List<FactoryDto>>("api/factory/get-all") ??
            //                       new List<FactoryDto>();
            //        _factoryFilter = _listFactory
            //            .Where(x => !string.IsNullOrWhiteSpace(x.Name))
            //            .Select(x => new TableFilter<string>
            //            {
            //                Text = x.Name,
            //                Value = x.Name,
            //                Selected = false
            //            })
            //            .ToArray();

            //        _listPosition = await Http.GetFromJsonAsync<List<PositionDto>>("api/position/get-all") ??
            //                        new List<PositionDto>();
            //    }

            //    _positionFilter = _listPosition
            //        .Where(x => !string.IsNullOrWhiteSpace(x.Name))
            //        .Select(x => new TableFilter<string>
            //        {
            //            Text = x.Name,
            //            Value = x.Name,
            //            Selected = false
            //        })
            //        .ToArray();
            //    if (_users != null)
            //        foreach (var user in _users)
            //        {
            //            user.FactoryName ??= string.Empty;
            //            user.DepartmentName ??= string.Empty;
            //            user.PositionName ??= string.Empty;
            //        }
        }
        #endregion
        #region Export
        private async Task ExportExcel()
        {
            try
            {
                var data = _rollFilter;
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
