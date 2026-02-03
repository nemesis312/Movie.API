using BoricuaCoder.API.CoreSetup.Extensions;
using Movie.API.Services;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddMemoryCache();
builder.Services.AddControllers();
builder.Services.AddCoreSetup(builder.Configuration);

builder.Services.AddHttpClient<IOmdbService, OmdbService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Omdb:BaseUrl"] ?? "https://www.omdbapi.com");
});
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.MapDefaultEndpoints();
app.UseCoreSetup();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();