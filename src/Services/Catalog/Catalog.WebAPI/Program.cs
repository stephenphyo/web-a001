using Catalog.Infrastructure.DI;

var builder = WebApplication.CreateBuilder(args);

/*** Add Services to the Container ***/
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddCatalogInfrastructure(builder.Configuration, builder.Environment);

var app = builder.Build();

/*** Configure HTTP request pipeline ***/
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

/*** Middleware ***/
app.UseHttpsRedirection();
app.MapControllers();

app.Run();