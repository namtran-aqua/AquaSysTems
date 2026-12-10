using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using AntDesign;
using AquaSolution.Shared.Administration.UserManagements;
using AquaSolution.Shared.Departments;
using AquaSolution.Shared.UserManagements;
using Microsoft.AspNetCore.Components;

namespace AquaSolution.Client.Modals.KPI.ScopeManagement
{
    public partial class HaveKpiModal
    {
        [Inject] private HttpClient Http { get; set; }
        [Inject] private IMessageService Message { get; set; }

        [Parameter] public EventCallback OnChanged { get; set; }

        private bool IsModalVisible = false;
        private bool isLoading = false;
        private bool _hasChanges = false;

        private List<UserDto> allUsers = new();
        private List<UserDto> filteredUsers = new();
        private List<DepartmentDto> departments = new();

        private Guid? filterDepartmentId;
        private string filterHaveKpiStr = "ALL";
        private string searchKeyword = string.Empty;
        private HashSet<Guid> updatingUserIds = new();

        public class HaveKpiFilterOption
        {
            public string Value { get; set; } = string.Empty;
            public string Label { get; set; } = string.Empty;
        }

        private List<HaveKpiFilterOption> haveKpiFilterOptions = new()
        {
            new() { Value = "ALL", Label = "-- Tất cả HaveKPI --" },
            new() { Value = "TRUE", Label = "Có KPI (HaveKPI = true)" },
            new() { Value = "FALSE", Label = "Không KPI (HaveKPI = false)" }
        };

        public async Task ShowModal(List<DepartmentDto> depts)
        {
            departments = depts ?? new();
            filterDepartmentId = null;
            filterHaveKpiStr = "ALL";
            searchKeyword = string.Empty;
            _hasChanges = false;
            IsModalVisible = true;
            StateHasChanged();

            await LoadUsers();
        }

        private async Task LoadUsers()
        {
            isLoading = true;
            StateHasChanged();
            try
            {
                var result = await Http.GetFromJsonAsync<List<UserDto>>("api/user/get-all");
                allUsers = (result ?? new())
                    .Where(u => u != null && u.IsActive)
                    .OrderBy(u => u.FullName)
                    .ToList();
                ApplyFilter();
            }
            catch (Exception ex)
            {
                await Message.Error($"Lỗi tải danh sách nhân viên: {ex.Message}");
            }
            finally
            {
                isLoading = false;
                StateHasChanged();
            }
        }

        private void OnSearchInputChanged(ChangeEventArgs e)
        {
            searchKeyword = e.Value?.ToString() ?? string.Empty;
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            var query = allUsers.AsEnumerable();

            if (filterDepartmentId.HasValue)
            {
                query = query.Where(u => u.DepartmentId == filterDepartmentId.Value);
            }

            if (filterHaveKpiStr == "TRUE")
            {
                query = query.Where(u => u.HaveKPI);
            }
            else if (filterHaveKpiStr == "FALSE")
            {
                query = query.Where(u => !u.HaveKPI);
            }

            if (!string.IsNullOrWhiteSpace(searchKeyword))
            {
                var kw = searchKeyword.Trim().ToLower();
                query = query.Where(u => (u.WorkDayId != null && u.WorkDayId.ToLower().Contains(kw))
                                      || (u.FullName != null && u.FullName.ToLower().Contains(kw))
                                      || (u.FactoryName != null && u.FactoryName.ToLower().Contains(kw))
                                      || (u.DepartmentName != null && u.DepartmentName.ToLower().Contains(kw))
                                      || (u.PositionName != null && u.PositionName.ToLower().Contains(kw)));
            }

            filteredUsers = query.ToList();
            StateHasChanged();
        }

        private async Task OnToggleHaveKpi(UserDto user, bool newValue)
        {
            if (user == null || updatingUserIds.Contains(user.Id))
                return;

            updatingUserIds.Add(user.Id);
            StateHasChanged();
            try
            {
                var dto = new UpdateHaveKpiDto
                {
                    UserId = user.Id,
                    HaveKPI = newValue
                };
                var response = await Http.PutAsJsonAsync("api/user/update-have-kpi", dto);
                if (response.IsSuccessStatusCode)
                {
                    user.HaveKPI = newValue;
                    _hasChanges = true;
                    await Message.Success($"Đã {(newValue ? "bật" : "tắt")} HaveKPI cho {user.FullName}.");
                    ApplyFilter();
                }
                else
                {
                    var err = await response.Content.ReadAsStringAsync();
                    await Message.Error($"Cập nhật thất bại: {err}");
                }
            }
            catch (Exception ex)
            {
                await Message.Error($"Lỗi cập nhật: {ex.Message}");
            }
            finally
            {
                updatingUserIds.Remove(user.Id);
                StateHasChanged();
            }
        }

        private async Task Close()
        {
            IsModalVisible = false;
            StateHasChanged();
            if (_hasChanges)
            {
                await OnChanged.InvokeAsync();
            }
        }
    }
}
