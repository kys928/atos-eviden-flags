namespace FluentApiGenerator
{
	public class FluentApiGenerator
	{
		public void GenerateFromModels(string modelDir, string outputDir)
		{
			if (!File.Exist(outputDir))
			{
				Directory.CreateDirectory(outputDir);
			}
			if (File.Exists(modelDir))
			{
				GenerateConfiguration(modelDir, outputDir);
			}
			else if (Directory.Exists(modelDir))
			{
				foreach (var file in Directory.GetFiles(modelDir, "*.cs"))
				{
					GenerateConfiguration(file, outputDir);
				}
			}
			else
			{
				Console.WriteLine("The path to the file or directory does not exist.");
			}
		}

		private void GenerateConfiguration(string filePath, string outputDir)
		{
			var code = File.ReadAllText(filePath);
			var tree = CSharpSyntaxTree.ParseText(code);
			var root = tree.GetRoot();

			var classNode = root.DescendantNodes().OfType<ClassDeclarationSyntax>().FirstOrDefault();
			if (classNode == null)
			{
				Console.WriteLine($"No class found in {filePath}");
				return;
			}

			var className = classNode.Identifier.Text;
			var props = classNode.Members.OfType<PropertyDeclarationSyntax>().ToList();

			var sb = new StringBuilder();
			sb.AppendLine("using Microsoft.EntityFrameworkCore;");
			sb.AppendLine("using Microsoft.EntityFrameworkCore.Metadata.Builders;");
			sb.AppendLine();
			sb.AppendLine($"public class {className}Configuration : IEntityTypeConfiguration<{className}>");
			sb.AppendLine("{");
			sb.AppendLine($"    public void Configure(EntityTypeBuilder<{className}> builder)");
			sb.AppendLine("    {");

			GenerateTableMapping(sb, classNode);
			GenerateKeyMapping(sb, props);
			GeneratePropertyMappings(sb, props);
			GenerateForeignKeyMappings(sb, props);

			sb.AppendLine("    }");
			sb.AppendLine("}");

			var outputPath = Path.Combine(outputDir, $"{className}Configuration.cs");
			File.WriteAllText(outputPath, sb.ToString());
		}

		private void GenerateTableMapping(StringBuilder sb, ClassDeclarationSyntax classNode)
		{
			var tableAttribute = classNode.AttributeLists
				.SelectMany(a => a.Attributes)
				.FirstOrDefault(attr => attr.Name.ToString().Contains("Table"));

			var tableNameExpr = tableAttribute?.ArgumentList?.Arguments.FirstOrDefault()?.Expression;

			if (tableNameExpr is LiteralExpressionSyntax literal && literal.IsKind(SyntaxKind.StringLiteralExpression))
			{
				var tableName = literal.Token.ValueText;
				sb.AppendLine($"        builder.ToTable(\"{tableName}\");");
			}
		}

		private void GenerateKeyMapping(StringBuilder sb, List<PropertyDeclarationSyntax> props)
		{
			var keyProp = props.FirstOrDefault(p =>
				p.AttributeLists.SelectMany(a => a.Attributes)
				.Any(attr => attr.Name.ToString().Contains("Key")));

			if (keyProp != null)
			{
				sb.AppendLine($"        builder.HasKey(x => x.{keyProp.Identifier.Text});");
			}
		}

		private void GeneratePropertyMappings(StringBuilder sb, List<PropertyDeclarationSyntax> props)
		{
			foreach (var prop in props)
			{
				var propName = prop.Identifier.Text;
				var attributes = prop.AttributeLists.SelectMany(a => a.Attributes).ToList();

				sb.AppendLine($"        builder.Property(x => x.{propName})");
				var indent = "            ";
				bool anyRule = false;

				foreach (var attr in attributes)
				{
					var attrName = attr.Name.ToString();
					var args = attr.ArgumentList?.Arguments;

					if (attrName.Contains("Required"))
					{
						sb.AppendLine($"{indent}.IsRequired()");
						anyRule = true;
					}

					if (attrName.Contains("MaxLength") || attrName.Contains("StringLength"))
					{
						var lengthArg = args?.FirstOrDefault()?.Expression.ToString();
						if (lengthArg != null)
						{
							sb.AppendLine($"{indent}.HasMaxLength({lengthArg})");
							anyRule = true;
						}
					}

					if (attrName.Contains("DatabaseGenerated"))
					{
						var option = args?.FirstOrDefault()?.ToString();
						if (option?.Contains("Identity") == true)
						{
							sb.AppendLine($"{indent}.ValueGeneratedOnAdd();");
							anyRule = true;
						}
					}
				}

				sb.AppendLine(anyRule ? $"{indent}; // end property" : $"{indent};");
			}
		}

		private void GenerateForeignKeyMappings(StringBuilder sb, List<PropertyDeclarationSyntax> props)
		{
			foreach (var prop in props)
			{
				var propName = prop.Identifier.Text;
				var attributes = prop.AttributeLists.SelectMany(a => a.Attributes);

				foreach (var attr in attributes)
				{
					if (attr.Name.ToString().Contains("ForeignKey"))
					{
						var foreignKeyTarget = attr.ArgumentList?.Arguments.FirstOrDefault()?.ToString().Trim('"');
						if (!string.IsNullOrWhiteSpace(foreignKeyTarget))
						{
							sb.AppendLine($"        builder.HasOne(x => x.{propName})");
							sb.AppendLine($"            .WithMany(x => x.{foreignKeyTarget}s)");
							sb.AppendLine($"            .HasForeignKey(x => x.{propName}Id);");
						}
					}
				}
			}
		}
	}
}
