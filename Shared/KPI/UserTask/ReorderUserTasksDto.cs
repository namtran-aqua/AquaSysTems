namespace AquaSolution.Shared.KPI.UserTask
{
    public class ReorderUserTasksDto
    {
        public Guid UserId { get; set; }
        public List<UserTaskOrderItemDto> Items { get; set; } = new();
    }

    public class UserTaskOrderItemDto
    {
        public Guid TaskId { get; set; }
        public int Index { get; set; }
    }
}
