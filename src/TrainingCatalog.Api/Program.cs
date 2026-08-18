using TrainingCatalog.Infrastructure;
using TrainingCatalog.Api.Trainings;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("TrainingCatalog")
	?? throw new InvalidOperationException("Connection string 'TrainingCatalog' was not configured.");

builder.Services.AddTrainingCatalogInfrastructure(connectionString);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.MapTrainingEndpoints();

app.Run();
