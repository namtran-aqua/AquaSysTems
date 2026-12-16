using System.Reflection;
using AquaSolution.Server.Services.Common.Realtime;
using AquaSolution.Shared.CommonDto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace AquaSolution.Server.Filters
{
    /// <summary>
    /// Tự động phát sự kiện SignalR theo topic sau mỗi API ghi dữ liệu (POST/PUT/PATCH/DELETE) thành công.
    /// </summary>
    public sealed class ItsmRealtimeActionFilter : IAsyncActionFilter
    {
        private readonly IItsmRealtimeNotifier _notifier;

        public ItsmRealtimeActionFilter(IItsmRealtimeNotifier notifier)
        {
            _notifier = notifier;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var executed = await next();

            if (executed.Exception != null && !executed.ExceptionHandled)
                return;

            string method = context.HttpContext.Request.Method;
            if (!HttpMethods.IsPost(method) &&
                !HttpMethods.IsPut(method) &&
                !HttpMethods.IsPatch(method) &&
                !HttpMethods.IsDelete(method))
            {
                return;
            }

            if (!IsSuccessfulResult(executed))
                return;

            string path = (context.HttpContext.Request.Path.Value ?? string.Empty).TrimEnd('/').ToLowerInvariant();
            if (string.IsNullOrEmpty(path) || ShouldSkipPath(path))
                return;

            var topics = ResolveTopics(path);
            if (topics.Count == 0)
                return;

            string? entityId = ExtractEntityId(context);
            await _notifier.NotifyManyAsync(topics, method, entityId);
        }

        private static bool IsSuccessfulResult(ActionExecutedContext executed)
        {
            int statusCode = executed.Result switch
            {
                IStatusCodeActionResult statusResult when statusResult.StatusCode.HasValue => statusResult.StatusCode.Value,
                ObjectResult => StatusCodes.Status200OK,
                JsonResult => StatusCodes.Status200OK,
                EmptyResult => StatusCodes.Status200OK,
                ContentResult => StatusCodes.Status200OK,
                null => executed.HttpContext.Response.StatusCode,
                _ => executed.HttpContext.Response.StatusCode
            };

            if (statusCode < 200 || statusCode >= 300)
                return false;

            object? payload = executed.Result switch
            {
                ObjectResult obj => obj.Value,
                JsonResult json => json.Value,
                _ => null
            };

            if (payload != null)
            {
                var successProp = payload.GetType().GetProperty("Success", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                if (successProp != null && successProp.PropertyType == typeof(bool))
                {
                    if (successProp.GetValue(payload) is bool ok && !ok)
                        return false;
                }
            }

            return true;
        }

        private static bool ShouldSkipPath(string path)
        {
            return path.StartsWith("/api/auth", StringComparison.OrdinalIgnoreCase)
                || path.StartsWith("/api/user/logout", StringComparison.OrdinalIgnoreCase)
                || path.StartsWith("/api/upload", StringComparison.OrdinalIgnoreCase)
                || path.EndsWith("/export-excel", StringComparison.OrdinalIgnoreCase)
                || path.EndsWith("/preview", StringComparison.OrdinalIgnoreCase)
                || path.EndsWith("/import-preview", StringComparison.OrdinalIgnoreCase);
        }

        private static IReadOnlyList<string> ResolveTopics(string path)
        {
            if (path.StartsWith("/api/requestitsuport", StringComparison.OrdinalIgnoreCase))
                return new[] { ItsmRealtimeTopics.ItSupport };

            if (path.StartsWith("/api/requestsuportcategory", StringComparison.OrdinalIgnoreCase))
                return new[] { ItsmRealtimeTopics.ItSupportCategory };

            if (path.StartsWith("/api/kpisubmit", StringComparison.OrdinalIgnoreCase))
                return new[] { ItsmRealtimeTopics.KpiSubmit, ItsmRealtimeTopics.KpiApproval, ItsmRealtimeTopics.KpiResult, ItsmRealtimeTopics.KpiScope };

            if (path.StartsWith("/api/kpiscope", StringComparison.OrdinalIgnoreCase))
                return new[] { ItsmRealtimeTopics.KpiScope, ItsmRealtimeTopics.KpiUserTask };

            if (path.StartsWith("/api/usertask", StringComparison.OrdinalIgnoreCase) ||
                path.StartsWith("/api/kpimonthlytarget", StringComparison.OrdinalIgnoreCase) ||
                path.StartsWith("/api/kpitarget", StringComparison.OrdinalIgnoreCase))
                return new[] { ItsmRealtimeTopics.KpiUserTask, ItsmRealtimeTopics.KpiSubmit, ItsmRealtimeTopics.KpiScope };

            if (path.StartsWith("/api/kpitask", StringComparison.OrdinalIgnoreCase))
                return new[] { ItsmRealtimeTopics.KpiTask, ItsmRealtimeTopics.KpiUserTask };

            if (path.StartsWith("/api/formula", StringComparison.OrdinalIgnoreCase))
                return new[] { ItsmRealtimeTopics.KpiFormula };

            if (path.StartsWith("/api/quartercalculated", StringComparison.OrdinalIgnoreCase))
                return new[] { ItsmRealtimeTopics.KpiQuarterCalculated };

            if (path.StartsWith("/api/indexweight", StringComparison.OrdinalIgnoreCase))
                return new[] { ItsmRealtimeTopics.KpiIndexWeight };

            if (path.StartsWith("/api/ceilinglevel", StringComparison.OrdinalIgnoreCase) ||
                path.StartsWith("/api/dealinemangement", StringComparison.OrdinalIgnoreCase) ||
                path.StartsWith("/api/dealinemanagement", StringComparison.OrdinalIgnoreCase))
                return new[] { ItsmRealtimeTopics.KpiSubmit };

            if (path.StartsWith("/api/myrequestclinic", StringComparison.OrdinalIgnoreCase) ||
                path.StartsWith("/api/requestclinic", StringComparison.OrdinalIgnoreCase))
                return new[] { ItsmRealtimeTopics.RequestClinic };

            if (path.StartsWith("/api/medicinesupplyrequest", StringComparison.OrdinalIgnoreCase))
                return new[] { ItsmRealtimeTopics.MedicineSupplyRequest };

            if (path.StartsWith("/api/inventoryperiod", StringComparison.OrdinalIgnoreCase))
                return new[] { ItsmRealtimeTopics.InventoryPeriod, ItsmRealtimeTopics.Inventory, ItsmRealtimeTopics.ReportInventory };

            if (path.StartsWith("/api/inventory", StringComparison.OrdinalIgnoreCase))
                return new[] { ItsmRealtimeTopics.Inventory, ItsmRealtimeTopics.ReportInventory };

            if (path.StartsWith("/api/warehouseimport", StringComparison.OrdinalIgnoreCase))
                return new[] { ItsmRealtimeTopics.WarehouseImport, ItsmRealtimeTopics.Inventory, ItsmRealtimeTopics.ReportInventory };

            if (path.StartsWith("/api/warehouseexport", StringComparison.OrdinalIgnoreCase))
                return new[] { ItsmRealtimeTopics.WarehouseExport, ItsmRealtimeTopics.Inventory, ItsmRealtimeTopics.ReportInventory };

            if (path.StartsWith("/api/product", StringComparison.OrdinalIgnoreCase))
                return new[] { ItsmRealtimeTopics.MedicalProduct };

            if (path.StartsWith("/api/scrap", StringComparison.OrdinalIgnoreCase))
            {
                return path.Contains("receiver", StringComparison.OrdinalIgnoreCase)
                    ? new[] { ItsmRealtimeTopics.ScrapReceiver }
                    : new[] { ItsmRealtimeTopics.Scrap, ItsmRealtimeTopics.ScrapReport };
            }

            if (path.StartsWith("/api/material", StringComparison.OrdinalIgnoreCase))
                return new[] { ItsmRealtimeTopics.ScrapMaterial };

            if (path.StartsWith("/api/flowapprovalscrap", StringComparison.OrdinalIgnoreCase))
                return new[] { ItsmRealtimeTopics.ScrapFlow };

            if (path.StartsWith("/api/report", StringComparison.OrdinalIgnoreCase))
                return new[] { ItsmRealtimeTopics.ScrapReport };

            if (path.StartsWith("/api/semi", StringComparison.OrdinalIgnoreCase))
                return new[] { ItsmRealtimeTopics.SemiReport };

            if (path.StartsWith("/api/pcbreport", StringComparison.OrdinalIgnoreCase))
                return new[] { ItsmRealtimeTopics.PcbReport };

            if (path.StartsWith("/api/rollreport", StringComparison.OrdinalIgnoreCase))
                return new[] { ItsmRealtimeTopics.RollReport };

            if (path.StartsWith("/api/cuspack", StringComparison.OrdinalIgnoreCase))
                return new[] { ItsmRealtimeTopics.CusPack };

            if (path.StartsWith("/api/userfeedback", StringComparison.OrdinalIgnoreCase))
                return new[] { ItsmRealtimeTopics.Feedback };

            if (path.StartsWith("/api/img", StringComparison.OrdinalIgnoreCase))
                return new[] { ItsmRealtimeTopics.ImgManagement };

            if (path.StartsWith("/api/folderpermission", StringComparison.OrdinalIgnoreCase))
                return new[] { ItsmRealtimeTopics.FolderPermission, ItsmRealtimeTopics.ImgManagement };

            if (path.StartsWith("/api/hrms", StringComparison.OrdinalIgnoreCase))
                return new[] { ItsmRealtimeTopics.BonusYear };

            if (path.StartsWith("/api/user", StringComparison.OrdinalIgnoreCase))
                return new[] { ItsmRealtimeTopics.Users, ItsmRealtimeTopics.KpiUserTask, ItsmRealtimeTopics.KpiScope, ItsmRealtimeTopics.Menus };

            if (path.StartsWith("/api/roles", StringComparison.OrdinalIgnoreCase) ||
                path.StartsWith("/api/role/", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(path, "/api/role", StringComparison.OrdinalIgnoreCase))
                return new[] { ItsmRealtimeTopics.Roles, ItsmRealtimeTopics.Menus };

            if (path.StartsWith("/api/rolepermission", StringComparison.OrdinalIgnoreCase))
                return new[] { ItsmRealtimeTopics.Roles, ItsmRealtimeTopics.Permissions, ItsmRealtimeTopics.Menus };

            if (path.StartsWith("/api/permission", StringComparison.OrdinalIgnoreCase))
                return new[] { ItsmRealtimeTopics.Permissions, ItsmRealtimeTopics.Menus };

            if (path.StartsWith("/api/menu", StringComparison.OrdinalIgnoreCase) ||
                path.StartsWith("/api/page", StringComparison.OrdinalIgnoreCase))
                return new[] { ItsmRealtimeTopics.Menus, ItsmRealtimeTopics.Permissions };

            if (path.StartsWith("/api/approvalflow", StringComparison.OrdinalIgnoreCase))
                return new[] { ItsmRealtimeTopics.ApprovalFlow };

            if (path.StartsWith("/api/department", StringComparison.OrdinalIgnoreCase))
                return new[] { ItsmRealtimeTopics.Department };

            if (path.StartsWith("/api/factory", StringComparison.OrdinalIgnoreCase))
                return new[] { ItsmRealtimeTopics.Factory };

            if (path.StartsWith("/api/position", StringComparison.OrdinalIgnoreCase))
                return new[] { ItsmRealtimeTopics.Position };

            if (path.StartsWith("/api/section", StringComparison.OrdinalIgnoreCase))
                return new[] { ItsmRealtimeTopics.Section };

            if (path.StartsWith("/api/systemlock", StringComparison.OrdinalIgnoreCase))
                return new[] { ItsmRealtimeTopics.SystemLock };

            return Array.Empty<string>();
        }

        private static string? ExtractEntityId(ActionExecutingContext context)
        {
            if (context.ActionArguments.TryGetValue("id", out var idObj) && idObj != null)
                return idObj.ToString();
            if (context.ActionArguments.TryGetValue("userId", out var uidObj) && uidObj != null)
                return uidObj.ToString();
            return null;
        }
    }
}
