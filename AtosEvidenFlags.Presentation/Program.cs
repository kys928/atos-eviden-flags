using AtosEvidenFlags.DAL;
using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.DAL.Repositories;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// Inject Services
builder.Services.AddScoped<IKlantenService, KlantenService>();

// Inject Repos
builder.Services.AddScoped<IKlantenRepo, KlantenRepo>();
builder.Services.AddScoped<IOrderBedrukteVlaggenRepo, OrderBedrukteVlaggenRepo>();
builder.Services.AddScoped<IOrderVlaggenMastRepo, OrderVlaggenMastRepo>();
builder.Services.AddScoped<IOrderBetalingRepo, OrderBetalingRepo>();

// Register ApplicationDbContex§t
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

builder.Services.AddScoped<CsvImport>(provider =>
	new CsvImport(
		provider.GetRequiredService<ApplicationDbContext>(),
		@"C:\Users\adm\Desktop\FilesForChange"
	)
);

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

if (args.Contains("--import"))
{
	using var scope = app.Services.CreateScope();
	var csvImporter = scope.ServiceProvider.GetRequiredService<CsvImport>();
	await csvImporter.ImportAllCsvFilesAsync(); //This calls your working logic
	return; // Exit the program after import

}



if (args.Contains("--import"))
{
	using var scope = app.Services.CreateScope();
	var csvImporter = scope.ServiceProvider.GetRequiredService<CsvImport>();
	await csvImporter.ImportAllCsvFilesAsync(); //This calls your working logic
	return; // Exit the program after import

}



// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Home/Error");
	app.UseHsts();
	app.UseExceptionHandler("/Home/Error");
	app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

//app.MapStaticAssets();

app.MapControllerRoute(name: "default", pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
