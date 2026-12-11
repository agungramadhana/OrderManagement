using Microsoft.EntityFrameworkCore;
using OrderManagement.Application;
using OrderManagement.Infrastructure;
using OrderManagement.Persistance;
using OrderManagement.Shared;
using OrderManagement.WebApi.Infrastructures;
using OrderManagement.WebApi.Infrastructures.Filters;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((ctx, cfg) =>
    cfg.ReadFrom.Configuration(ctx.Configuration)
       .Enrich.FromLogContext()
       .Enrich.WithMachineName()
       .Enrich.WithThreadId()
       .WriteTo.Console(new Serilog.Formatting.Compact.CompactJsonFormatter())
       .WriteTo.File(
           new Serilog.Formatting.Compact.CompactJsonFormatter(),
           path: "logs/app-.log",
           rollingInterval: RollingInterval.Day,
           retainedFileCountLimit: 7));

builder.Services.AddControllers(options =>
{
    options.Filters.Add<BaseResponseHandling>();
});

//filter
builder.Services.AddScoped<IdempotencyKeyFilter>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient();

#region Dependency Injection
builder.Services.AddApplication();
builder.Services.AddShared();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddPersistance(builder.Configuration);
#endregion

builder.Services.Configure<RouteOptions>(options => options.LowercaseUrls = true);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCustomExceptionHandler();
app.UseSerilogRequestLogging();
app.UseHttpsRedirection();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.Migrate();
}

app.Run();

public partial class Program { }
