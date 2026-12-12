using AmericanAirlines.FleetManagement.u20221e646.Fleet.Application.Alc;
using AmericanAirlines.FleetManagement.u20221e646.Fleet.Application.Internal.QueryServices;
using AmericanAirlines.FleetManagement.u20221e646.Fleet.Application.QueryServices;
using AmericanAirlines.FleetManagement.u20221e646.Fleet.Domain.Repositories;
using AmericanAirlines.FleetManagement.u20221e646.Fleet.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using AmericanAirlines.FleetManagement.u20221e646.Fleet.Interfaces.Rest.Alc;
using AmericanAirlines.FleetManagement.u20221e646.FligthOperation.Application.CommandServices;
using AmericanAirlines.FleetManagement.u20221e646.FligthOperation.Application.Internal.CommandServices;
using AmericanAirlines.FleetManagement.u20221e646.FligthOperation.Domain.Repositories;
using AmericanAirlines.FleetManagement.u20221e646.FligthOperation.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using AmericanAirlines.FleetManagement.u20221e646.Shared.Domain.Repositories;
using AmericanAirlines.FleetManagement.u20221e646.Shared.Infrastructure.Interfaces.AspNetCore.Configuration;
using AmericanAirlines.FleetManagement.u20221e646.Shared.Infrastructure.Mediator.Cortex.Configuration;
using AmericanAirlines.FleetManagement.u20221e646.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using AmericanAirlines.FleetManagement.u20221e646.Shared.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;
using AmericanAirlines.FleetManagement.u20221e646.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using AmericanAirlines.FleetManagement.u20221e646.Shared.Infrastructure.Pipeline.Middleware.Components;
using AmericanAirlines.FleetManagement.u20221e646.Shared.Resources;
using AmericanAirlines.FleetManagement.u20221e646.Shared.Resources.Errors;
using Cortex.Mediator.Commands;
using Cortex.Mediator.DependencyInjection;
using ProblemDetailsFactory = AmericanAirlines.FleetManagement.u20221e646.Shared.Interfaces.Rest.ProblemDetails.ProblemDetailsFactory;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddControllers(options => options.Conventions.Add(new KebabCaseRouteNamingConvention()))
    .AddDataAnnotationsLocalization();

// ProblemDetails and exception handling
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Database context
builder.Services.AddDbContext<AppDbContext>((serviceProvider, options) =>
{
    var connectionStringTemplate = builder.Configuration.GetConnectionString("DefaultConnection");
    if (string.IsNullOrWhiteSpace(connectionStringTemplate))
        throw new InvalidOperationException("Database connection string is not set in the configuration.");

    var connectionString = Environment.ExpandEnvironmentVariables(connectionStringTemplate);

    options.UseMySQL(connectionString)
        .UseLoggerFactory(serviceProvider.GetRequiredService<ILoggerFactory>())
        .AddInterceptors(serviceProvider.GetRequiredService<DispatchDomainEventsInterceptor>())
        .EnableDetailedErrors();

    if (builder.Environment.IsDevelopment())
        options.EnableSensitiveDataLogging();
});

// Localization (en, es)
builder.Services.AddLocalization();
builder.Services.AddSingleton<IStringLocalizer<ErrorMessages>, StringLocalizer<ErrorMessages>>();
builder.Services.AddSingleton<IStringLocalizer<CommonMessages>, StringLocalizer<CommonMessages>>();
builder.Services.AddSingleton<ProblemDetailsFactory>();

// OpenAPI documentation
builder.Services.AddOpenApi();

// Shared Bounded Context
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<DispatchDomainEventsInterceptor>();

// FlightOperation Bounded Context
builder.Services.AddScoped<IFlightRepository, FligthRepository>();
builder.Services.AddScoped<IFligthCommandService, FligthCommandService>();
    
// Fleet Bounded Context
builder.Services.AddScoped<IAircraftRepository, AircraftRepository>();
builder.Services.AddScoped<IAircraftQueryService, AircraftQueryService>();
builder.Services.AddScoped<IFleetContextFacade, FleetContextFacade>();

// Mediator
builder.Services.AddScoped(typeof(ICommandPipelineBehavior<>), typeof(LoggingCommandBehavior<>));
builder.Services.AddScoped(typeof(ICommandPipelineBehavior<>), typeof(ExceptionHandlingCommandBehavior<>));
builder.Services.AddScoped(typeof(ICommandPipelineBehavior<>), typeof(TransactionCommandBehavior<>));
builder.Services.AddCortexMediator([typeof(Program)]);

var app = builder.Build();

// Create the database and its tables on startup
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();
}

app.UseExceptionHandler();

var supportedCultures = new[] { "en", "es" };
app.UseRequestLocalization(new RequestLocalizationOptions()
    .SetDefaultCulture(supportedCultures[0])
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures));

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();