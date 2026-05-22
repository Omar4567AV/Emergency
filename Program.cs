using EmergencyDispatch.Data;
using EmergencyDispatch.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddDbContext<DispatchDbContext>(opt =>
    opt.UseInMemoryDatabase("DispatchDb"));
builder.Services.AddScoped<IResourceRepository, TexasResourceRepository>();
builder.Services.AddScoped<IDispatchService, DispatchService>();

var app = builder.Build();

// Seed the fake database on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DispatchDbContext>();
    if (!db.Centers.Any())
    {
        db.Centers.AddRange(TexasResourceDatabase.GetCenters());
        db.Hospitals.AddRange(TexasResourceDatabase.GetHospitals());
        db.SaveChanges();
    }
}

if (!app.Environment.IsDevelopment()) { app.UseExceptionHandler("/Error"); app.UseHsts(); }
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapRazorPages();
app.MapGet("/", context => { context.Response.Redirect("/Dispatch/Index"); return Task.CompletedTask; });
app.Run();
