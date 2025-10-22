var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddCors((cors) =>
{
    cors.AddPolicy("AllowLocalhost4200", Policy =>
    {
        Policy.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod();
    });
});
var app = builder.Build();

// Configure the HTTP request pipeline.


app.UseCors("AllowLocalhost4200");
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
