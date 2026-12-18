using gymsystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

public class GymDbContext : DbContext
{
    public GymDbContext()
    {
    }

    public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
    {
    }

    public DbSet<Plan> Plans { get; set; }

    //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    //{
    //    if (!optionsBuilder.IsConfigured)
    //    {
    //        optionsBuilder.UseSqlServer("Server=.;Database=GymDb;Trusted_Connection=true;Trust Server Certificate=True");
    //    }
    //}

 

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }


        #region DbSet
        public DbSet<Member> members { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Plan> Plan { get; set; }
        public DbSet<MemberShip> MemberShips { get; set; }

        #endregion
    }

