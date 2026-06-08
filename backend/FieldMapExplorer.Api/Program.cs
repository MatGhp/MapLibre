using FieldMapExplorer.Api.Data;
using FieldMapExplorer.Api.Mapping;
using FieldMapExplorer.Api.Middleware;
using FieldMapExplorer.Api.Services;
using Microsoft.EntityFrameworkCore;
using Serilog;

// Configure Serilog early so startup errors are also captured
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((ctx, services, config) =>
        config.ReadFrom.Configuration(ctx.Configuration)
              .WriteTo.Console());

    builder.Services.AddControllers();

    // Swagger/OpenAPI
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(opts =>
    {
        opts.SwaggerDoc("v1", new() { Title = "Field Map Explorer API", Version = "v1" });
    });

    // EF Core — in-memory database for demo
    builder.Services.AddDbContext<FieldDbContext>(opts =>
        opts.UseInMemoryDatabase("FieldMapExplorer"));

    // AutoMapper — scans this assembly for profiles (FieldMappingProfile)
    builder.Services.AddAutoMapper(typeof(FieldMappingProfile).Assembly);

    // Application services
    builder.Services.AddScoped<IFieldService, FieldService>();

    // CORS — allow Angular dev server (ng serve) and Ionic dev server ports
    builder.Services.AddCors(opts =>
        opts.AddDefaultPolicy(policy =>
            policy.WithOrigins("http://localhost:4200", "http://localhost:8100", "http://localhost:5173")
                  .AllowAnyHeader()
                  .AllowAnyMethod()));

    var app = builder.Build();

    // Seed demo data on startup
    using (var scope = app.Services.CreateScope())
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<FieldDbContext>();
        await FieldSeeder.SeedAsync(dbContext);
    }

    app.UseMiddleware<ErrorHandlingMiddleware>();

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseSerilogRequestLogging();
    app.UseCors();
    app.UseAuthorization();
    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application start-up failed");
}
finally
{
    Log.CloseAndFlush();
}
