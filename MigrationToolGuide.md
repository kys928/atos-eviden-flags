
# Migration Tool – Step-by-Step Guide

This guide explains how to use the Migration Tool to create a MySQL database schema and import data from CSV files into Entity Framework Core models.


## Prerequisites

Ensure the following are installed and configured before running the tool:

1. .NET SDK (9.0 or later)
2. A running MySQL server
3. A valid connection string in your `appsettings.json`
4. A folder named `csvData/` containing your CSV files with names matching the expected model names



---

## Folder Structure

Your directory should resemble the following:

```
/YourProjectRoot
├── MigrationTool.exe (or run via `dotnet run`)
├── csvData/
│   ├── Artikel.csv
│   ├── Klant.csv
│   └── ... other CSV files
└── ../AtosEvidenFlags.Presentation/
    └── appsettings.json
```

**Note:** The tool expects `appsettings.json` to be located in the `../AtosEvidenFlags.Presentation/` directory relative to the executable.



---

## Step 1: Configure the Database

Open the file `../AtosEvidenFlags.Presentation/appsettings.json` and verify the connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=YourDbName;User=root;Password=yourpassword;"
  }
}
```

Update the credentials and database name to match your local or remote MySQL instance. The database will be created if it does not already exist.



---

## Step 2: Run the Migration Tool

### Option A – Using `dotnet run`

```bash
dotnet run --project MigrationTool
```

### Option B – Using compiled `.exe`

```bash
./MigrationTool.exe
```



---

## Step 3: Confirm Database Deletion

You will be prompted:

```
This will delete the existing database and create a new schema.
Are you sure? (y/n):
```

Enter `y` to confirm.

The tool will then:

1. Delete the existing database (if it exists)
2. Recreate the schema based on your EF Core model



---

## Step 4: Import CSV Data

Once the schema is ready, the tool will automatically begin importing data from CSV files found in the `csvData/` folder.

Example output:

```
Importing: Artikel.csv
--- Previewing 10 ArtikelModel records ---
{ "ArtikelId": 1, "Naam": "Vlag", ... }

Imported 10 records into ArtikelModel.
```

Each file is mapped to its corresponding EF Core model automatically.



---

## Step 5: Review and Verify

- Parsed data is previewed in JSON format for verification.
- Each import operation prints a completion message upon success.



---

## Optional: Skipping Specific Models

You can skip the import of specific models by commenting out the relevant lines in the `ImportCSVHelper.ImportAllAsync` method.

Example:

```csharp
// await ImportCSVAsync<BriefModel>(Path.Combine(csvFolderPath, "Brief.csv"), db);
```



---

## Features

- Dutch Boolean Conversion: `"ja"`/`"nee"` are converted to `true`/`false`
- Decimal Normalization: Converts commas to dots for decimal fields
- ClassMap Support: Automatically uses a matching `ClassMap<T>` if available



---

## Troubleshooting

| Issue                             | Resolution                                                        |
|----------------------------------|--------------------------------------------------------------------|
| `appsettings.json not found`     | Ensure it exists in `../AtosEvidenFlags.Presentation/`             |
| `Access denied for user`         | Check MySQL credentials and permissions in your connection string  |
| Bad data errors on import        | Ensure the CSV format matches your model properties                |
| Database does not exist          | The tool will create it automatically if permissions are correct   |
| Decimal conversion issues        | Verify the format (e.g., use "12,34" for 12.34 in European locales)|





---

## Fluent API Generator (Optional but Recommended)

In some scenarios, Entity Framework Core's default behavior is not enough to fully describe how your models should be mapped to the database schema. This is especially true when you need:

- More control over relationships (e.g., foreign keys)
- Explicit constraints (e.g., required fields, max lengths)
- Table names or primary key specifications not inferred correctly
- Support for legacy database structures or custom naming conventions

For these cases, you can use the **Fluent API Generator**.

### What It Does

The `FluentApiGenerator` class scans your model files and generates Fluent API configuration classes for each entity. These configuration classes implement `IEntityTypeConfiguration<T>` and contain EF Core-specific instructions such as:

- Setting table names with `ToTable(...)`
- Specifying keys with `HasKey(...)`
- Configuring field constraints like `IsRequired()` or `HasMaxLength(...)`
- Defining foreign key relationships with `HasOne().WithMany().HasForeignKey(...)`

### How to Use It

1. **Prepare your model classes:** Make sure your model classes include data annotations like `[Key]`, `[Required]`, `[MaxLength(100)]`, `[ForeignKey("...")]`, etc.

2. **Run the generator:**
   Call the method `GenerateFromModels(modelDir, outputDir)` with:

   - `modelDir`: Directory path containing your model `.cs` files
   - `outputDir`: Output directory where generated configuration files will be saved

3. **Example Usage:**
```csharp
var generator = new FluentApiGenerator.FluentApiGenerator();
generator.GenerateFromModels("Models", "ModelConfigurations");
```

4. **Register the configurations:**
   In your `ApplicationDbContext`, add this line inside `OnModelCreating`:
```csharp
modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
```

5. **Compile and run:** The Fluent API configuration will now be automatically applied during migrations or schema generation.

### When to Use It

Use the Fluent API Generator when:

- You want to move away from relying solely on data annotations
- You need more precise control over how EF Core maps your models
- You're preparing to support multiple database providers or more complex schemas

This tool is optional, but it enhances flexibility and ensures schema definitions are explicitly maintained and version-controlled.



## Final Result

After following these steps, your MySQL database should be fully created and populated with data from the CSV files.

---
<br><br>
<br><br>
<br><br>
<br><br>
<br><br>
[⬅ Back to README](README.md)
