using gymsystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace gymsystem.Configurations
{
    public class TrainerConfigurations : GymUserConfiguration<Trainer>, IEntityTypeConfiguration<Trainer>
    {
        public new void Configure(EntityTypeBuilder<Trainer> builder)
        {
            builder.Property(x => x.HireDate)
               .HasDefaultValueSql("GETDATE()");

            builder.Property(x => x.CreateedAt)
               .HasDefaultValueSql("GETDATE()");

            base.Configure(builder);
        }


    }
   
}
