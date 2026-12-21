namespace AquaSolution.Shared.Pages
{
    public class HandlePageDto
    {
        public Guid Id { get; set; }
        public Guid MenuId { get; set; }
        public string PageName { get; set; } = string.Empty;
        public string URL { get; set; } = string.Empty;
        public string? Icon { get; set; }
        public int? Order { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
