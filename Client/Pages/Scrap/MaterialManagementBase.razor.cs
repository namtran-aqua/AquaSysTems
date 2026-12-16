using AntDesign;
using AquaSolution.Client.Common;
using AquaSolution.Client.Modals.ScrapManagement.Materials;
using AquaSolution.Client.Services;
using AquaSolution.Shared.CommonDto;
using AquaSolution.Shared.Departments;
using AquaSolution.Shared.Enum.Scrap;
using AquaSolution.Shared.Factory;
using AquaSolution.Shared.HRMS;
using AquaSolution.Shared.Position;
using AquaSolution.Shared.ScrapManagement.Materials;
using AquaSolution.Shared.UserManagements;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Threading.Tasks;
namespace AquaSolution.Client.Pages.Scrap
{
    public partial class MaterialManagementBase : IDisposable
    {
        [Parameter] public bool IsBomOnly { get; set; } = true;

        #region Declaration
        public List<ImportExcelDto> ImportedData { get; set; } = new List<ImportExcelDto>();
        private UserDto? CurrenUser { get; set; }
        private UpdateWeightDto? UpdateWeight { get; set; }
        [Inject]
        public HttpClient Http { get; set; }
        [Inject]
        public IMessageService Message { get; set; }
        [Inject] private ItsmRealtimeClientService Realtime { get; set; } = default!;
        private IDisposable? _realtimeSub;
        private List<MaterialDto> AllMaterials { get; set; } = new List<MaterialDto>();
        private MaterialModal _materialModal;
        private DetailMaterialModal _detailMaterialModal;

        private Table<MaterialDto> _tableRef;
        private bool Edit { get; set; } = true;
        #endregion
        #region Innit
        protected override async Task OnInitializedAsync()
        {
            ImportedData = new List<ImportExcelDto>();

            var currenUserClass = new CurrenUser(Http, AuthStateProvider);
            CurrenUser = await currenUserClass.LoadCurrenUser();
            await LoadAllMaterials();
            _realtimeSub = Realtime.Subscribe(async () =>
            {
                await LoadAllMaterials();
                await InvokeAsync(StateHasChanged);
            }, ItsmRealtimeTopics.ScrapMaterial);
        }

        public void Dispose()
        {
            _realtimeSub?.Dispose();
        }
        private async Task LoadAllMaterials()
        {
            try
            {
                var result = await Http.GetFromJsonAsync<List<MaterialDto>>("api/material/get-all-materials");
                if (result != null)
                {
                    if (IsBomOnly)
                    {
                        AllMaterials = result.Where(x => !string.IsNullOrEmpty(x.BOMHead)).ToList();
                    }
                    else
                    {
                        AllMaterials = result.Where(x => string.IsNullOrEmpty(x.BOMHead)).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                await Message.Error(ex.Message);
            }
        }
        #endregion

        #region Action
        private async Task EditWeight(MaterialDto material)
        {
            if (_materialModal != null)
            {
                await _materialModal.ShowModal(material, CurrenUser?.Id);
            }
        }
        private async Task Detail(MaterialDto material)
        {
            if (_detailMaterialModal != null)
            {
                _detailMaterialModal.ShowModal(material);
            }
        }
        #endregion
        #region Helper
        private PlantType? ConvertStringToPlantType(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return null;

            return input.Trim().ToUpper() switch
            {
                "9A61" => PlantType.REF,
                "9A62" => PlantType.WM,
                "9A60" => PlantType.PL,
                _ => null
            };
        }
        #endregion
        #region Excel
        private async Task Download()
        {
            string filePath = IsBomOnly 
                ? "uploads/Template-Import/Import_material.xlsx"
                : "uploads/Template-Import/Import_non_bom_material.xlsx";
                
            if (string.IsNullOrWhiteSpace(filePath))
                return;

            if (!filePath.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            {
                filePath = $"{Navigation.BaseUri}{filePath.TrimStart('/')}";
            }

            await JSRuntime.InvokeVoidAsync("downloadFile", filePath);
        }
        private async Task HandleImportExcelFile(InputFileChangeEventArgs e)
        {
            try
            {
                var file = e.File;
                if (file == null)
                    return;

                using var ms = await file.ToMemoryStreamAsync();

                var parsedData = await ExcelImportHelper.ReadFromExcelAsync<ImportExcelDto>(
                    ms,
                    (sheet, row) =>
                    {
                        // Bỏ qua dòng 1 vì là dòng tiêu đề (Title)
                        if (row == 1)
                            return null;

                        if (IsBomOnly)
                        {
                            if (string.IsNullOrWhiteSpace(sheet.Cells[row, 1].Text))
                                return null;

                            var plant = ConvertStringToPlantType(sheet.Cells[row, 7].Text);
                            decimal.TryParse(sheet.Cells[row, 8].Text?.Trim(), out var weightValue);

                            DateTime? startDateValue = null;
                            if (DateTime.TryParse(sheet.Cells[row, 9].Text?.Trim(), out var startDate))
                                startDateValue = startDate;

                            DateTime? endDateValue = null;
                            if (DateTime.TryParse(sheet.Cells[row, 10].Text?.Trim(), out var endDate))
                                endDateValue = endDate;

                            bool.TryParse(sheet.Cells[row, 11].Text?.Trim(), out var isActive);

                            return new ImportExcelDto
                            {
                                BOMHead = sheet.Cells[row, 1].Text?.Trim(),
                                BOMDescription = sheet.Cells[row, 2].Text?.Trim(),
                                Code = sheet.Cells[row, 3].Text?.Trim(),
                                Name = sheet.Cells[row, 4].Text?.Trim(),
                                TYPE = sheet.Cells[row, 5].Text?.Trim(),
                                Unit = sheet.Cells[row, 6].Text?.Trim(),
                                Plant = plant,
                                WeightValue = weightValue,
                                StartDate = DateTime.Now,
                                EndDate = null,
                                IsActive = true,
                                CreatedBy = CurrenUser?.Id ?? Guid.Empty,
                            };
                        }
                        else
                        {
                            if (string.IsNullOrWhiteSpace(sheet.Cells[row, 1].Text))
                                return null; // Require Code

                            var plant = ConvertStringToPlantType(sheet.Cells[row, 5].Text);
                            decimal.TryParse(sheet.Cells[row, 6].Text?.Trim(), out var weightValue);

                            DateTime? startDateValue = null;
                            if (DateTime.TryParse(sheet.Cells[row, 7].Text?.Trim(), out var startDate))
                                startDateValue = startDate;

                            DateTime? endDateValue = null;
                            if (DateTime.TryParse(sheet.Cells[row, 8].Text?.Trim(), out var endDate))
                                endDateValue = endDate;

                            bool.TryParse(sheet.Cells[row, 9].Text?.Trim(), out var isActive);

                            return new ImportExcelDto
                            {
                                BOMHead = string.Empty,
                                BOMDescription = string.Empty,
                                Code = sheet.Cells[row, 1].Text?.Trim(),
                                Name = sheet.Cells[row, 2].Text?.Trim(),
                                TYPE = sheet.Cells[row, 3].Text?.Trim(),
                                Unit = sheet.Cells[row, 4].Text?.Trim(),
                                Plant = plant,
                                WeightValue = weightValue,
                                StartDate = DateTime.Now,
                                EndDate = null,
                                IsActive = true,
                                CreatedBy = CurrenUser?.Id ?? Guid.Empty,
                            };
                        }
                    });

                ImportedData = parsedData.Where(x => x != null).ToList();

                var response = await Http.PostAsJsonAsync(
                   "api/material/import-bom",
                   ImportedData);

                if (response.IsSuccessStatusCode)
                {
                    await Message.Success($"Import thành công {ImportedData.Count} dòng");
                    await LoadAllMaterials();
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    await Message.Error(error);
                }
            }
            catch (Exception ex)
            {
                await Message.Error(ex.Message);
            }
        }
        #endregion
    }
}
