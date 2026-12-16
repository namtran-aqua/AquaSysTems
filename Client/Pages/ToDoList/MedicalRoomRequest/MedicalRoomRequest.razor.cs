using AquaSolution.Client.Common;
using AquaSolution.Client.Modals.ManageMedicalRooms.RequestClinics;
using AquaSolution.Client.Services;
using AquaSolution.Shared.CommonDto;
using AquaSolution.Shared.Enum;
using AquaSolution.Shared.ManageMedicalRooms.RequestClinics;
using AquaSolution.Shared.UserManagements;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.WebUtilities;
using System.Net.Http.Json;

namespace AquaSolution.Client.Pages.ToDoList.MedicalRoomRequest
{
    public partial class MedicalRoomRequest : IDisposable
    {

        #region Declaration
        [Inject] private HttpClient Http { get; set; }
        [Inject] private ItsmRealtimeClientService Realtime { get; set; } = default!;
        private string Title { get; set; } = string.Empty;
        private List<MyRequestClinicDto> MyRequestClinicData { get; set; } = new List<MyRequestClinicDto>();
        private HasPermission hasPermission = new();
        private Guid PageId { get; set; }
        private bool Approval { get; set; }
        private bool Rejected { get; set; }
        private UserDto CurrenUser { get; set; }
        private MyRequestClinicModal myRequestClinicModal { get; set; }
        private RequestClinicDetailModal requestClinicDetailModal { get; set; }
        private IDisposable? _realtimeSub;
        [Inject] NavigationManager NavigationManager { get; set; }
        private List<UserDto> users = new();
        private bool _isReady;
        private Guid? _openedDeepLinkId;
        #endregion
        #region Innit
        protected override async Task OnInitializedAsync()
        {
            var CurrenUserClass = new CurrenUser(Http, AuthStateProvider);
            CurrenUser = await CurrenUserClass.LoadCurrenUser();
            _realtimeSub = Realtime.Subscribe(async () =>
            {
                await LoadData();
                await InvokeAsync(StateHasChanged);
            }, ItsmRealtimeTopics.RequestClinic);
            await LoadData();
            await CheckPermission();
            _isReady = true;
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (_isReady)
            {
                await TryOpenDeepLinkAsync();
            }
        }

        private async Task TryOpenDeepLinkAsync()
        {
            var uri = NavigationManager.ToAbsoluteUri(NavigationManager.Uri);
            var query = QueryHelpers.ParseQuery(uri.Query);
            if (!query.TryGetValue("id", out var idStr) ||
                !Guid.TryParse(idStr.ToString(), out var targetId) ||
                targetId == Guid.Empty ||
                _openedDeepLinkId == targetId)
            {
                return;
            }

            _openedDeepLinkId = targetId;

            var target = MyRequestClinicData?.FirstOrDefault(x => x.Id == targetId);
            if (target == null) return;

            await View(target);
            await InvokeAsync(StateHasChanged);
        }

        public void Dispose()
        {
            _realtimeSub?.Dispose();
        }
        private async Task LoadData()
        {
            users = await Http.GetFromJsonAsync<List<UserDto>>("api/user/get-all");
            var data = await Http.GetFromJsonAsync<List<MyRequestClinicDto>>("api/MyRequestClinic/get-reuqest-by-user");
            if (CurrenUser.Roles.Any(x=>x.Name == "Admin"))
            {
                MyRequestClinicData = data.ToList();
            }
            else
            {
                MyRequestClinicData = data.Where(x => x.ManagerId == CurrenUser.Id).ToList();
            }


        }
        private async Task GetPage()
        {
            var url = "medical-room-request";
            PageId = await Http.GetFromJsonAsync<Guid>($"api/Page/GetPageIdByUrl/{url}");

        }
        private async Task CheckPermission()
        {
            await GetPage();
            Approval = await hasPermission.CheckPermissions(PageId, PermissionActionType.Approve.ToString(), CurrenUser);
            Rejected = await hasPermission.CheckPermissions(PageId, PermissionActionType.Reject.ToString(), CurrenUser);

        }
        #endregion
        #region Action
        private async Task ApprovalAsync(Guid reuqestId)
        {
            var dto = new UpdateRequestClinicStatusDto
            {
                RequestClinicId = reuqestId,
                UserId = CurrenUser.Id,
            };
            var response = await Http.PostAsJsonAsync("api/MyRequestClinic/approval", dto);
            var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
            if (response.IsSuccessStatusCode)
            {
                await Message.Success(result?.message ?? "Approved successfully.");
            }
            else
            {
                await Message.Error(result?.message ?? "Approved unsuccessful.");
            }
            await LoadData();
        }
        private async Task RejectedAsync(Guid reuqestId)
        {
            var dto = new UpdateRequestClinicStatusDto
            {
                RequestClinicId = reuqestId,
                UserId = CurrenUser.Id,
            };
            var response = await Http.PostAsJsonAsync("api/MyRequestClinic/reject", dto);
            var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
            if (response.IsSuccessStatusCode)
            {
                await Message.Success(result?.message ?? "Rejected successfully.");
            }
            else
            {
                await Message.Error(result?.message ?? "Rejected unsuccessful.");
            }
            await LoadData();
        }
        private async Task View(MyRequestClinicDto myRequestClinicDto)
        {
            await requestClinicDetailModal.ShowModalAsync(myRequestClinicDto.Id, myRequestClinicDto.Status != StatusClinicType.New, Approval, Rejected);
        }
        #endregion
    }
}
