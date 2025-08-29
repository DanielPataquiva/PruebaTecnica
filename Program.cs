using Microsoft.EmptyFrameworkCore;
using PruebaTecnicaAPI.Data;

var builder = WebApplication.CreateBuilder(args);


//config sql
builder.Services.AddDbContext<AppDbContext<AppDbContext>(optins =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddControllers();
builder.Services.AddEnpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
if(app.Enviroment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();