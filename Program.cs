
using FarmAI.Api.Services;
using SmartAgriAI.API.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<CropRecommendationService>();

builder.Services.AddScoped<DiseaseDetectionService>();

builder.Services.AddScoped<MarketService>();

builder.Services.AddScoped<WeatherService>();

builder.Services.AddHttpClient<RagService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(60);
});

builder.Services.AddHttpClient<SoilService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(8);
});
// Allow the React development server
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("ReactApp");

app.UseAuthorization();

app.MapControllers();

app.Run();
