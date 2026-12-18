using Microsoft.Extensions.Logging.Console;
using ModernRecrut.MVC.Interfaces;
using ModernRecrut.MVC.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ModernRecrut.MVC.Data;
using ModernRecrut.MVC.Models;


var builder = WebApplication.CreateBuilder(args);

// Configuration des niveaux de journalisation
builder.Logging.AddFilter<ConsoleLoggerProvider>(
    "Microsoft.AspNetCore",
    LogLevel.Warning
);



builder.Logging.ClearProviders();

builder.Logging.AddConsole();

builder.Logging.AddEventLog();

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddRazorPages();


builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddDefaultIdentity<ModernRecrut.MVC.Data.ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();


builder.Services.AddHttpContextAccessor();

builder.Services.AddHttpClient<IEmploisService, EmploisServiceProxy>(
    client =>
    {
        client.BaseAddress =
            new Uri(builder.Configuration.GetValue<string>("UrlApiEmplois"));
    });

builder.Services.AddHttpClient<IFavorisService, FavorisServiceProxy>(
    client =>
    {
        client.BaseAddress =
            new Uri(builder.Configuration.GetValue<string>("UrlApiFavoris"));
    });

builder.Services.AddHttpClient<IDocumentsService, DocumentsServiceProxy>(
    client =>
    {
        client.BaseAddress = 
            new Uri(builder.Configuration.GetValue<string>("UrlApiDocument"));
    });

builder.Services.AddHttpClient<IPostulationService, PostulationServiceProxy>(
    client =>
    {
        client.BaseAddress = new Uri(
            builder.Configuration.GetValue<string>("UrlApiPostulations")!
        );
    });

builder.Services.AddHttpClient<IDocumentsService, DocumentsServiceProxy>();


builder.Services.AddHttpClient<IPostulationService, PostulationServiceProxy>();


builder.Services.AddScoped<IConsultationDocumentsService, ConsultationDocumentsService>();



var app = builder.Build();



// Configure the HTTP request pipeline.
//if (!app.Environment.IsDevelopment())
//{
//    app.UseExceptionHandler("/Home/Error");
//    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
//    app.UseHsts();
//}
app.UseExceptionHandler("/Errors");

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.UseStatusCodePagesWithRedirects("/Errors/HttpError?statusCode={0}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();

