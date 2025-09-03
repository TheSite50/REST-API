using Microsoft.EntityFrameworkCore;
using REST_API;

var builder = WebApplication.CreateBuilder(args);
{
    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();  // potrzebne dla swagger
    builder.Services.AddSwaggerGen();
}

//builder.Services.AddDbContext<ShopContext>(options => options.UseSqlite("Nazwa bazy danych"));
builder.Services.AddDbContext<ShopContext>(options => options.UseInMemoryDatabase("Test_Database"));

var app = builder.Build();
{
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();          // generuje plik JSON z opisem API
        app.UseSwaggerUI();        // interaktywne UI swaggera
    }

    app.UseHttpsRedirection();

    app.UseAuthorization();

    app.MapControllers();

    app.Run();
}
