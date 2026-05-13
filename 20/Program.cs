using pr19.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddScoped<IStudyTaskService,
    StudyTaskService>();

var app = builder.Build();

app.UseStaticFiles();

app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern:
    "{controller=Study}/{action=Upcoming}/{id?}");

app.Run();