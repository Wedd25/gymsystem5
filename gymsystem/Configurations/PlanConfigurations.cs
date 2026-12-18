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

            builder.ToTable(t =>
            {

                t.HasCheckConstraint("PlanDurationDays", "PlanDurationDays between 1 and 365");

            });
        }
    }
}
