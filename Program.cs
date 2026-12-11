var builder = WebApplication.CreateBuilder(args);

// Register Controller support
builder.Services.AddControllers();

// Generate the OpenAPI (JSON) description of our API
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();   // serves /openapi/v1.json

    // Simple Swagger UI page at /swagger (no NuGet package needed;
    // it loads the Swagger UI files from a CDN, so internet is required).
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

app.MapControllers();   // connects URLs to controller methods

app.Run();
