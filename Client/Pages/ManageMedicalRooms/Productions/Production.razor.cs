using AquaSolution.Client.Common;
using AquaSolution.Client.Modals.ManageMedicalRooms.Products;
using AquaSolution.Client.Services;
using AquaSolution.Shared.CommonDto;
using AquaSolution.Shared.Enum;
using AquaSolution.Shared.ManageMedicalRooms.Products;
using AquaSolution.Shared.UserManagements;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;

namespace AquaSolution.Client.Pages.ManageMedicalRooms.Productions
{
    public partial class Production : IDisposable
    {
        #region Declaration
        [Inject] private HttpClient Http { get; set; }
        [Inject] private ItsmRealtimeClientService Realtime { get; set; } = default!;
        private IDisposable? _realtimeSub;
        private List<ProductDto> _products = new List<ProductDto>();
        private ProductModal ProductModal =new ProductModal();
        private HasPermission hasPermission = new();
        private Guid PageId { get; set; }
        private bool Created { get; set; }
        private bool Edited { get; set; }
        private bool Deleted { get; set; }
        private UserDto CurrenUser { get; set; }
        #endregion

        #region Innit
        protected override async Task OnInitializedAsync()
        {
            await LoadData();
            await CheckPermission();
            _realtimeSub = Realtime.Subscribe(LoadData, ItsmRealtimeTopics.MedicalProduct);
        }

        public void Dispose()
        {
            _realtimeSub?.Dispose();
        }
        private async Task LoadData()
        {
            _products = await Http.GetFromJsonAsync<List<ProductDto>>("api/product/get-all-by-import");
            await InvokeAsync(StateHasChanged);
        }
        private async Task GetPage()
        {
            var url = "product-management";

            PageId = await Http.GetFromJsonAsync<Guid>($"api/Page/GetPageIdByUrl/{url}");

        }
        private async Task CheckPermission()
        {
            await GetPage();
            var CurrenUserClass = new CurrenUser(Http, AuthStateProvider);
            CurrenUser = await CurrenUserClass.LoadCurrenUser();
            Created = await hasPermission.CheckPermissions(PageId, PermissionActionType.Add.ToString(), CurrenUser);
            Edited = await hasPermission.CheckPermissions(PageId, PermissionActionType.Edit.ToString(), CurrenUser);
            Deleted = await hasPermission.CheckPermissions(PageId, PermissionActionType.Delete.ToString(), CurrenUser);

        }
        #endregion
        #region Action 
        private async Task CreatedAsync()
        {
            await ProductModal.Showmodal( new ProductDto(),false);
        }

        private async Task DeleteAsync(ProductDto productDto)
        {
            var message = $"Are you sure you want to delete the product \" {productDto.Name} \" không?";
            var confirm = await MessageBox.Confirm(modal, message.ToString());
            if (confirm)
            {
                var response = await Http.DeleteAsync($"api/product/delete/{productDto.Id}");
                await LoadData();
                var content = await response.Content.ReadFromJsonAsync<ApiResponse>();
                if (response.IsSuccessStatusCode)
                {
                    await Message.Success(content?.message ?? "Deleted successfully");
                }
                else
                {
                    await Message.Error(content?.message ?? "An unexpected error occurred");
                }
            }
            await InvokeAsync(StateHasChanged);

        }
        private async Task EditAsync(ProductDto productDto)
        {
            await ProductModal.Showmodal(productDto, true);
        }
        #endregion

    }
}
