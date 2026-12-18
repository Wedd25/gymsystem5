using gymsystem;
using gymsystem.Contexts;
using gymsystem.Profiles;
using gymsystem.Repoistiores.Classes;
using gymsystem.Repoistiores.Interface;
using gymsystem.Repositories.Classes;
using gymsystem.Repositories.Interfaces;
using gymsystem.Services.Classes;
using gymsystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddControllersWithViews(o =>
        {
            // global Option
            o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
        });

        builder.Services.AddScoped<IPlanRepoistiores, PlanRepositories>();
        builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();
        builder.Services.AddScoped<IPlanService, PlanService>();
        builder.Services.AddScoped<IMemberRepositry, MemberRepositry>();
        builder.Services.AddScoped<IMemberService, MemberService>();
        builder.Services.AddScoped<ITrainerRepository, TrainerRepository>();
        builder.Services.AddScoped<ITrainerService, TrainerService>();

        builder.Services.AddDbContext<GymDbContext>(options =>
        {
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
        });

        builder.Services.AddAutoMapper(cfg =>
        {
            cfg.AddProfile<MappingProfile>();
        });
        var app = builder.Build();

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseRouting();

        app.UseAuthorization();

        app.MapStaticAssets();

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}")
            .WithStaticAssets();

        app.Run();
    }
}