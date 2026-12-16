using System;

namespace AquaSolution.Shared.CommonDto
{
    public sealed class ItsmRealtimeEvent
    {
        public string Topic { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string? EntityId { get; set; }
        public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
    }

    public static class ItsmRealtimeTopics
    {
        public const string HubRoute = "signalrhub";
        public const string DataChangedMethod = "DataChanged";

        public const string Menus = "menus";
        public const string Users = "users";
        public const string Roles = "roles";
        public const string Permissions = "permissions";
        public const string ApprovalFlow = "approval-flow";
        public const string Department = "department";
        public const string Factory = "factory";
        public const string Position = "position";
        public const string Section = "section";
        public const string SystemLock = "system-lock";

        public const string ItSupport = "it-support";
        public const string ItSupportCategory = "it-support-category";

        public const string KpiSubmit = "kpi-submit";
        public const string KpiApproval = "kpi-approval";
        public const string KpiResult = "kpi-result";
        public const string KpiScope = "kpi-scope";
        public const string KpiUserTask = "kpi-user-task";
        public const string KpiTask = "kpi-task";
        public const string KpiFormula = "kpi-formula";
        public const string KpiQuarterCalculated = "kpi-quarter-calculated";
        public const string KpiIndexWeight = "kpi-index-weight";

        public const string RequestClinic = "request-clinic";
        public const string MedicineSupplyRequest = "medicine-supply-request";
        public const string Inventory = "inventory";
        public const string InventoryPeriod = "inventory-period";
        public const string ReportInventory = "report-inventory";
        public const string WarehouseImport = "warehouse-import";
        public const string WarehouseExport = "warehouse-export";
        public const string MedicalProduct = "medical-product";

        public const string Scrap = "scrap";
        public const string ScrapMaterial = "scrap-material";
        public const string ScrapFlow = "scrap-flow";
        public const string ScrapReceiver = "scrap-receiver";
        public const string ScrapReport = "scrap-report";

        public const string SemiReport = "semi-report";
        public const string PcbReport = "pcb-report";
        public const string RollReport = "roll-report";
        public const string CusPack = "cus-pack";

        public const string Feedback = "feedback";
        public const string ImgManagement = "img-management";
        public const string FolderPermission = "folder-permission";
        public const string BonusYear = "bonus-year";
    }
}
