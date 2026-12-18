using gymsystem.Repoistiores;
using Microsoft.EntityFrameworkCore;
using gymsystem;


public class program
{
    public static void Main (string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        // Add services to the container.
        builder.Services.AddControllersWithViews();
        builder.Services.AddScoped<IPlanRepoistiores, PlanRepositories>();
        builder.Services.AddDbContext<GymDbContext>(options =>
        {
            // options.UseSqlServer(builder.Configuration.GetSection("ConnectionStrings")["DefaultConnection"]);

            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            // options.UseSqlServer(builder.Configuration.GetSection["ConnectionStrings:DefaultConnection"]);

        });

        var app = builder.Build();

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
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


//var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
//builder.Services.AddDbContext<GymDbContext>(options =>
//    options.UseSqlServer(connectionString));


// Configure the HTTP request pipeline.
