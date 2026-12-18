using gymsystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace gymsystem.Configurations
{
    public class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(x => x.Name)
                .HasColumnType("varchar")
                .HasMaxLength(50);

            builder.Property(x => x.Phone)
               .HasColumnType("varchar")
               .HasMaxLength(11);

            builder.HasIndex(x => x.Phone).IsUnique();
            builder.HasIndex(x => x.Email).IsUnique();

            builder.ComplexProperty(x => x.Address);
            builder.ToTable(static t =>

            {
                t.HasCheckConstraint("CheckEmail", "Email Like '_%@_%._%'");
            }
            );

        } }



namespace gymsystem.Configurations
    {
        public class MemberConfiguration : GymUserConfiguration<Member>, IEntityTypeConfiguration<Member>
        {
            public new void Configure(EntityTypeBuilder<Member> builder)
            {
                base.Configure(builder);
                builder.Property(x => x.CreateedAt)
                   .HasColumnName("JoinDate")
                   .HasDefaultValueSql("SETDATE()");

                builder.ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "Member_Phone",
                        "LEN(Phone) = 11 AND (Phone LIKE '010%' OR Phone LIKE '011%' OR Phone LIKE '012%' OR Phone LIKE '015%')"
                    );
                });
            }



        }
    }
}