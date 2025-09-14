using MoodPlaylist.SQLite.Repository;
using MoodPlaylist.SQLite.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Register DbContext with SQLite
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register services
builder.Services.AddScoped<IPlaylistService, PlaylistService>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Ensure database is created
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.EnsureCreated();
    
    // Seed initial moods if none exist
    if (!context.Moods.Any())
    {
        var initialMoods = new[]
        {
            new MoodPlaylist.SQLite.Repository.Models.Mood { Name = "Happy" },
            new MoodPlaylist.SQLite.Repository.Models.Mood { Name = "Sad" },
            new MoodPlaylist.SQLite.Repository.Models.Mood { Name = "Energetic" },
            new MoodPlaylist.SQLite.Repository.Models.Mood { Name = "Relaxed" },
            new MoodPlaylist.SQLite.Repository.Models.Mood { Name = "Romantic" },
            new MoodPlaylist.SQLite.Repository.Models.Mood { Name = "Focus" },
            new MoodPlaylist.SQLite.Repository.Models.Mood { Name = "Party" },
            new MoodPlaylist.SQLite.Repository.Models.Mood { Name = "Workout" }
        };
        
        context.Moods.AddRange(initialMoods);
        context.SaveChanges();
    }
}

app.Run();
