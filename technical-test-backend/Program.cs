using Microsoft.OpenApi.Models;
using Module.Properties;
using technical_test_backend.Common;
using technical_test_backend.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder
    .Services.AddControllers()
    .AddNewtonsoftJson(options =>
    {
        options.SerializerSettings.NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Property API", Version = "v1" });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy(
        "DevCors",
        builder =>
        {
            builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
        }
    );
});

builder.Services.Configure<StoreDatabaseSettings>(
    builder.Configuration.GetSection("TechnicalTestDatabase")
);

InjectionDependences.RegisterServices(builder.Services);

var app = builder.Build();
app.UseCors("DevCors");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseMiddleware<ExceptionMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.Run();
