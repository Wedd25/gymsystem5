using gymsystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace gymsystem.Configurations
{
    public class SessionConfigurations : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(x => x.CreateedAt)
               .HasDefaultValueSql("GETDATE()");

            builder.ToTable(t =>
            {

                t.HasCheckConstraint("SessionCapacity", "Capacity between 1 and 25");
                t.HasCheckConstraint("SessionEndDate", "EndDate > StartDate");

            });

            builder.HasOne(x => x.Trainer)
                .WithMany(x => x.TrainerSessions)
                .HasForeignKey(x => x.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
