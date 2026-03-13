var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Serve default file (index.html)
app.UseDefaultFiles();

// Serve static files from wwwroot
app.UseStaticFiles();

// Handle contact form submission
app.MapPost("/contact", async (HttpRequest request) =>
{
    var form = await request.ReadFormAsync();

    string name = form["name"];
    string problem = form["problem"];

    if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(problem))
    {
        return Results.Content("""
        <html>
        <body>
            <h1>Error</h1>
            <p>Name and problem are required.</p>
            <a href="/contact.html">Go back</a>
        </body>
        </html>
        """, "text/html");
    }

    return Results.Content($"""
    <html>
    <body>
        <h1>Thank you {name}!</h1>
        <p>Your question has been received.</p>
        <a href="/index.html">Back to home</a>
    </body>
    </html>
    """, "text/html");
});

app.Run();