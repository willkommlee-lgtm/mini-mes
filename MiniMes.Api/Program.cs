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
    // Swagger UI over the built-in OpenAPI document, development only.
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "MiniMes API v1"));
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
