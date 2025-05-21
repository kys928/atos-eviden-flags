using MigrationTool.Tools;

namespace MigrationTool
{
	class Program
	{
		static async Task Main(string[] args)
		{
			var modelDir = args.Length > 0 ? args[0] : ""; // directory of the models
			var outputDir = args.Length > 1 ? args[1] : ""; // directory where the config files will be outputed


			var generator = new FluentApiGenerator();
			generator.GenerateFromModels(modelDir, outputDir);
			Console.WriteLine("Fluent API configurations have been generated.");


			var schemaCreationHelper = new SchemaCreationHelper();

			bool success = await schemaCreationHelper.CreateSchemaAsync();
			if (!success)
			{
				Console.WriteLine("Schema creation cancelled.");
				return;
			}

			using var db = schemaCreationHelper.CreateDbContext();


			await ImportCSVHelper.ImportAllAsync(db);

			Console.WriteLine("CSV data imported successfully.");
		}
	}
}
