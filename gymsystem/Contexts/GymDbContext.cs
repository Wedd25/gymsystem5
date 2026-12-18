using gymsystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace gymsystem.Contexts;

public class GymDbContext : DbContext
{
    public GymDbContext()
    {
    }

    public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }

    #region DbSet
    public DbSet<Member> Members { get; set; }
    public DbSet<Trainer> Trainers { get; set; }
    public DbSet<Session> Sessions { get; set; }
    public DbSet<Plan> Plan { get; set; }
    public DbSet<MemberShip> MemberShips { get; set; }
    #endregion
}