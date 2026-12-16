using ApiWatch.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiWatch.Infrastructure.Persistence.Configurations
{
    public class MonitorAssertionConfiguration : IEntityTypeConfiguration<MonitorAssertion>
    {
        public void Configure(EntityTypeBuilder<MonitorAssertion> builder)
        {
            builder.ToTable("MonitorAssertions");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.JsonPath)
                .HasMaxLength(MonitorAssertion.JsonPathMaxLength);

            builder.Property(x => x.ExpectedValue)
                .IsRequired()
                .HasMaxLength(MonitorAssertion.ExpectedValueMaxLength);

            builder.HasOne<ApiMonitor>()
                .WithMany(m => m.Assertions)
                .HasForeignKey(x => x.MonitorId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}