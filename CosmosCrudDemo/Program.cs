using CosmosCrudDemo.Models;
using CosmosCrudDemo.Repositories;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<CosmosDbSettings>(
    builder.Configuration.GetSection("CosmosDB"));

builder.Services.AddSingleton<CosmosClient>(sp =>
{
    var settings = sp.GetRequiredService<IOptions<CosmosDbSettings>>().Value;
    return new CosmosClient(settings.ConnectionString);
});

builder.Services.AddSingleton<Container>(sp =>
{
    var settings = sp.GetRequiredService<IOptions<CosmosDbSettings>>().Value;
    var client = sp.GetRequiredService<CosmosClient>();

    return client.GetContainer(settings.DatabaseId, settings.ContainerId);
});

builder.Services.AddScoped<CarRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
