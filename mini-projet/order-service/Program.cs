using Microsoft.EntityFrameworkCore;
using restapi_test.Context;
using restapi_test.Services;

var builder = WebApplication.CreateBuilder(args);

// Controllers + Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Connexion MySQL (orders_db)
var conn = builder.Configuration.GetConnectionString("OrdersDB");
builder.Services.AddDbContext<OrdersDbContext>(opt =>
    opt.UseMySql(conn, ServerVersion.AutoDetect(conn)));

// Client HTTP pour appeler le Service Catalogue (Spring Boot port 8080)
builder.Services.AddHttpClient<CatalogService>();

var app = builder.Build();

// Swagger disponible pour les tests
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();
app.Run();
