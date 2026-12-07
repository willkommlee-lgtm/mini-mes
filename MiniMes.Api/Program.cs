using System.Text.Json.Serialization;
using MiniMes.Api.Features.WorkOrders;
using MiniMes.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddScoped<IWorkOrderQueryService, WorkOrderQueryService>();

builder.Services
    .AddControllers()
    // Enums travel as names ("Released"), matching how they are stored in the database.
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
