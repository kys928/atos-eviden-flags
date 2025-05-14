namespace FluentApiGenerator
{
	class Program
	{
		static void Main(string[] args)
		{


			// Directory paths
			var modelDir = args.Length > 0 ? args[0] : "";
			var outputDir = args.Length > 1 ? args[1] : "";

			// Generate Fluent API configuration
			var generator = new FluentApiGenerator();
			generator.GenerateFromModels(modelDir, outputDir);

			Console.WriteLine("Fluent API configurations have been generated.");
		}
	}
}
