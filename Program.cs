
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File(
        "logs/student-api-.txt",
        rollingInterval: RollingInterval.Day
    )
    .CreateLogger();

// Connect Serilog with ASP.NET Core
builder.Host.UseSerilog();

// Register Controller support
builder.Services.AddControllers();

// Generate OpenAPI description
builder.Services.AddOpenApi();

var app = builder.Build();

// Log HTTP requests
app.UseSerilogRequestLogging();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.MapGet("/swagger", () => Results.Content("""
        <!DOCTYPE html>
        <html>
        <head>
          <title>Student Directory API - Swagger UI</title>
          <link rel="stylesheet" href="https://unpkg.com/swagger-ui-dist@5/swagger-ui.css" />
        </head>
        <body>
          <div id="swagger-ui"></div>
          <script src="https://unpkg.com/swagger-ui-dist@5/swagger-ui-bundle.js"></script>
          <script>
            window.onload = () => {
              SwaggerUIBundle({ url: '/openapi/v1.json', dom_id: '#swagger-ui' });
            };
          </script>
        </body>
        </html>
        """, "text/html"));
}

app.UseAuthorization();

app.MapControllers();

app.Run();
