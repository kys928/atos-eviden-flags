using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.BLL.Interfaces.TestingInterfaces;
using AtosEvidenFlags.BLL.Services;
using AtosEvidenFlags.BLL.Settings;
using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.DAL.Models;
using AtosEvidenFlags.DAL.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// Inject Services
builder.Services.AddScoped<IKlantenService, KlantenService>();
builder.Services.AddScoped<IHuurcontractService, HuurcontractService>();
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
builder.Services.AddScoped<IPasswordHasher<WerknemersModel>, PasswordHasher<WerknemersModel>>();
builder.Services.AddScoped<IOfferteVlagMastService, OfferteVlagMastService>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();

//builder.Services.AddScoped<IPrijsopgaveVlaggenEnMastenService, PrijsopgaveVlaggenEnMastenService>();
builder.Services.AddScoped<IPrijsopgaveBedrukteVlaggenService, PrijsopgaveBedrukteVlaggenService>();
builder.Services.AddScoped<IHerrinneringService, HerrinneringService>();
builder.Services.AddScoped<IPDFService, PDFService>();
builder.Services.AddScoped<IFactuurService, FactuurService>();
builder.Services.AddScoped<IOrderBedrukteVlaggenService, OrderBedrukteVlaggenService>();

// Inject Repos
builder.Services.AddScoped<IKlantenRepo, KlantenRepo>();
builder.Services.AddScoped<IHuurcontractRepo, HuurcontractRepo>();
builder.Services.AddScoped<IOrderBedrukteVlaggenRepo, OrderBedrukteVlaggenRepo>();
builder.Services.AddScoped<IOrderVlaggenMastRepo, OrderVlaggenMastRepo>();
builder.Services.AddScoped<IOrderBetalingRepo, OrderBetalingRepo>();
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<PrijsopgaveVlaggenEnMastenRepo>();
builder.Services.AddScoped<IPrijsopgaveVlaggenEnMastenRegelsRepo, PrijsopgaveVlaggenEnMastenRegelsRepo>();
builder.Services.AddScoped<IOrderVlaggenMastRepo, OrderVlaggenMastRepo>();
builder.Services.AddScoped<IOrderVlaggenMastService, OrderVlaggenMastService>();
builder.Services.AddScoped<IPrijsopgaveBedrukteVlaggenRegelsRepo, PrijsopgaveBedrukteVlaggenEnMastenRepo>();
builder.Services.AddScoped<IPrijsopgaveBedrukteVlaggenRepo, PrijsopgaveBedrukteVlaggenRepo>();
builder.Services.AddScoped<IEmployeeRepo, EmployeeRepo>();
builder.Services.AddScoped<IPrijsopgaveVlaggenEnMastenRepo, PrijsopgaveVlaggenEnMastenRepo>();
builder.Services.AddScoped<IPrijsopgaveBedrukteVlaggenRepo, PrijsopgaveBedrukteVlaggenRepo>();
builder.Services.AddScoped<IHerrinneringRepo, HerrinneringRepo>();
builder.Services.AddScoped<IFactuurRepo, FactuurRepo>();
builder.Services.AddScoped<IHuurcontractRepo, HuurcontractRepo>();
builder.Services.AddScoped<IHuurcontractService, HuurcontractService>();

builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
builder.Services.AddScoped<IEmailService, EmailService>();

// Register ApplicationDbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(8, 0, 0))
    )
);

builder
    .Services.AddAuthentication("Cookies")
    .AddCookie(
        "Cookies",
        options =>
        {
            options.LoginPath = "/Account/Login";
            options.AccessDeniedPath = "/Account/AccessDenied";
            options.Cookie.HttpOnly = true;
            options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
            options.Cookie.SameSite = SameSiteMode.Lax;
        }
    );

builder.Services.AddHttpContextAccessor();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});

/* builder.Services.AddScoped<CsvImport>(provider => */
/* 	new CsvImport( */
/* 		provider.GetRequiredService<ApplicationDbContext>(), */
/* 		@"C:\Users\adm\Desktop\FilesForChange" */
/* 	) */
/* ); */

// Add services to the container.
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Services.AddControllersWithViews();

var app = builder.Build();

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
app.UseAuthentication();
app.UseAuthorization();

//app.MapStaticAssets();

app.MapControllerRoute(name: "default", pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
