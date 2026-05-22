using EmergencyDispatch.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
builder.Services.AddSingleton<IResourceRepository, TexasResourceRepository>();
builder.Services.AddScoped<IDispatchService, DispatchService>();

var app = builder.Build();
if (!app.Environment.IsDevelopment()) { app.UseExceptionHandler("/Error"); app.UseHsts(); }
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapRazorPages();
app.MapGet("/", context => { context.Response.Redirect("/Dispatch/Index"); return Task.CompletedTask; });
app.Run();
