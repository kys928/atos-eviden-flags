# Database Migration Tool

This project includes a database migration tool that resets the database schema, imports data from CSV files, and inserts predefined test users. It's designed to help developers quickly set up a working database environment for development or staging.

---

## How to Run the Migration

1. Open a terminal.
2. Navigate to the `MigrationTool/` directory:

   ```bash
   cd MigrationTool
   ```

3. Run the Migration Tool
    ```bash
   dotnet run
   ```

4. When prompted
    
    >This will delete the existing database and create a new schema.
    Are you sure? (y/n):

Type `y` and press **Enter** to proceed

---

## How to Run the Migration
Running the migration tool executes the following steps:

1. **Schema Creation**
- Loads configuration from appsettings.json in the main project (AtosEvidenFlags.Presentation/).
- Connects to the database defined under the DefaultConnection string.
- Deletes the existing database schema (if present).
- Recreates the schema from the current Entity Framework Core models.

    > Note: This will completely reset your database. Do not use in production environments

2. **CSV Data Import**
- Reads CSV files located in the MigrationTool/csvData/ directory.
- Each CSV file corresponds to a table in the database (e.g., Artikel.csv, Klant.csv, Factuur.csv, etc.).
- The tool:
    - Parses and normalizes the data,
    - Converts localized boolean values (ja / nee),
    - Handles decimals and optional values,
    - Maps headers to model properties.
- All records are logged and inserted into their respective tables.

3. **Test User Creation**
- Adds three test users directly into the Werknemers table.
- Includes a mix of Admin and non-Admin roles.
- This allows you to immediately test authentication and role-based functionality in the application.

## If you need to customize

If you need to change the import logic, mappings, or add new models, keep in mind:
- The file being run is MigrationTool/Program.cs, so that is the base file where the ***Test Users*** were written
