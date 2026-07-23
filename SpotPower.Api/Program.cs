using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Quartz;
using SpotPower.Api;
using SpotPower.Api.Endpoints;
using SpotPower.Core;
using SpotPower.Infrastructure;
using QuartzOptions = SpotPower.Core.QuartzOptions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSpotPowerSqlite(builder.Configuration);

builder.Services.Configure<OmieOptions>(builder.Configuration.GetSection(OmieOptions.SectionName));
builder.Services.Configure<QuartzOptions>(builder.Configuration.GetSection(QuartzOptions.SectionName));

builder.Services.AddHttpClient<IOmieClient, OmieClient>((sp, client) =>
{
    var options = sp.GetRequiredService<IOptions<OmieOptions>>().Value;
    client.BaseAddress = new Uri(options.BaseUrl);
    client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
});

builder.Services.AddScoped<IOmieParser, OmieParser>();
builder.Services.AddScoped<IOmieImporter, OmieImporter>();
builder.Services.AddScoped<IAuctionResultQueryService, AuctionResultQueryService>();
builder.Services.AddScoped<OmieImportJob>();

builder.Services.AddQuartz(q =>
{
    q.AddJob<OmieImportJob>(opts => opts.WithIdentity("omie-import-job"));
    q.AddTrigger(opts => opts
        .ForJob("omie-import-job")
        .WithIdentity("omie-import-trigger")
        .StartNow()
        .WithSimpleSchedule(x => x
            .WithIntervalInMinutes(builder.Configuration.GetValue<int>($"{QuartzOptions.SectionName}:IntervalMinutes"))
            .RepeatForever()));
});

builder.Services.AddQuartzHostedService(options => options.WaitForJobsToComplete = false);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<SpotPowerDbContext>();
    await dbContext.Database.MigrateAsync();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapAuctionResultsEndpoints();

app.Run();
