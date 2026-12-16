using AquaSolution.Shared.KPI.KPITasks;
using AquaSolution.Shared.KPI.UserTask;
using AquaSolution.Shared.UserManagements;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using OfficeOpenXml;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;

namespace AquaSolution.Client.Modals.KPI.UserTask
{
    public partial class UserTaskModal : IDisposable
    {
        #region Declaration
        [Inject] private HttpClient Http { get; set; }
        private List<KPITaskDto> DataSource = new();
        private List<KPITaskDto> ListTaskAll = new();

        private bool IsModalVisible = false;
        private bool isReordering = false;
        private DotNetObjectReference<UserTaskModal>? _dotNetRef;
        [Parameter]public UserDto? CurrenUser { get; set; }
        private UserDto User { get; set; }
        private AddTaskByUserModal _addTaskByUserModal = new();
        private List<UserTaskDto> UserTasks = new();
        private string TitleModal = string.Empty;
        #endregion
        #region Innit
        public async Task ShowModal(UserDto user)
        {
            TitleModal = "Title";
            User = user;
            TitleModal = user.FullName;
            await LoadData();
            IsModalVisible = true;
            StateHasChanged();
        }
        private async Task LoadData()
        {
            ListTaskAll = await Http.GetFromJsonAsync<List<KPITaskDto>>("api/KPITask/get-list");
            UserTasks = await Http.GetFromJsonAsync<List<UserTaskDto>>($"api/UserTask/list-taskIds/{User.Id}");
            if (ListTaskAll is not null && UserTasks is not null)
            {
                DataSource = (from task in ListTaskAll
                              join userTask in UserTasks
                              on task.Id equals userTask.KPITaskId
                              orderby userTask.Index
                              select task)
                             .ToList();
            }
            else
            {
                DataSource = new();
            }
            StateHasChanged();

        }
        #endregion
        #region Action
        private void Close()
        {
            IsModalVisible = false;
            StateHasChanged();
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (IsModalVisible && DataSource != null && DataSource.Count > 1)
            {
                _dotNetRef ??= DotNetObjectReference.Create(this);
                await JS.InvokeVoidAsync("kpiTableDrag.init", "#kpi-usertask-drag-table", _dotNetRef);
            }
        }

        public void Dispose()
        {
            _dotNetRef?.Dispose();
        }

        [JSInvokable]
        public async Task OnTaskReordered(int fromIndex, int toIndex)
        {
            if (isReordering || User == null || User.Id == Guid.Empty) return;
            if (fromIndex < 0 || fromIndex >= DataSource.Count || toIndex < 0 || toIndex >= DataSource.Count || fromIndex == toIndex) return;

            var previousOrder = DataSource.ToList();
            isReordering = true;
            try
            {
                var moved = DataSource[fromIndex];
                DataSource.RemoveAt(fromIndex);
                DataSource.Insert(toIndex, moved);
                DataSource = DataSource.ToList();

                var items = DataSource
                    .Select((x, i) => new UserTaskOrderItemDto { TaskId = x.Id, Index = i + 1 })
                    .ToList();

                foreach (var orderItem in items)
                {
                    var ut = UserTasks.FirstOrDefault(u => u.KPITaskId == orderItem.TaskId);
                    if (ut != null) ut.Index = orderItem.Index;
                }

                var payload = new ReorderUserTasksDto
                {
                    UserId = User.Id,
                    Items = items
                };

                var response = await Http.PutAsJsonAsync("api/UserTask/reorder", payload);
                if (!response.IsSuccessStatusCode)
                {
                    DataSource = previousOrder;
                    await Message.Error("Không thể lưu thứ tự hiển thị.");
                }
            }
            catch
            {
                DataSource = previousOrder;
                await Message.Error("Không thể lưu thứ tự hiển thị.");
            }
            finally
            {
                isReordering = false;
                await InvokeAsync(StateHasChanged);
            }
        }
        private async Task ViewAsync(KPITaskDto kPITask)
        {
            var userTask = UserTasks.FirstOrDefault(x => x.KPITaskId == kPITask.Id && x.UserId == User.Id);
        }
        private async Task UpdateUserTask()
        {
           await _addTaskByUserModal.ShowModal(User, ListTaskAll);
        }
        private async Task ExportExcel()
        {
            if (DataSource == null || !DataSource.Any())
            {
                await Message.Warning("Không có dữ liệu để xuất Excel!");
                return;
            }

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("TaskManagement");

            var headers = new[]
            {
                "Index", "TaskName", "Category", "Formula", "Calculated",
                "Department", "Factory", "DataSource", "PIC", "Unit", "Max", "Bottom"
            };

            for (int col = 0; col < headers.Length; col++)
            {
                worksheet.Cells[1, col + 1].Value = headers[col];
                worksheet.Cells[1, col + 1].Style.Font.Bold = true;
            }

            for (int i = 0; i < DataSource.Count; i++)
            {
                var item = DataSource[i];
                int row = i + 2;
                worksheet.Cells[row, 1].Value = item.KPIIndexType.ToString();
                worksheet.Cells[row, 2].Value = item.TaskName;
                worksheet.Cells[row, 3].Value = item.KPICategory.ToString();
                worksheet.Cells[row, 4].Value = item.Formula;
                worksheet.Cells[row, 5].Value = item.Calculated;
                worksheet.Cells[row, 6].Value = item.Department;
                worksheet.Cells[row, 7].Value = item.Factory;
                worksheet.Cells[row, 8].Value = item.DataSource;
                worksheet.Cells[row, 9].Value = item.PIC;
                worksheet.Cells[row, 10].Value = item.Unit;
                worksheet.Cells[row, 11].Value = item.Max;
                worksheet.Cells[row, 12].Value = item.Bottom;
            }

            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            var bytes = package.GetAsByteArray();
            var safeName = string.IsNullOrWhiteSpace(User?.FullName)
                ? "User"
                : string.Join("_", User.FullName.Split(Path.GetInvalidFileNameChars()));
            var fileName = $"TaskManagement_{safeName}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

            var base64 = Convert.ToBase64String(bytes);
            await JS.InvokeVoidAsync("eval", $@"
                (function() {{
                    var link = document.createElement('a');
                    link.download = '{fileName}';
                    link.href = 'data:application/vnd.openxmlformats-officedocument.spreadsheetml.sheet;base64,{base64}';
                    document.body.appendChild(link);
                    link.click();
                    document.body.removeChild(link);
                }})();
            ");
        }
        #endregion
    }
}
