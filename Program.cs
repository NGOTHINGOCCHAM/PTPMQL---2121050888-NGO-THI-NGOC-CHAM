using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using QuanLyKetQuaThiCNTT.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
var databaseConnection = new SqliteConnectionStringBuilder(
    builder.Configuration.GetConnectionString("ExamDatabase"));
if (!Path.IsPathRooted(databaseConnection.DataSource))
{
    databaseConnection.DataSource = Path.Combine(builder.Environment.ContentRootPath, databaseConnection.DataSource);
}

builder.Services.AddDbContext<ExamDbContext>(options =>
    options.UseSqlite(databaseConnection.ToString()));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.MapStaticAssets();

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ExamDbContext>();
    await db.Database.EnsureCreatedAsync();
    await ExamDbInitializer.SeedAsync(db);
}

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Results}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
