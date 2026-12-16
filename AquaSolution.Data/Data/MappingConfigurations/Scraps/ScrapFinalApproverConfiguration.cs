using AquaSolution.Data.Data.Entities.Scraps;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AquaSolution.Data.Data.MappingConfigurations.Scraps
{
    public class ScrapFinalApproverConfiguration : IEntityTypeConfiguration<ScrapFinalApprover>
    {
        public void Configure(EntityTypeBuilder<ScrapFinalApprover> builder)
        {
            builder.ToTable("tbl_ScrapFinalApprovers", schema: "ScrapManagement");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.UserId).IsRequired();
            builder.Property(x => x.Note).HasMaxLength(500);
            builder.Property(x => x.IsActive).HasDefaultValue(true);
            builder.Property(x => x.CreatedDate).HasDefaultValueSql("GETDATE()");
        }
    }
}
