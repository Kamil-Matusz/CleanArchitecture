using CleanArchitecture.Application;
using CleanArchitecture.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

#if (IsNet8)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
#else
builder.Services.AddOpenApi();
#endif

builder.Services
    .AddApplication(builder.Configuration)
    .AddInfrastructure();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
#if (IsNet8)
    app.UseSwagger();
    app.UseSwaggerUI();
#else
    app.MapOpenApi();
#endif
}

app.UseHttpsRedirection();

app.UseInfrastructure();

app.MapControllers();

app.Run();