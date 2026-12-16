using AntDesign;
using AquaSolution.Client.Common;
using AquaSolution.Client.Modals.KPI.KPISubmit;
using AquaSolution.Client.Services;
using AquaSolution.Shared.CommonDto;
using AquaSolution.Shared.Enum.KPIType;
using AquaSolution.Shared.ITSuport.RequestSuport;
using AquaSolution.Shared.KPI.KPISubmit;
using AquaSolution.Shared.UserManagements;
using ICSharpCode.SharpZipLib.Core;
using Microsoft.AspNetCore.Components;
using OneOf.Types;
using System.Net.Http.Json;

namespace AquaSolution.Client.Pages.ToDoList.Approvalkpi
{
    public partial class ApprovalKPI : IDisposable
    {
        #region Declaration
        private UserDto? CurrenUser { get; set; }
        [Inject] private HttpClient? Http { get; set; }
        [Inject] private ItsmRealtimeClientService Realtime { get; set; } = default!;
        private List<GroupViewKPIForApproval> _groupedList { get; set; } = new();
        Table<ViewKPITotalScoreDto>? TableRef;
        private ApprovalTaskModal ApprovalTaskModalRef = new();
        private IDisposable? _realtimeSub;
        private HandleApprovalTask HandleApproval = new();
        private Table<ViewKPIForApprovalDto>? _tableRef;
        TableFilter<int?>[] _monthFilter = Array.Empty<TableFilter<int?>>();
        #endregion
        #region Init
        protected override async Task OnInitializedAsync()
        {
            await LoadCurrenUser();
            await LoadData();
            InitSignalR();
        }
        private void InitSignalR()
        {
            _realtimeSub?.Dispose();
            _realtimeSub = Realtime.Subscribe(async () =>
            {
                await InvokeAsync(async () =>
                {
                    await LoadData();
                    StateHasChanged();
                });
            }, ItsmRealtimeTopics.KpiApproval);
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
            try
            {
                if (Http == null || CurrenUser == null)
                    return;

                var data = await Http.GetFromJsonAsync<List<ViewKPIForApprovalDto>>("api/KPISubmit/get-kpi-approval");

                if (CurrenUser.Roles.Any(x => x.Name == "Admin"))
                    data = data.OrderByDescending(x=>x.CreatedDate).ToList();
                else
                    data = data.Where(x => x.DecisionMaker == CurrenUser.Id &&
                                           x.EApprovalStatusType != EApprovalStatusType.Pending).OrderByDescending(x => x.CreatedDate).ToList();
                _groupedList.Clear();
                _groupedList.AddRange(new[]
                {
                    new GroupViewKPIForApproval { ApprovalStatusType = EApprovalStatusType.InReview, StatusName = "Pending" },
                    new GroupViewKPIForApproval { ApprovalStatusType = EApprovalStatusType.Approved, StatusName = "Approved" },
                    new GroupViewKPIForApproval { ApprovalStatusType = EApprovalStatusType.Rejected, StatusName = "Rejected" }
                });
     
                foreach (var group in _groupedList)
                {
                    group.Items = data
                        .Where(x => x.EApprovalStatusType == group.ApprovalStatusType)
                        .OrderByDescending(x => x.CreatedDate)
                        .ThenBy(x => x.Step)
                        .ToList();
                }

                _monthFilter = data
                    .Select(x => x.Month)
                    .Distinct()
                    .OrderBy(m => m)
                    .Select(m => new TableFilter<int?>
                    {
                        Text = m == 0 ? "Năm / Chốt kỳ" : $"Month {m}",
                        Value = m,
                        Selected = false
                    })
                    .ToArray();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            finally
            {
                await InvokeAsync(StateHasChanged);
            }
        }

        #endregion
        #region Actions
        private async Task EvenCallback(ApprovalInfo approvalInfo)
        {
            if (approvalInfo == null) return;
            if (approvalInfo.IsApproved)
            {
                await ApprovalAsync(approvalInfo.SubmitId, approvalInfo.RequestTaskId, approvalInfo.DecisionMaker);
            }
            else
            {
                await RejectedAsync(approvalInfo.SubmitId, approvalInfo.RequestTaskId, approvalInfo.DecisionMaker);
            }
        }
        private async Task ApprovalAsync(Guid submitId, Guid requestTaskId, Guid? decisionMaker)
        {
            var approvalInfo = new ApprovalInfo();
            approvalInfo.SubmitId = submitId;
            approvalInfo.RequestTaskId = requestTaskId;
            approvalInfo.IsApproved = true;
            var Confirm = await MessageBox.Confirm(modal, "Are you sure you want to be approved?");
            if (!Confirm) return;
            if (CurrenUser.Roles.Any(x => x.Name == "Admin"))
            {
                approvalInfo.DecisionMaker = CurrenUser.Id;
            }
            else
            {
                approvalInfo.DecisionMaker = decisionMaker;
            }
            var response = await Http.PutAsJsonAsync("api/kpiSubmit/update-status-request-kpi", approvalInfo);

            if (response.IsSuccessStatusCode)
            {

                await Message.Success("Update successfully !");

            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                await Message.Error($"Update failed");

            }
        }
        private async Task RejectedAsync(Guid submitId, Guid requestTaskId, Guid? decisionMaker)
        {
            var approvalInfo = new ApprovalInfo();
            approvalInfo.SubmitId = submitId;
            approvalInfo.RequestTaskId = requestTaskId;
            if (CurrenUser.Roles.Any(x => x.Name == "Admin"))
            {
                approvalInfo.DecisionMaker = CurrenUser.Id;
            }
            else
            {
                approvalInfo.DecisionMaker = decisionMaker;
            }
            approvalInfo.IsApproved = false;
            await HandleApproval.ShowModal(approvalInfo);
        }
        private async Task ViewDetail(ViewKPIForApprovalDto item)
        {
            var approvalInfo = new ApprovalInfo();
            approvalInfo.SubmitId = item.SubmitId;
            approvalInfo.DecisionMaker = item.DecisionMaker;
            approvalInfo.RequestTaskId = item.Id;
            bool isView;
            if (item.EApprovalStatusType == EApprovalStatusType.InReview)
            {
                isView = false;
            }
            else
            {
                isView = true;
            }
            await ApprovalTaskModalRef.ShowModalAsync(approvalInfo, isView);
        }
        #endregion
    }
}
