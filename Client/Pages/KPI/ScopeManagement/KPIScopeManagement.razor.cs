using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Threading.Tasks;
using AntDesign;
using AquaSolution.Client.Modals.KPI.ScopeManagement;
using AquaSolution.Client.Services;
using AquaSolution.Shared.Administration.UserManagements;
using AquaSolution.Shared.CommonDto;
using AquaSolution.Shared.Departments;
using AquaSolution.Shared.Enum.KPIType;
using AquaSolution.Shared.KPI.Scope;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace AquaSolution.Client.Pages.KPI.ScopeManagement
{
    public partial class KPIScopeManagement : IDisposable
    {
        [Inject] private HttpClient Http { get; set; }
        [Inject] private ItsmRealtimeClientService Realtime { get; set; } = default!;
        private IDisposable? _realtimeSub;

        private KPIScopeModal scopeModal;
        private HaveKpiModal haveKpiModal;

        // Scopes data & filter
        private List<KPIScopeDto> allScopes = new();
        private List<KPIScopeDto> filteredScopes = new();
        private bool isLoadingScopes = false;

        private int filterYear = DateTime.Now.Year;
        private Guid? filterDepartmentId;
        private KPIScopeType? filterScopeType;
        private bool? filterIsActive;
        private string searchKeyword = string.Empty;

        public class FilterOptionItem
        {
            public string Value { get; set; } = string.Empty;
            public string Label { get; set; } = string.Empty;
        }

        private string filterScopeTypeStr = "ALL";
        private List<FilterOptionItem> scopeTypeOptions = new()
        {
            new() { Value = "ALL", Label = "-- Tất cả loại --" },
            new() { Value = nameof(KPIScopeType.NewEmployee), Label = "Nhân viên mới" },
            new() { Value = nameof(KPIScopeType.MaternityLeave), Label = "Nghỉ thai sản" },
            new() { Value = nameof(KPIScopeType.LongTermLeave), Label = "Nghỉ dài hạn" },
            new() { Value = nameof(KPIScopeType.Other), Label = "Khác" }
        };

        private string filterActiveStr = "ALL";
        private List<FilterOptionItem> activeOptions = new()
        {
            new() { Value = "ALL", Label = "-- Tất cả trạng thái --" },
            new() { Value = "ACTIVE", Label = "Đang hiệu lực" },
            new() { Value = "INACTIVE", Label = "Đã vô hiệu" }
        };

        private List<DepartmentDto> departments = new();

        // Matrix data & filter (Tab 2)
        private List<KPIComplianceMatrixDto> matrixData = new();
        private List<KPIComplianceMatrixDto> filteredMatrixData = new();
        private bool isLoadingMatrix = false;
        private int matrixYear = DateTime.Now.Year;
        private Guid? matrixDepartmentId;
        private string matrixComplianceFilterStr = "ALL";
        private string matrixSearchKeyword = string.Empty;

        private List<FilterOptionItem> complianceFilterOptions = new()
        {
            new() { Value = "ALL", Label = "-- Tất cả trạng thái --" },
            new() { Value = "MISSING", Label = "Đang thiếu KPI" },
            new() { Value = "PENDING", Label = "Đang chờ duyệt" },
            new() { Value = "COMPLIANT", Label = "Đầy đủ KPI" }
        };

        // Tab 3: Missing KPI Data & Filters
        public class MonthFilterItem
        {
            public int Value { get; set; }
            public string Label { get; set; } = string.Empty;
        }

        private int missingFilterYear = DateTime.Now.Year;
        private Guid? missingDepartmentId;
        private IEnumerable<int> selectedMissingMonths = Array.Empty<int>();
        private string missingMonthFilterMode = "INCLUDE";
        private List<FilterOptionItem> missingMonthFilterModeOptions = new()
        {
            new() { Value = "INCLUDE", Label = "Thiếu các tháng" },
            new() { Value = "EXCLUDE", Label = "Ngoại trừ tháng" }
        };
        private string missingSearchKeyword = string.Empty;
        private List<KPIComplianceMatrixDto> allMissingData = new();
        private List<KPIComplianceMatrixDto> filteredMissingData = new();
        private bool isLoadingMissing = false;

        private List<MonthFilterItem> missingMonthOptions = Enumerable.Range(1, 12)
            .Select(m => new MonthFilterItem { Value = m, Label = $"Tháng {m}" })
            .ToList();

        protected override async Task OnInitializedAsync()
        {
            await LoadDepartments();
            await LoadScopes();
            await LoadMatrixData();
            await LoadMissingData();
            _realtimeSub = Realtime.Subscribe(async () =>
            {
                await LoadScopes();
                await LoadMatrixData();
                await LoadMissingData();
                await InvokeAsync(StateHasChanged);
            }, ItsmRealtimeTopics.KpiScope);
        }

        public void Dispose()
        {
            _realtimeSub?.Dispose();
        }

        private async Task LoadDepartments()
        {
            try
            {
                var result = await Http.GetFromJsonAsync<List<DepartmentDto>>("api/department/get-all");
                if (result != null)
                {
                    departments = result.OrderBy(d => d.Name).ToList();
                }
            }
            catch (Exception ex)
            {
                await Message.Error($"Lỗi tải danh sách phòng ban: {ex.Message}");
            }
        }

        private async Task LoadScopes()
        {
            isLoadingScopes = true;
            try
            {
                var url = $"api/kpiscope/list?year={filterYear}";
                if (filterDepartmentId.HasValue) url += $"&departmentId={filterDepartmentId.Value}";
                if (filterIsActive.HasValue) url += $"&isActive={filterIsActive.Value}";

                var result = await Http.GetFromJsonAsync<List<KPIScopeDto>>(url);
                allScopes = result ?? new();
                ApplyScopeFilter();
            }
            catch (Exception ex)
            {
                await Message.Error($"Lỗi tải danh sách hồ sơ: {ex.Message}");
            }
            finally
            {
                isLoadingScopes = false;
                StateHasChanged();
            }
        }

        private async Task OnFilterYearChanged(int val)
        {
            filterYear = val;
            await LoadScopes();
        }

        private async Task OnMatrixYearChanged(int val)
        {
            matrixYear = val;
            await LoadMatrixData();
        }

        private async Task OnDepartmentFilterChanged()
        {
            await LoadScopes();
        }

        private async Task OnActiveStatusFilterChanged()
        {
            if (filterActiveStr == "ALL") filterIsActive = null;
            else if (filterActiveStr == "ACTIVE") filterIsActive = true;
            else if (filterActiveStr == "INACTIVE") filterIsActive = false;

            await LoadScopes();
        }

        private void OnScopeTypeFilterChanged()
        {
            if (filterScopeTypeStr == "ALL") filterScopeType = null;
            else if (Enum.TryParse<KPIScopeType>(filterScopeTypeStr, out var val)) filterScopeType = val;

            ApplyScopeFilter();
        }

        private void OnFilterChanged()
        {
            ApplyScopeFilter();
        }

        private void SearchInputChanged(ChangeEventArgs e)
        {
            searchKeyword = e.Value?.ToString() ?? string.Empty;
            ApplyScopeFilter();
        }

        private void ApplyScopeFilter()
        {
            var query = allScopes.AsEnumerable();

            if (filterScopeType.HasValue)
            {
                query = query.Where(s => s.ScopeType == filterScopeType.Value);
            }

            if (!string.IsNullOrWhiteSpace(searchKeyword))
            {
                var kw = searchKeyword.Trim().ToLower();
                query = query.Where(s => (s.UserName != null && s.UserName.ToLower().Contains(kw))
                                      || (s.UserFullName != null && s.UserFullName.ToLower().Contains(kw))
                                      || (s.FactoryName != null && s.FactoryName.ToLower().Contains(kw))
                                      || (s.DepartmentName != null && s.DepartmentName.ToLower().Contains(kw)));
            }

            filteredScopes = query.ToList();
            StateHasChanged();
        }

        private async Task LoadMatrixData()
        {
            isLoadingMatrix = true;
            try
            {
                var url = $"api/kpiscope/compliance-matrix?year={matrixYear}";
                if (matrixDepartmentId.HasValue) url += $"&departmentId={matrixDepartmentId.Value}";

                var result = await Http.GetFromJsonAsync<List<KPIComplianceMatrixDto>>(url);
                matrixData = result ?? new();
                ApplyMatrixFilter();
            }
            catch (Exception ex)
            {
                await Message.Error($"Lỗi tải ma trận tuân thủ: {ex.Message}");
            }
            finally
            {
                isLoadingMatrix = false;
                StateHasChanged();
            }
        }

        private void OnMatrixComplianceFilterChanged()
        {
            ApplyMatrixFilter();
        }

        private void MatrixSearchInputChanged(ChangeEventArgs e)
        {
            matrixSearchKeyword = e.Value?.ToString() ?? string.Empty;
            ApplyMatrixFilter();
        }

        private void ApplyMatrixFilter()
        {
            var query = matrixData.AsEnumerable();

            if (matrixComplianceFilterStr == "MISSING")
            {
                query = query.Where(m => m.TotalMissingMonths > 0);
            }
            else if (matrixComplianceFilterStr == "PENDING")
            {
                query = query.Where(m => m.TotalPendingMonths > 0);
            }
            else if (matrixComplianceFilterStr == "COMPLIANT")
            {
                query = query.Where(m => m.TotalMissingMonths == 0 && m.TotalPendingMonths == 0);
            }

            if (!string.IsNullOrWhiteSpace(matrixSearchKeyword))
            {
                var kw = matrixSearchKeyword.Trim().ToLower();
                query = query.Where(m => (m.UserName != null && m.UserName.ToLower().Contains(kw))
                                      || (m.UserFullName != null && m.UserFullName.ToLower().Contains(kw))
                                      || (m.FactoryName != null && m.FactoryName.ToLower().Contains(kw))
                                      || (m.DepartmentName != null && m.DepartmentName.ToLower().Contains(kw))
                                      || (m.PositionName != null && m.PositionName.ToLower().Contains(kw)));
            }

            filteredMatrixData = query.ToList();
            StateHasChanged();
        }

        // Tab 3: Missing KPI Handlers
        private async Task OnMissingYearChanged(int val)
        {
            missingFilterYear = val;
            await LoadMissingData();
        }

        private void OnMissingMonthsChanged(IEnumerable<int> values)
        {
            selectedMissingMonths = values?.ToList() ?? new List<int>();
            ApplyMissingFilter();
        }

        private void OnMissingMonthFilterModeChanged()
        {
            ApplyMissingFilter();
        }

        private List<int> GetDisplayMissingMonths(KPIComplianceMatrixDto item)
        {
            if (item?.MissingMonthNumbers == null) return new List<int>();
            if (missingMonthFilterMode == "EXCLUDE" && selectedMissingMonths != null && selectedMissingMonths.Any())
            {
                var excluded = selectedMissingMonths.ToHashSet();
                return item.MissingMonthNumbers.Where(m => !excluded.Contains(m)).ToList();
            }
            return item.MissingMonthNumbers;
        }

        private void MissingSearchInputChanged(ChangeEventArgs e)
        {
            missingSearchKeyword = e.Value?.ToString() ?? string.Empty;
            ApplyMissingFilter();
        }

        private async Task LoadMissingData()
        {
            isLoadingMissing = true;
            try
            {
                var url = $"api/kpiscope/compliance-matrix?year={missingFilterYear}";
                if (missingDepartmentId.HasValue) url += $"&departmentId={missingDepartmentId.Value}";

                var result = await Http.GetFromJsonAsync<List<KPIComplianceMatrixDto>>(url);
                var list = result ?? new();

                allMissingData = list.Where(m => m.TotalMissingMonths > 0).ToList();

                ApplyMissingFilter();
            }
            catch (Exception ex)
            {
                await Message.Error($"Lỗi tải danh sách thiếu KPI: {ex.Message}");
            }
            finally
            {
                isLoadingMissing = false;
                StateHasChanged();
            }
        }

        private void ApplyMissingFilter()
        {
            var query = allMissingData.AsEnumerable();

            var selectedList = selectedMissingMonths?.ToList() ?? new List<int>();
            if (selectedList.Count > 0)
            {
                if (missingMonthFilterMode == "EXCLUDE")
                {
                    var excludedSet = selectedList.ToHashSet();
                    query = query.Where(x => x.MissingMonthNumbers != null && x.MissingMonthNumbers.Any(m => !excludedSet.Contains(m)));
                }
                else
                {
                    query = query.Where(x => x.MissingMonthNumbers != null && selectedList.All(m => x.MissingMonthNumbers.Contains(m)));
                }
            }

            if (!string.IsNullOrWhiteSpace(missingSearchKeyword))
            {
                var kw = missingSearchKeyword.Trim().ToLower();
                query = query.Where(x => (x.UserName != null && x.UserName.ToLower().Contains(kw))
                                      || (x.UserFullName != null && x.UserFullName.ToLower().Contains(kw))
                                      || (x.FactoryName != null && x.FactoryName.ToLower().Contains(kw))
                                      || (x.DepartmentName != null && x.DepartmentName.ToLower().Contains(kw))
                                      || (x.PositionName != null && x.PositionName.ToLower().Contains(kw)));
            }

            filteredMissingData = query.ToList();
            StateHasChanged();
        }

        private async Task OpenCreateModal()
        {
            await scopeModal.ShowModal();
        }

        private async Task OpenHaveKpiModal()
        {
            await haveKpiModal.ShowModal(departments);
        }

        private async Task DisableHaveKpiForUser(KPIComplianceMatrixDto userItem)
        {
            if (userItem == null) return;

            var confirm = await JS.InvokeAsync<bool>("confirm",
                $"Xác nhận tắt HaveKPI cho nhân viên {userItem.UserFullName} ({userItem.UserName})?\nNhân viên này sẽ không còn thuộc diện đánh giá KPI.");
            if (!confirm) return;

            try
            {
                var dto = new UpdateHaveKpiDto
                {
                    UserId = userItem.UserId,
                    HaveKPI = false
                };
                var response = await Http.PutAsJsonAsync("api/user/update-have-kpi", dto);
                if (response.IsSuccessStatusCode)
                {
                    await Message.Success($"Đã tắt HaveKPI cho {userItem.UserFullName}.");
                    await LoadScopes();
                    await LoadMatrixData();
                    await LoadMissingData();
                }
                else
                {
                    var err = await response.Content.ReadAsStringAsync();
                    await Message.Error($"Không thể cập nhật HaveKPI: {err}");
                }
            }
            catch (Exception ex)
            {
                await Message.Error($"Lỗi: {ex.Message}");
            }
        }

        private async Task OpenCreateModalForUser(KPIComplianceMatrixDto userItem)
        {
            if (userItem != null)
            {
                await scopeModal.ShowModalForUser(userItem.UserId, userItem.UserName, userItem.UserFullName);
            }
        }

        private async Task EditScope(KPIScopeDto scope)
        {
            await scopeModal.ShowModal(scope);
        }

        private async Task DeactivateScope(KPIScopeDto scope)
        {
            var confirm = await JS.InvokeAsync<bool>("confirm", $"Bạn có chắc chắn muốn hủy hồ sơ miễn KPI của {scope.UserFullName} không?");
            if (!confirm) return;

            try
            {
                var response = await Http.PostAsync($"api/kpiscope/deactivate/{scope.Id}", null);
                if (response.IsSuccessStatusCode)
                {
                    await Message.Success("Hủy hồ sơ thành công.");
                    await LoadScopes();
                    await LoadMatrixData();
                    await LoadMissingData();
                }
                else
                {
                    await Message.Error("Không thể hủy hồ sơ.");
                }
            }
            catch (Exception ex)
            {
                await Message.Error($"Lỗi: {ex.Message}");
            }
        }

        private async Task OnModalSaved()
        {
            await LoadScopes();
            await LoadMatrixData();
            await LoadMissingData();
        }

        private static string GetScopeTypeName(KPIScopeType type)
        {
            return type switch
            {
                KPIScopeType.NewEmployee => "Nhân viên mới",
                KPIScopeType.MaternityLeave => "Nghỉ thai sản",
                KPIScopeType.LongTermLeave => "Nghỉ dài hạn",
                KPIScopeType.Other => "Khác",
                _ => type.ToString()
            };
        }

        private static string GetActiveStatusLabel(bool? status)
        {
            if (!status.HasValue) return "-- Tất cả --";
            return status.Value ? "Đang hiệu lực" : "Đã vô hiệu";
        }
    }
}
