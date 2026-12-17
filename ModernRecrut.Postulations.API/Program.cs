using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using ModernRecrut.Postulations.API.Data;
using ModernRecrut.Postulations.API.Interfaces;
using ModernRecrut.Postulations.API.Services;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen((c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API Gestion des Postulations",
        Version = "v1",
        Description = "API qui permet de postuler aux offres d'emploi de l'entreprise ModernRecrut",
        License = new OpenApiLicense
        {
            Name = "Apache 2.0",
            Url = new Uri("http://www.apache.org")
        },
        Contact = new OpenApiContact
        {
            Name = "Mamadou Diallo et Yvan Ngantchou",
            Email = "modern.it@modern-ti.com",
            Url = new Uri("https://modern-ti.com/")
        }
    });
    //Activation du support des commentaires XML dans Swagger UI
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);
}

    ));
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<PostulationDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("PostulationConnection")
    )
);

builder.Services.AddScoped<IEvaluationService, GenererEvaluationService>();
builder.Services.AddScoped<IPostulationService, PostulationService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
