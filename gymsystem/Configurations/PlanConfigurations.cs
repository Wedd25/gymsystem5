using gymsystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace gymsystem.Configurations
{
    public class PlanConfigurations : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(x => x.CreateedAt)
                .HasDefaultValueSql("GETDATE()");

            builder.Property(p => p.Price)
                .HasPrecision(10, 2)
                .HasColumnType("decimal(10,2)");

            builder.Property(p => p.Description)
            .HasColumnName("Description");
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("DurationDays", "DurationDays BETWEEN 1 AND 365");
            });
        }
    }
}