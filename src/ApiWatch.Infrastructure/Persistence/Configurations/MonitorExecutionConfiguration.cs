using ApiWatch.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiWatch.Infrastructure.Persistence.Configurations
{
    public class MonitorExecutionConfiguration : IEntityTypeConfiguration<MonitorExecution>
    {
        public void Configure(EntityTypeBuilder<MonitorExecution> builder)
        {
            builder.ToTable("MonitorExecutions");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.ErrorMessage)
                .HasMaxLength(MonitorExecution.ErrorMessageMaxLength);

            builder.HasOne<ApiMonitor>()
                .WithMany()
                .HasForeignKey(x => x.MonitorId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => new { x.MonitorId, x.StartedAt })
                .IsDescending(false, true);
        }
    }
}