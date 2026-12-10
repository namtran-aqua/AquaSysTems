using AquaSolution.Data.Data.Entities.Scraps;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AquaSolution.Data.Data.MappingConfigurations.Scraps
{
    public class ScrapReceiverConfiguration : IEntityTypeConfiguration<ScrapReceiver>
    {
        public void Configure(EntityTypeBuilder<ScrapReceiver> builder)
        {
            builder.ToTable("tbl_ScrapReceivers", schema: "ScrapManagement");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.FactoryId).IsRequired();
            builder.Property(x => x.UserId).IsRequired();
            builder.Property(x => x.Note).HasMaxLength(500);
            builder.Property(x => x.IsActive).HasDefaultValue(true);
            builder.Property(x => x.CreatedDate).HasDefaultValueSql("GETDATE()");
        }
    }
}
