var builder = WebApplication.CreateBuilder(args);

// Register services
builder.Services.AddControllers();

// Add services to the container.

var app = builder.Build();

// Configure the HTTP request pipeline.


app.MapGet("/", () => new { Name = "Product-Service", Message = "Running!" });

// 🔥 THIS IS REQUIRED
app.MapControllers();

app.Run();
