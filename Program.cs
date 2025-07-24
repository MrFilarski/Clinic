using Microsoft.EntityFrameworkCore;
using Clinic.Backend.Models;
using Clinic.Backend.Services;
using Clinic.Backend.Context;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Configure Entity Framework
builder.Services.AddDbContext<ClinicDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ClinicDbConnection")));

// Register services
builder.Services.AddScoped<AppointmentService>();
builder.Services.AddScoped<PersonService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios.
    app.UseHsts();
    app.UseHttpsRedirection(); // Only redirect in production
}

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<Clinic.Frontend.Components.App>()
    .AddInteractiveServerRenderMode();

app.Run();
