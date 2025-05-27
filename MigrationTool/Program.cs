using AtosEvidenFlags.DAL.Interfaces;
using AtosEvidenFlags.DAL.Models;
using AtosEvidenFlags.DAL.Repositories;
using MigrationTool.Tools;

SchemaCreationHelper schemaCreationHelper = new SchemaCreationHelper();

// Create Schema
bool success = await schemaCreationHelper.CreateSchemaAsync();

if (!success)
    return;

using var db = schemaCreationHelper.CreateDbContext();

// Migrate the Data
await ImportCSVHelper.ImportAllAsync(db);

// Add Test Users
IEmployeeRepository _employeeRepo = new EmployeeRepository(db);

List<WerknemersModel> testUsers = new List<WerknemersModel>
{
    new WerknemersModel
    {
        WerknemerId = 11,
        Werknemer = "Ivan",
        Ondergetekende = "Test Admin",
        Password =
            "AQAAAAIAAYagAAAAEPJpWk0CAQrmuIhhBQQUIiHkx3SGF9Jhlz7oxkRgIyC712f8TJqtFXCzP9s6z7ywQg==",
        Admin = true,
    },
    new WerknemersModel
    {
        WerknemerId = 12,
        Werknemer = "Giuseppe",
        Ondergetekende = "Test User",
        Password =
            "AQAAAAIAAYagAAAAEDTMqFmG9XHigpE3iNGQM0V9yIvmn+iyz9NmxdVhTxCYVU0ygnIHM2T+6QPeit1/mw==",
        Admin = false,
    },
    new WerknemersModel
    {
        WerknemerId = 13,
        Werknemer = "a",
        Ondergetekende = "Test Admin",
        Password =
            "AQAAAAIAAYagAAAAEPLuo4hvZ7r4Kr78y6Fl8s1zT6e386n1aAV6Kgh7ASiTIgIUTXrC4Lo7jQktGM1lCw==",
        Admin = true,
    },
};

foreach (WerknemersModel employee in testUsers)
{
    await _employeeRepo.CreateEmployeeAsync(employee);
}
