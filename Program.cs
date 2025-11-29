var builder = WebApplication.CreateBuilder(args);

// Add MVC controllers & views
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Enable static files (wwwroot)
app.UseStaticFiles();

// Enable routing
app.UseRouting();

// Global error handler
app.UseExceptionHandler("/Home/Error");

// Add authorization if needed
app.UseAuthorization();

app.MapGet("/hello", () => "Hello from Minimal API!");

app.MapGet("/", () => "Hello World!");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
