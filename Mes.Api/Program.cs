using System.Text.Json.Serialization;
using Mes.Api.Features.WorkOrders;
using Mes.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddScoped<IWorkOrderQueryService, WorkOrderQueryService>();
builder.Services.AddScoped<IWorkOrderCommandService, WorkOrderCommandService>();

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
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "MES API v1"));
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
