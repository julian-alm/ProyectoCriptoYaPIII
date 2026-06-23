using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using BackendCriptoYa.Data;

var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
builder.Services.AddControllers(); //
// builder.Services.AddControllersWithViews(); 

builder.Services.AddDbContext<AppDBcontext>();

// Define la política CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("permitirTodos", policy =>
    {
        policy.AllowAnyOrigin().
        AllowAnyHeader().
        AllowAnyMethod();
    });
});

var app = builder.Build();

// Usa la política CORS
app.UseCors("permitirTodos");

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
//app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=api}/{action=Index}/{id?}");

app.Run();