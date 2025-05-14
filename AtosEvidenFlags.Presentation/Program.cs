using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.BLL.Services;
using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.DAL.Models;
using AtosEvidenFlags.DAL.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// Inject Services
builder.Services.AddScoped<IKlantenService, KlantenService>();
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
builder.Services.AddScoped<IPasswordHasher<WerknemersModel>, PasswordHasher<WerknemersModel>>();
builder.Services.AddScoped<IOfferteVlagMastService, OfferteVlagMastService>();

// Inject Repos
builder.Services.AddScoped<IKlantenRepo, KlantenRepo>();
builder.Services.AddScoped<IOrderBedrukteVlaggenRepo, OrderBedrukteVlaggenRepo>();
builder.Services.AddScoped<IOrderVlaggenMastRepo, OrderVlaggenMastRepo>();
builder.Services.AddScoped<IOrderBetalingRepo, OrderBetalingRepo>();
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<PrijsopgaveVlaggenEnMastenRepo>();

// Register ApplicationDbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))
    )
);

builder
    .Services.AddAuthentication("Cookies")
    .AddCookie(
        "Cookies",
        options =>
        {
            options.LoginPath = "/Klanten/Klanten"; // Change this to your actual login path
            options.AccessDeniedPath = "/Account/AccessDenied";
        }
    );

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60); // Adjust timeout
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

/* builder.Services.AddScoped<CsvImport>(provider => */
/* 	new CsvImport( */
/* 		provider.GetRequiredService<ApplicationDbContext>(), */
/* 		@"C:\Users\adm\Desktop\FilesForChange" */
/* 	) */
/* ); */

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

/* if (args.Contains("--import")) */
/* { */
/*     using var scope = app.Services.CreateScope(); */
/*     var csvImporter = scope.ServiceProvider.GetRequiredService<CsvImport>(); */
/*     await csvImporter.ImportAllCsvFilesAsync(); //This calls your working logic */
/*     return; // Exit the program after import */
/* } */

/* if (args.Contains("--import")) */
/* { */
/*     using var scope = app.Services.CreateScope(); */
/*     var csvImporter = scope.ServiceProvider.GetRequiredService<CsvImport>(); */
/*     await csvImporter.ImportAllCsvFilesAsync(); //This calls your working logic */
/*     return; // Exit the program after import */
/* } */

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();
app.UseAuthentication();

//app.MapStaticAssets();

app.MapControllerRoute(name: "default", pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
