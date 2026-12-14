using Microsoft.EntityFrameworkCore;
using RecallFinder.Data;

var builder = WebApplication.CreateBuilder(args);

// Register MVC and the SQLite database
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

var app = builder.Build();

// Create the database and load the FDA dataset on first run
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    db.Database.EnsureCreated();

    try
    {
        var excelPath = Path.Combine(app.Environment.ContentRootPath, "Data", "FDAdataset.xlsx");
        int added = DataSeeder.Seed(db, excelPath);
        if (added > 0)
        {
            logger.LogInformation("Loaded {Count} notices from the dataset", added);
        }
    }
    catch (Exception ex)
    {
        // The app still starts so the error can be seen, but there will be no notices
        logger.LogError(ex, "Could not load the FDA dataset");
    }
}

// Show a friendly error page outside development
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Notices/Error");
}

// Show a proper page for errors like 404 Not Found instead of a blank screen
app.UseStatusCodePagesWithReExecute("/Notices/Error", "?code={0}");

app.UseRouting();

// Default page is the notice search
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Notices}/{action=Index}/{id?}");

app.Run();
