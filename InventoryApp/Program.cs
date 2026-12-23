using InventoryApp.Data;
using Microsoft.EntityFrameworkCore;

namespace InventoryApp;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddControllersWithViews();

        // Add In Memory Database for InventoryDBContext
        builder.Services.AddDbContext<InventoryDBContext>(options =>
            options.UseInMemoryDatabase("InventoryDB"));

        var app = builder.Build();

        // Configure the HTTP request pipeline.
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
            pattern: "{controller=Inventory}/{action=ViewItems}/{id?}")
            .WithStaticAssets();

        app.Run();
    }
}
