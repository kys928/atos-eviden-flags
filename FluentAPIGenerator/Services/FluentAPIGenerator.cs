using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Text;


namespace FluentApiGenerator
{
	public class FluentApiGenerator
	{
		public void GenerateFromModels(string modelDir, string outputDir)
		{
			foreach (var file in Directory.GetFiles(modelDir, "*.cs"))
			{
				var code = File.ReadAllText(file);
				var tree = CSharpSyntaxTree.ParseText(code);
				var root = tree.GetRoot();

				var classNode = root.DescendantNodes().OfType<ClassDeclarationSyntax>().FirstOrDefault();




				if (classNode == null) continue;

				var className = classNode.Identifier.Text;
				var props = classNode.Members.OfType<PropertyDeclarationSyntax>();

				var sb = new StringBuilder();
				sb.AppendLine("using Microsoft.EntityFrameworkCore;");
				sb.AppendLine("using Microsoft.EntityFrameworkCore.Metadata.Builders;");
				sb.AppendLine();
				sb.AppendLine($"public class {className}Configuration : IEntityTypeConfiguration<{className}>");
				sb.AppendLine("{");
				sb.AppendLine($"    public void Configure(EntityTypeBuilder<{className}> builder)");

				sb.AppendLine("    {");

				var tableAttribute = classNode.AttributeLists
					.SelectMany(a => a.Attributes)
					.FirstOrDefault(attr => attr.Name.ToString().Contains("Table"));

				if (tableAttribute != null)
				{
					var Argus = tableAttribute.ArgumentList?.Arguments;
					if (Argus.HasValue && Argus.Value.Count > 0)
					{
						var tableNameExpr = Argus.Value[0].Expression;

						if (tableNameExpr is LiteralExpressionSyntax literal &&
							literal.IsKind(SyntaxKind.StringLiteralExpression))
						{
							var tableName = literal.Token.ValueText;
							sb.AppendLine($"        builder.ToTable(\"{tableName}\");");

						}
					}
				}

				// Detect [Key]
				foreach (var prop in props)
				{
					if (prop.AttributeLists
						.SelectMany(a => a.Attributes)
						.Any(attr => attr.Name.ToString().Contains("Key")))
					{
						sb.AppendLine($"        builder.HasKey(x => x.{prop.Identifier.Text});");
						break;
					}
				}


				// Property mappings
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
							if (args != null && args?.Count > 0)
							{
								var dbGeneratedOption = args.Value[0].ToString();
								if (dbGeneratedOption.Contains("Identity"))
								{
									sb.AppendLine($"{indent}.ValueGeneratedOnAdd();");
									anyRule = true;
								}
							}
						}


					}

					if (!anyRule)
						sb.AppendLine($"{indent};");
					else
						sb.AppendLine($"{indent}; // end property");
				}

				foreach (var prop in props)
				{
					var propName = prop.Identifier.Text;
					var attributes = prop.AttributeLists.SelectMany(a => a.Attributes).ToList();

					foreach (var attr in attributes)
					{
						var attrName = attr.Name.ToString();
						var args = attr.ArgumentList?.Arguments;

						if (attrName.Contains("ForeignKey"))
						{
							var foreignKeyTarget = args?.FirstOrDefault()?.ToString().Trim('"');
							if (foreignKeyTarget != null)
							{
								// Handle reverse navigation
								sb.AppendLine($"        builder.HasOne(x => x.{propName})");
								sb.AppendLine($"            .WithMany(x => x.{foreignKeyTarget}s)");
								sb.AppendLine($"            .HasForeignKey(x => x.{propName}Id);");
							}
						}
					}

				}
				sb.AppendLine("    }");
				sb.AppendLine("}");


				var outputPath = Path.Combine(outputDir, $"{className}Configuration.cs");
				File.WriteAllText(outputPath, sb.ToString());
			}
		}
	}
}
