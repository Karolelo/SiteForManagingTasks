using Microsoft.AspNetCore.SpaServices.AngularCli;
using SiteForManagingTasks.Data;
using SiteForManagingTasks.Services.Implementations;
using SiteForManagingTasks.Services.Interfaces;
using SiteForManagingTasks.Validator;

var builder = WebApplication.CreateBuilder(args);
/*builder.Services.AddSpaStaticFiles(configuration =>
{
    configuration.RootPath = "ClientApp/dist/client-app/browser"; // Dostosuj do nazwy projektu
});*/
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<MockDataStore>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<IAssignmentValidator, AssignmentValidator>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
/*app.UseSpaStaticFiles();

app.UseSpa(spa =>
{
    spa.Options.SourcePath = "ClientApp";

    if (app.Environment.IsDevelopment())
    {
        spa.UseAngularCliServer(npmScript: "start");
        // Lub: spa.UseProxyToSpaDevelopmentServer("http://localhost:4200");
    }
});*/
app.UseHttpsRedirection();
app.MapControllers();
app.Run();