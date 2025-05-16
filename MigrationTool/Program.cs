using MigrationTool.Tools;

SchemaCreationHelper schemaCreationHelper = new SchemaCreationHelper();

// Create Schema
bool success = await schemaCreationHelper.CreateSchemaAsync();

if (!success)
    return;

using var db = schemaCreationHelper.CreateDbContext();

// Migrate the Data
await ImportCSVHelper.ImportAllAsync(db);
