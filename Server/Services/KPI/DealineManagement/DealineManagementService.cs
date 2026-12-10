using AquaSolution.Data.Data.Entities;
using AquaSolution.Data.Data.Entities.KPI;
using AquaSolution.Data.Repositories;
using AquaSolution.Shared.Enum.KPIType;
using AquaSolution.Shared.KPI.DealineManagement;

namespace AquaSolution.Server.Services.KPi.FormulaService;

public class DealineManagementService : IDealineManagementService
{
    private readonly IRepository<KPIMonthlyActual> _kpiMonthlyActualRepo;
    private readonly IRepository<KPIRequest> _kpiRequestRepo;
    private readonly IRepository<KPITotalScore> _kpiTotalScoreRepo;
    private readonly IRepository<DealineKPISubmitManagement> _dealineKPISubmitManagementRepo;
    private readonly IRepository<KPIMonthlyTarget> _kpiMonthlyTargetRepo;
    public DealineManagementService(IRepository<KPIMonthlyActual> kpiMonthlyActualRepo,
         IRepository<DealineKPISubmitManagement> dealineKPISubmitManagementRepo,
         IRepository<KPIRequest> kpiRequestRepo,
         IRepository<KPITotalScore> kpiTotalScoreRepo,
         IRepository<KPIMonthlyTarget> kpiMonthlyTargetRepo)
    {
        _kpiMonthlyActualRepo = kpiMonthlyActualRepo;
        _dealineKPISubmitManagementRepo = dealineKPISubmitManagementRepo;
        _kpiMonthlyTargetRepo = kpiMonthlyTargetRepo;
        _kpiRequestRepo = kpiRequestRepo;
        _kpiTotalScoreRepo = kpiTotalScoreRepo;


    }

    public async Task<List<DealineManagementDto>> GetDealineManagement(Guid userId)
    {
        var now = DateTime.Now;
        var resultList = new List<DealineManagementDto>();

        var deadlines = await _dealineKPISubmitManagementRepo.GetAllAsync();
        var totalScores = (await _kpiTotalScoreRepo.GetAllAsync())
            .Where(ts => ts.CreatedBy == userId && ts.IsActive)
            .ToList();
        // Sắp xếp deadline theo thứ tự Year -> Month
        var orderedDeadlines = deadlines
            .OrderBy(d => d.Year)
            .ThenBy(d => d.Month)
            .ToList();

        foreach (var deadline in orderedDeadlines)
        {
            if (!(deadline.StartDate <= now && deadline.EndDate >= now))
                continue;
            // check tháng nào được approval thì bỏ ra (cùng năm và tháng)
            var checktotalScoresApproval = totalScores.Any(x => x.Status == StatusKPIRequestType.Approved
                && x.Year == deadline.Year
                && x.Month == deadline.Month);
            if (checktotalScoresApproval) continue;

            // Check WaitingForApproval (cùng bản ghi active)
            var checktotalScores = totalScores.Any(x => x.Status == StatusKPIRequestType.WaitingForApproval);
            if (checktotalScores) return new List<DealineManagementDto>();

            // Check Status tháng trước đó (cùng năm / xử lý lùi sang T12 năm trước nếu là T1)
            int prevMonth = deadline.Month == 1 ? 12 : deadline.Month - 1;
            int prevYear = deadline.Month == 1 ? deadline.Year - 1 : deadline.Year;

            var monthBefore = totalScores
                .Where(x => x.Year == prevYear && x.Month == prevMonth)
                .OrderByDescending(x => x.CreatedDate)
                .FirstOrDefault()?.Status == StatusKPIRequestType.Rejected;

            if (monthBefore)
            {
                var prevDeadline = orderedDeadlines.FirstOrDefault(x =>
                    x.Year == prevYear &&
                    x.Month == prevMonth &&
                    x.StartDate <= now &&
                    x.EndDate >= now);

                if (prevDeadline == null)
                {
                    return new List<DealineManagementDto>();
                }

                return new List<DealineManagementDto>
                {
                    new DealineManagementDto
                    {
                        Id = prevDeadline.Id,
                        StartDate = prevDeadline.StartDate,
                        EndDate = prevDeadline.EndDate,
                        CreatedDate = prevDeadline.CreatedDate,
                        Year = prevDeadline.Year,
                        Month = prevDeadline.Month
                    }
                };
            }

            return new List<DealineManagementDto>
            {
                new DealineManagementDto
                {
                    Id = deadline.Id,
                    StartDate = deadline.StartDate,
                    EndDate = deadline.EndDate,
                    CreatedDate = deadline.CreatedDate,
                    Year = deadline.Year,
                    Month = deadline.Month
                }
            };
        }


        return resultList;
    }

}
