using AntDesign;
using AntDesign.TableModels;
using AquaSolution.Client.Common;
using AquaSolution.Client.Common.ExcelHelper;
using AquaSolution.Client.Modals.KPI.KPISubmit;
using AquaSolution.Client.Services;
using AquaSolution.Shared.CommonDto;
using AquaSolution.Shared.Enum;
using AquaSolution.Shared.ITSuport.RequestSuport;
using AquaSolution.Shared.KPI.KPISubmit;
using AquaSolution.Shared.KPI.KPITasks;
using AquaSolution.Shared.KPI.Result;
using AquaSolution.Shared.UserManagements;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.JSInterop;
using System.Net.Http.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AquaSolution.Client.Pages.KPI.ResultKPI
{
    public partial class ResultKPI : IDisposable
    {
        #region Declaration
        [Inject] private HttpClient Http { get; set; }
        [Inject] private ItsmRealtimeClientService Realtime { get; set; } = default!;
        private IDisposable? _realtimeSub;
        private List<ViewResultKpiDto> DataSource { get; set; }
        private List<ViewResultKpiDto> DataFilter { get; set; }
        private ApprovalTaskModal ApprovalTaskModal = new ApprovalTaskModal();
        private UserDto? CurrenUser { get; set; }

        private sealed class PeriodSelectOption<T>
        {
            public T Value { get; set; } = default!;
            public string Label { get; set; } = string.Empty;
        }

        private int? SelectedYear { get; set; }
        private string SelectedPeriodType { get; set; } = "ALL";
        private int? SelectedPeriodValue { get; set; }

        private List<PeriodSelectOption<int?>> _yearOptions = new();
        private readonly List<PeriodSelectOption<string>> _periodTypeOptions = new()
        {
            new() { Value = "ALL", Label = "Tất cả kỳ" },
            new() { Value = "MONTH", Label = "Tháng (Month)" },
            new() { Value = "QUARTER", Label = "Quý (Quarter)" },
            new() { Value = "HALFYEAR", Label = "Bán niên (HalfYear)" },
            new() { Value = "YEAR", Label = "Cả năm (Year)" }
        };
        private List<PeriodSelectOption<int?>> _periodValueOptions = new();
        #endregion
        #region Init
        protected override async Task OnInitializedAsync()
        {
            await LoadCurrenUser();
            await LoadData();
            _realtimeSub = Realtime.Subscribe(async () =>
            {
                await LoadData();
                await InvokeAsync(StateHasChanged);
            }, ItsmRealtimeTopics.KpiResult);
        }

        public void Dispose()
        {
            _realtimeSub?.Dispose();
        }
        private async Task LoadCurrenUser()
        {
            if (Http != null)
            {
                var currenUserClass = new CurrenUser(Http, AuthStateProvider);
                CurrenUser = await currenUserClass.LoadCurrenUser();
            }
        }
        private async Task LoadData()
        {
            var result = await Http.GetFromJsonAsync<List<ViewResultKpiDto>>("api/KPISubmit/get-result-kpi");
            var filtered = new List<ViewResultKpiDto>();
            if (result is not null)
            {
                if (CurrenUser.Roles.Any(x => x.Name == "Admin") || CurrenUser.Roles.Any(x => x.Name == "HR"))
                {
                    filtered = result;
                }
                else
                {
                    if (CurrenUser.DepartmentId != null && CurrenUser.FactoryId != null)
                    {
                        filtered = result
                            .Where(x => x.FactoryId == CurrenUser.FactoryId
                                     && x.DepartmentId == CurrenUser.DepartmentId)
                            .ToList();
                    }
                    else if (CurrenUser.FactoryId != null)
                    {
                        filtered = result
                            .Where(x => x.FactoryId == CurrenUser.FactoryId)
                            .ToList();
                    }
                }
                DataSource = filtered.OrderBy(x => x.Year).ThenBy(x => GetSortPriority(x)).ToList();
            }
            else
            {
                DataSource = new();
            }
            _yearOptions = DataSource
                .Where(x => x.Year.HasValue && x.Year.Value > 0)
                .Select(x => x.Year!.Value)
                .Distinct()
                .OrderByDescending(y => y)
                .Select(y => new PeriodSelectOption<int?> { Value = y, Label = $"Năm {y}" })
                .ToList();

            ApplyFilters();
            //add Filter
            // Filter tháng
            _monthFilter = DataSource
                .Where(x => x.Month.HasValue && x.Month.Value > 0)
                .Select(x => new TableFilter<int?>
                {
                    Text = $"Month {x.Month}",
                    Value = x.Month,
                    Selected = false
                })
                .GroupBy(f => f.Value)
                .Select(g => g.First())
                .ToArray();

            // Filter quý
            _quaterFilter = DataSource
                .Where(x => x.Quarter.HasValue && x.Quarter.Value > 0)
                .Select(x => new TableFilter<int?>
                {
                    Text = $"Quarter {x.Quarter}",
                    Value = x.Quarter,
                    Selected = false
                })
                .GroupBy(f => f.Value)
                .Select(g => g.First())
                .ToArray();

            // Filter nửa năm
            _halfYearFilter = DataSource
                .Where(x => x.HalfYear.HasValue && x.HalfYear.Value > 0)
                .Select(x => new TableFilter<int?>
                {
                    Text = $"HalfYear {x.HalfYear}",
                    Value = x.HalfYear,
                    Selected = false
                })
                .GroupBy(f => f.Value)
                .Select(g => g.First())
                .ToArray();

            // Filter năm
            _yearFilter = DataSource
                .Where(x => x.Year.HasValue && x.Year.Value > 0)
                .Select(x => new TableFilter<int?>
                {
                    Text = $"Year {x.Year}",
                    Value = x.Year,
                    Selected = false
                })
                .GroupBy(f => f.Value)
                .Select(g => g.First())
                .ToArray();

            //---------
            StateHasChanged();
        }
        TableFilter<int?>[] _monthFilter = Array.Empty<TableFilter<int?>>();
        TableFilter<int?>[] _quaterFilter = Array.Empty<TableFilter<int?>>();
        TableFilter<int?>[] _halfYearFilter = Array.Empty<TableFilter<int?>>();
        TableFilter<int?>[] _yearFilter = Array.Empty<TableFilter<int?>>();
        private Table<ViewResultKpiDto>? _tableRef;

        private int GetSortPriority(ViewResultKpiDto x)
        {
            var month = x.Month ?? 0;

            if (month >= 1 && month <= 3) return month;
            if (x.Quarter == 1) return 10;
            if (month >= 4 && month <= 6) return month + 10;
            if (x.Quarter == 2) return 20;
            if (x.HalfYear == 1) return 30;
            if (month >= 7 && month <= 9) return month + 30;
            if (x.Quarter == 3) return 40;
            if (month >= 10 && month <= 12) return month + 40;
            if (x.Quarter == 4) return 60;
            if (x.HalfYear == 2) return 70;

            return 999;
        }
        #endregion
        #region Action
        private async Task ViewAsync(ViewResultKpiDto viewResultKpiDto)
        {
            var approvalInfo = new ApprovalInfo();
            approvalInfo.SubmitId = viewResultKpiDto.SubmitId;
            await ApprovalTaskModal.ShowModalAsync(approvalInfo, true);
        }
        private async Task ExportExcel()
        {
            try
            {
                var selectedMonths = _monthFilter.Where(f => f.Selected).Select(f => f.Value).ToList();
                var selectedQuarters = _quaterFilter.Where(f => f.Selected).Select(f => f.Value).ToList();
                var selectedHalfYears = _halfYearFilter.Where(f => f.Selected).Select(f => f.Value).ToList();
                var selectedYears = _yearFilter.Where(f => f.Selected).Select(f => f.Value).ToList();
                var filteredData = (DataFilter ?? new List<ViewResultKpiDto>()).Where(row =>
                    (selectedMonths.Count == 0 || (row.Month.HasValue && selectedMonths.Contains(row.Month.Value))) &&
                    (selectedQuarters.Count == 0 || (row.Quarter.HasValue && selectedQuarters.Contains(row.Quarter.Value))) &&
                    (selectedHalfYears.Count == 0 || (row.HalfYear.HasValue && selectedHalfYears.Contains(row.HalfYear.Value))) &&
                    (selectedYears.Count == 0 || (row.Year.HasValue && selectedYears.Contains(row.Year.Value)))
                ).ToList();

                var periodTag = SelectedPeriodType switch
                {
                    "MONTH" => SelectedPeriodValue.HasValue ? $"M{SelectedPeriodValue}" : "Month",
                    "QUARTER" => SelectedPeriodValue.HasValue ? $"Q{SelectedPeriodValue}" : "Quarter",
                    "HALFYEAR" => SelectedPeriodValue.HasValue ? $"H{SelectedPeriodValue}" : "HalfYear",
                    "YEAR" => "Year",
                    _ => "All"
                };
                var yearTag = SelectedYear.HasValue ? $"{SelectedYear}" : "AllYears";
                string[] excludeProperties = { "SubmitId", "DepartmentId", "FactoryId", "kPITotalScoreType" };
                var excelBytes = ExcelFileGenerator.GenerateExcelFile(filteredData, null, excludeProperties);
                await JS.InvokeVoidAsync("saveAsFile", $"KPIResult_{periodTag}_{yearTag}_{DateTime.Now:yyyyMMdd_HHmmss}.xls",
                    Convert.ToBase64String(excelBytes));

            }
            catch (System.Exception ex)
            {
                throw ex;
            }

        }
        #endregion
        #region Search
        private async Task Reset()
        {
            WorkDayId = null;
            FullName = null;
            SelectedYear = null;
            SelectedPeriodType = "ALL";
            SelectedPeriodValue = null;
            _periodValueOptions = new();
            await LoadData();
            _tableRef?.ReloadData();
            await InvokeAsync(StateHasChanged);
        }

        private string GetPeriodValuePlaceholder() => SelectedPeriodType switch
        {
            "MONTH" => "Tất cả tháng",
            "QUARTER" => "Tất cả quý",
            "HALFYEAR" => "Tất cả bán niên",
            _ => "Chọn"
        };

        private void OnPeriodTypeChanged()
        {
            SelectedPeriodValue = null;
            _periodValueOptions = SelectedPeriodType switch
            {
                "MONTH" => Enumerable.Range(1, 12)
                    .Select(m => new PeriodSelectOption<int?> { Value = m, Label = $"Tháng {m}" })
                    .ToList(),
                "QUARTER" => Enumerable.Range(1, 4)
                    .Select(q => new PeriodSelectOption<int?> { Value = q, Label = $"Quý {q}" })
                    .ToList(),
                "HALFYEAR" => Enumerable.Range(1, 2)
                    .Select(h => new PeriodSelectOption<int?> { Value = h, Label = $"Bán niên {h}" })
                    .ToList(),
                _ => new()
            };
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (DataSource == null)
            {
                DataFilter = new();
                return;
            }

            var workDayId = StringHelper.NormalizeText(WorkDayId?.Trim());
            var fullName = StringHelper.NormalizeText(FullName?.Trim());

            IEnumerable<ViewResultKpiDto> query = DataSource;

            if (!string.IsNullOrWhiteSpace(workDayId))
            {
                query = query.Where(x => !string.IsNullOrEmpty(x.WorkDayId) && StringHelper.NormalizeText(x.WorkDayId).Contains(workDayId));
            }

            if (!string.IsNullOrWhiteSpace(fullName))
            {
                query = query.Where(x => !string.IsNullOrEmpty(x.UserName) && StringHelper.NormalizeText(x.UserName).Contains(fullName));
            }

            if (SelectedYear.HasValue)
            {
                query = query.Where(x => x.Year == SelectedYear.Value);
            }

            query = SelectedPeriodType switch
            {
                "MONTH" => query.Where(x => x.Month.HasValue && x.Month.Value > 0 && (!SelectedPeriodValue.HasValue || x.Month == SelectedPeriodValue.Value)),
                "QUARTER" => query.Where(x => x.Quarter.HasValue && x.Quarter.Value > 0 && (!SelectedPeriodValue.HasValue || x.Quarter == SelectedPeriodValue.Value)),
                "HALFYEAR" => query.Where(x => x.HalfYear.HasValue && x.HalfYear.Value > 0 && (!SelectedPeriodValue.HasValue || x.HalfYear == SelectedPeriodValue.Value)),
                "YEAR" => query.Where(x => !x.Month.HasValue && !x.Quarter.HasValue && !x.HalfYear.HasValue),
                _ => query
            };

            DataFilter = query.ToList();
        }

        private string? WorkDayId { get; set; }
        private string? FullName { get; set; }
        private async Task HandleKeyDown(KeyboardEventArgs e)
        {
            if (e.Key == "Enter")
            {
                await Search();
            }
        }
        private void WorkDayIdInputChanged(ChangeEventArgs e)
        {
            WorkDayId = e.Value?.ToString();
        }
        private void FullNameInputChanged(ChangeEventArgs e)
        {
            FullName = e.Value?.ToString();
        }
        private Task Search()
        {
            try
            {
                ApplyFilters();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi trong Search(): " + ex.Message);
            }

            return Task.CompletedTask;
        }
        #endregion
    }
}
