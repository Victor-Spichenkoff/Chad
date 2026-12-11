using Chad.Application;
using Chad.Infrastructure;
using Chad.API.Extensions;
using Chad.API.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddApiServices();
builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

//Para customizar a resposta, utilizar:
builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
    {
        context.ProblemDetails.Extensions["traceId"] =
            context.HttpContext.TraceIdentifier;

        context.ProblemDetails.Extensions["timestamp"] =
            DateTime.UtcNow;
    };
});
builder.Services.AddExceptionHandler<AppExceptionHandler>();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();// Fallback, erros não tratados

// Sobrescreve o que for preciso para testes em dev
// Nunca subir o arquivo DeveloperExtensions.LOCAL
DeveloperExtensions.ConfigureBuilder(builder);

var app = builder.Build();

app.UseExceptionHandler();

app.UseCors("DefaultPolicy");

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.EnablePersistAuthorization();
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Chad API V1");
    c.SwaggerEndpoint("/swagger/v2/swagger.json", "Chad API V2");
    // c.RoutePrefix = string.Empty; // caso queira o swagger abrindo em "/"
});


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

DeveloperExtensions.ConfigureAppBeforeRun(app);

app.Run();

public partial class Program { }
