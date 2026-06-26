using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.OpenApi;
using PC212206.U202312566.Capbase.Platform.Paperwork.Resources;
using PC212206.U202312566.Capbase.Platform.Shared.Infrastructure.Interfaces.AspNetCore.Configuration;
using PC212206.U202312566.Shippo.Platform.Resources.Errors;
using PC212206.U202312566.Shippo.Platform.Resources.Shared;
using PC212206.U202312566.Shippo.Platform.Shared.Domain.Repositories;
using PC212206.U202312566.Shippo.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using PC212206.U202312566.Shippo.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using PC212206.U202312566.Shippo.Platform.Shared.Infrastructure.Pipeline.Middleware.Extensions;
using PC212206.U202312566.Shippo.Platform.Shared.Interfaces.Rest.ProblemDetails;
using PC212206.U202312566.Shippo.Platform.Shipping.Application.CommandServices;
using PC212206.U202312566.Shippo.Platform.Shipping.Application.Internal.CommandServices;
using PC212206.U202312566.Shippo.Platform.Shipping.Domain.Repositories;
using PC212206.U202312566.Shippo.Platform.Shipping.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

var builder = WebApplication.CreateBuilder(args);

// ── Routing ───────────────────────────────────────────────────────
builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddControllers(options =>
        options.Conventions.Add(new KebabCaseRouteNamingConvention()))
    .AddDataAnnotationsLocalization();

// ── ProblemDetails ────────────────────────────────────────────────
builder.Services.AddProblemDetails();


// ── Swagger ───────────────────────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "PC212258.U202312566.Shippo.Platform",
        Version = "v1",
        Description = "Shippo Platform API"
    });
    options.EnableAnnotations();
});

// ── Localization ──────────────────────────────────────────────────
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
builder.Services.AddSingleton<IStringLocalizer<ErrorMessages>, StringLocalizer<ErrorMessages>>();
builder.Services.AddSingleton<IStringLocalizer<CommonMessages>, StringLocalizer<CommonMessages>>();
builder.Services.AddSingleton<IStringLocalizer<PaperworkMessages>, StringLocalizer<PaperworkMessages>>();

// ── ProblemDetailsFactory ─────────────────────────────────────────
builder.Services.AddSingleton<ProblemDetailsFactory>();


// ── EF Core + MySQL ───────────────────────────────────────────────
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>((serviceProvider, options) =>
    options.UseMySQL(connectionString!)
        .UseLoggerFactory(serviceProvider.GetRequiredService<ILoggerFactory>()));


// ── DI Shared ─────────────────────────────────────────────────────
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// ── DI Paperwork ──────────────────────────────────────────────────
builder.Services.AddScoped<IShipmentRepository, ShipmentRepository>();
builder.Services.AddScoped<IShipmentCommandServices, ShipmentCommandService>();

// ── Build ─────────────────────────────────────────────────────────
var app = builder.Build();


// ── Migraciones automáticas ───────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.Migrate();
}

// ── Pipeline ──────────────────────────────────────────────────────
app.UseGlobalExceptionHandler();

var supportedCultures = new[] { "en", "en-US", "es", "es-PE" };
var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture("en")
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures);

app.UseRequestLocalization(localizationOptions);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();

/**
que instalar:
TODO DENTRO DEL PROYECTO
    - Para mediatR inatalr: dotnet add package MediatR
    - Ahora esto para EntityFrameworkCore: dotnet add package Microsoft.EntityFrameworkCore
    - Humanizer: dotnet add package Humanizer
    - para el swagger y el desription: dotnet add package Swashbuckle.AspNetCore.Annotations 

    para el program cs:
     - dotnet add package Swashbuckle.AspNetCore                                                                                                                     
    - dotnet add package MySql.EntityFrameworkCore 



----------------------    FINAL DE TODO  --------------------
No te olvides del Shared / infrastructure/ persistence appDbCOntext

    Falta el paquete de diseño de EF. Instálalo con:
bash
    - dotnet ef migrations add InitialCreate
    - dotnet add package Microsoft.EntityFrameworkCore.Design
    **/
