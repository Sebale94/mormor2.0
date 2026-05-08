using Api.Helpers;
using Core.Interfaces;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<MormorsContext>(options =>
{
    options.UseSqlite(builder.Configuration.GetConnectionString("sqlite"));
    //options.UseSqlServer(builder.Configuration.GetConnectionString("MySqlConnection"));
});

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));




builder.Services.AddAutoMapper(options =>
{
    options.AddProfile<MappingProfiels>();
});


builder.Services.AddControllers();
var app = builder.Build();


var seeder = new SeedDb();
await seeder.InitDb(app.Services);

app.MapControllers();


app.Run();
