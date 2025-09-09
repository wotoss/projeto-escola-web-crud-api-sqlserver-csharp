using Microsoft.EntityFrameworkCore;
using ProjetoEscola.Libary;
using ProjetoEscola.Libary.Repository;
using ProjetoEscola.Libary.Repository.Interfaces;
using ProjetoEscola.Libary.Services;
using ProjetoEscola.Libary.Services.Interfaces;
using ProjetoEscola.Libary.Configurations;

var builder = WebApplication.CreateBuilder(args);

// ?? Connection String (pega do appsettings.json)
builder.Services.AddDbContext<EscolaContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ?? Injeta Repository e Service
builder.Services.AddScoped<IProfessorRepository, ProfessorRepository>();
builder.Services.AddScoped<IProfessorService, ProfessorService>();

// ?? Controllers + Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddDependencyInjection();
//builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();



// ?? Middleware padrão
/*if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}*/

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();


