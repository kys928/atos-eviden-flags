using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AtosEvidenFlags.DAL.Migrations
{
    /// <inheritdoc />
    public partial class Hello : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ArtikelModel_Artikelgroep_ArtikelgroepModelArtikelGroepId",
                table: "ArtikelModel"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_ArtikelModel_Artikelsubgroep_ArtikelsubgroepModelArtikelsubg~",
                table: "ArtikelModel"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Factuur_Klant_KlantModelKlantId",
                table: "Factuur"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Herinnering_Klant_KlantModelKlantId",
                table: "Herinnering"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Herinnering_WerknemersModel_WerknemersModelWerknemerId",
                table: "Herinnering"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Huurcontract_Klant_KlantModelKlantId",
                table: "Huurcontract"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Huurcontract_WerknemersModel_WerknemersModelWerknemerId",
                table: "Huurcontract"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_OrderBedrukteVlaggen_Klant_KlantModelKlantId",
                table: "OrderBedrukteVlaggen"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_OrderBedrukteVlaggen_WerknemersModel_WerknemersModelWerkneme~",
                table: "OrderBedrukteVlaggen"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_OrderBedrukteVlaggenRegels_OrderBedrukteVlaggen_OrderBedrukt~",
                table: "OrderBedrukteVlaggenRegels"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_OrderVlaggenEnMasten_Klant_KlantModelKlantId",
                table: "OrderVlaggenEnMasten"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_OrderVlaggenEnMasten_WerknemersModel_WerknemersModelWerkneme~",
                table: "OrderVlaggenEnMasten"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_OrderVlaggenEnMastenRegels_OrderVlaggenEnMasten_OrderVlaggen~",
                table: "OrderVlaggenEnMastenRegels"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_PrijsopgaveBedrukteVlaggenModel_Klant_KlantModelKlantId",
                table: "PrijsopgaveBedrukteVlaggenModel"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_PrijsopgaveBedrukteVlaggenModel_WerknemersModel_WerknemersMo~",
                table: "PrijsopgaveBedrukteVlaggenModel"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_PrijsopgaveBedrukteVlaggenRegels_PrijsopgaveBedrukteVlaggenM~",
                table: "PrijsopgaveBedrukteVlaggenRegels"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_PrijsopgaveVlaggenEnMastenModel_Klant_KlantModelKlantId",
                table: "PrijsopgaveVlaggenEnMastenModel"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_PrijsopgaveVlaggenEnMastenModel_WerknemersModel_WerknemersMo~",
                table: "PrijsopgaveVlaggenEnMastenModel"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_PrijsopgaveVlaggenEnMastenRegels_PrijsopgaveVlaggenEnMastenM~",
                table: "PrijsopgaveVlaggenEnMastenRegels"
            );

            migrationBuilder.DropIndex(
                name: "IX_PrijsopgaveVlaggenEnMastenRegels_PrijsopgaveVlaggenEnMastenM~",
                table: "PrijsopgaveVlaggenEnMastenRegels"
            );

            migrationBuilder.DropIndex(
                name: "IX_PrijsopgaveBedrukteVlaggenRegels_PrijsopgaveBedrukteVlaggenM~",
                table: "PrijsopgaveBedrukteVlaggenRegels"
            );

            migrationBuilder.DropIndex(
                name: "IX_OrderVlaggenEnMastenRegels_OrderVlaggenEnMastenModelOrderId",
                table: "OrderVlaggenEnMastenRegels"
            );

            migrationBuilder.DropIndex(
                name: "IX_OrderVlaggenEnMasten_KlantModelKlantId",
                table: "OrderVlaggenEnMasten"
            );

            migrationBuilder.DropIndex(
                name: "IX_OrderVlaggenEnMasten_WerknemersModelWerknemerId",
                table: "OrderVlaggenEnMasten"
            );

            migrationBuilder.DropIndex(
                name: "IX_OrderBedrukteVlaggenRegels_OrderBedrukteVlaggenModelOrderId",
                table: "OrderBedrukteVlaggenRegels"
            );

            migrationBuilder.DropIndex(
                name: "IX_OrderBedrukteVlaggen_KlantModelKlantId",
                table: "OrderBedrukteVlaggen"
            );

            migrationBuilder.DropIndex(
                name: "IX_OrderBedrukteVlaggen_WerknemersModelWerknemerId",
                table: "OrderBedrukteVlaggen"
            );

            migrationBuilder.DropIndex(
                name: "IX_Huurcontract_KlantModelKlantId",
                table: "Huurcontract"
            );

            migrationBuilder.DropIndex(
                name: "IX_Huurcontract_WerknemersModelWerknemerId",
                table: "Huurcontract"
            );

            migrationBuilder.DropIndex(
                name: "IX_Herinnering_KlantModelKlantId",
                table: "Herinnering"
            );

            migrationBuilder.DropIndex(
                name: "IX_Herinnering_WerknemersModelWerknemerId",
                table: "Herinnering"
            );

            migrationBuilder.DropIndex(name: "IX_Factuur_KlantModelKlantId", table: "Factuur");

            migrationBuilder.DropPrimaryKey(name: "PK_WerknemersModel", table: "WerknemersModel");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PrijsopgaveVlaggenEnMastenModel",
                table: "PrijsopgaveVlaggenEnMastenModel"
            );

            migrationBuilder.DropIndex(
                name: "IX_PrijsopgaveVlaggenEnMastenModel_KlantModelKlantId",
                table: "PrijsopgaveVlaggenEnMastenModel"
            );

            migrationBuilder.DropIndex(
                name: "IX_PrijsopgaveVlaggenEnMastenModel_WerknemersModelWerknemerId",
                table: "PrijsopgaveVlaggenEnMastenModel"
            );

            migrationBuilder.DropPrimaryKey(
                name: "PK_PrijsopgaveBedrukteVlaggenModel",
                table: "PrijsopgaveBedrukteVlaggenModel"
            );

            migrationBuilder.DropIndex(
                name: "IX_PrijsopgaveBedrukteVlaggenModel_KlantModelKlantId",
                table: "PrijsopgaveBedrukteVlaggenModel"
            );

            migrationBuilder.DropIndex(
                name: "IX_PrijsopgaveBedrukteVlaggenModel_WerknemersModelWerknemerId",
                table: "PrijsopgaveBedrukteVlaggenModel"
            );

            migrationBuilder.DropPrimaryKey(name: "PK_ArtikelModel", table: "ArtikelModel");

            migrationBuilder.DropColumn(
                name: "PrijsopgaveVlaggenEnMastenModelPrijsopgaveId",
                table: "PrijsopgaveVlaggenEnMastenRegels"
            );

            migrationBuilder.DropColumn(
                name: "PrijsopgaveBedrukteVlaggenModelPrijsopgaveId",
                table: "PrijsopgaveBedrukteVlaggenRegels"
            );

            migrationBuilder.DropColumn(
                name: "OrderVlaggenEnMastenModelOrderId",
                table: "OrderVlaggenEnMastenRegels"
            );

            migrationBuilder.DropColumn(name: "KlantModelKlantId", table: "OrderVlaggenEnMasten");

            migrationBuilder.DropColumn(
                name: "WerknemersModelWerknemerId",
                table: "OrderVlaggenEnMasten"
            );

            migrationBuilder.DropColumn(
                name: "OrderBedrukteVlaggenModelOrderId",
                table: "OrderBedrukteVlaggenRegels"
            );

            migrationBuilder.DropColumn(name: "KlantModelKlantId", table: "OrderBedrukteVlaggen");

            migrationBuilder.DropColumn(
                name: "WerknemersModelWerknemerId",
                table: "OrderBedrukteVlaggen"
            );

            migrationBuilder.DropColumn(name: "KlantModelKlantId", table: "Huurcontract");

            migrationBuilder.DropColumn(name: "WerknemersModelWerknemerId", table: "Huurcontract");

            migrationBuilder.DropColumn(name: "KlantModelKlantId", table: "Herinnering");

            migrationBuilder.DropColumn(name: "WerknemersModelWerknemerId", table: "Herinnering");

            migrationBuilder.DropColumn(name: "KlantModelKlantId", table: "Factuur");

            migrationBuilder.DropColumn(
                name: "KlantModelKlantId",
                table: "PrijsopgaveVlaggenEnMastenModel"
            );

            migrationBuilder.DropColumn(
                name: "WerknemersModelWerknemerId",
                table: "PrijsopgaveVlaggenEnMastenModel"
            );

            migrationBuilder.DropColumn(
                name: "KlantModelKlantId",
                table: "PrijsopgaveBedrukteVlaggenModel"
            );

            migrationBuilder.DropColumn(
                name: "WerknemersModelWerknemerId",
                table: "PrijsopgaveBedrukteVlaggenModel"
            );

            migrationBuilder.RenameTable(name: "WerknemersModel", newName: "Werknemer");

            migrationBuilder.RenameTable(
                name: "PrijsopgaveVlaggenEnMastenModel",
                newName: "PrijsopgaveVlaggenEnMasten"
            );

            migrationBuilder.RenameTable(
                name: "PrijsopgaveBedrukteVlaggenModel",
                newName: "PrijsopgaveBedrukteVlaggen"
            );

            migrationBuilder.RenameTable(name: "ArtikelModel", newName: "Artikel");

            migrationBuilder.RenameIndex(
                name: "IX_ArtikelModel_ArtikelsubgroepModelArtikelsubgroepId",
                table: "Artikel",
                newName: "IX_Artikel_ArtikelsubgroepModelArtikelsubgroepId"
            );

            migrationBuilder.RenameIndex(
                name: "IX_ArtikelModel_ArtikelgroepModelArtikelGroepId",
                table: "Artikel",
                newName: "IX_Artikel_ArtikelgroepModelArtikelGroepId"
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Notities",
                    table: "OrderVlaggenEnMastenRegels",
                    type: "longtext",
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "longtext"
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Notities",
                    table: "OrderVlaggenEnMasten",
                    type: "longtext",
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "longtext"
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Bijzonderheden",
                    table: "OrderVlaggenEnMasten",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Bevestiging",
                    table: "OrderVlaggenEnMasten",
                    type: "varchar(255)",
                    maxLength: 255,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Betaling",
                    table: "OrderBetaling",
                    type: "varchar(255)",
                    maxLength: 255,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Notities",
                    table: "OrderBedrukteVlaggenRegels",
                    type: "longtext",
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "longtext"
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "ExtraLevering",
                    table: "OrderBedrukteVlaggenRegels",
                    type: "varchar(70)",
                    maxLength: 70,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(70)",
                    oldMaxLength: 70
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<int>(
                name: "WerknemerId",
                table: "OrderBedrukteVlaggen",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int"
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Verpakking",
                    table: "OrderBedrukteVlaggen",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Sticker",
                    table: "OrderBedrukteVlaggen",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<DateTime>(
                name: "Produktiedatum",
                table: "OrderBedrukteVlaggen",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)"
            );

            migrationBuilder.AlterColumn<bool>(
                name: "ProduktieKlaar",
                table: "OrderBedrukteVlaggen",
                type: "TINYINT(1)",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "tinyint(1)"
            );

            migrationBuilder.AlterColumn<int>(
                name: "PrijsopgaveId",
                table: "OrderBedrukteVlaggen",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int"
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Ordernummer",
                    table: "OrderBedrukteVlaggen",
                    type: "varchar(10)",
                    maxLength: 10,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(10)",
                    oldMaxLength: 10
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<DateTime>(
                name: "Orderdatum",
                table: "OrderBedrukteVlaggen",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)"
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "NotitiesInkoop",
                    table: "OrderBedrukteVlaggen",
                    type: "longtext",
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "longtext"
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Notities",
                    table: "OrderBedrukteVlaggen",
                    type: "longtext",
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "longtext"
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "NaamVlag",
                    table: "OrderBedrukteVlaggen",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Materiaal",
                    table: "OrderBedrukteVlaggen",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "LokatieVlag",
                    table: "OrderBedrukteVlaggen",
                    type: "varchar(255)",
                    maxLength: 255,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(255)",
                    oldMaxLength: 255
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Levering",
                    table: "OrderBedrukteVlaggen",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<int>(
                name: "LeverancierId",
                table: "OrderBedrukteVlaggen",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int"
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Label",
                    table: "OrderBedrukteVlaggen",
                    type: "varchar(5)",
                    maxLength: 5,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(5)",
                    oldMaxLength: 5
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<int>(
                name: "KlantId",
                table: "OrderBedrukteVlaggen",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int"
            );

            migrationBuilder.AlterColumn<int>(
                name: "HerhaalOrderId",
                table: "OrderBedrukteVlaggen",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int"
            );

            migrationBuilder.AlterColumn<bool>(
                name: "Geprint",
                table: "OrderBedrukteVlaggen",
                type: "TINYINT(1)",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "tinyint(1)"
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Gefactureerd",
                    table: "OrderBedrukteVlaggen",
                    type: "varchar(15)",
                    maxLength: 15,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(15)",
                    oldMaxLength: 15
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "EmailAdres",
                    table: "OrderBedrukteVlaggen",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Contactpersoon",
                    table: "OrderBedrukteVlaggen",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Bijzonderheden",
                    table: "OrderBedrukteVlaggen",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Bevestiging",
                    table: "OrderBedrukteVlaggen",
                    type: "varchar(255)",
                    maxLength: 255,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(255)",
                    oldMaxLength: 255
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Betaling",
                    table: "OrderBedrukteVlaggen",
                    type: "varchar(255)",
                    maxLength: 255,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(255)",
                    oldMaxLength: 255
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Beeldmateriaal",
                    table: "OrderBedrukteVlaggen",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Afwerking",
                    table: "OrderBedrukteVlaggen",
                    type: "varchar(255)",
                    maxLength: 255,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(255)",
                    oldMaxLength: 255
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<DateTime>(
                name: "Afleverdatum",
                table: "OrderBedrukteVlaggen",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)"
            );

            migrationBuilder.AlterColumn<bool>(
                name: "Afgeleverd",
                table: "OrderBedrukteVlaggen",
                type: "TINYINT(1)",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "tinyint(1)"
            );

            migrationBuilder
                .AddColumn<string>(
                    name: "Referentie",
                    table: "OrderBedrukteVlaggen",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "StateOrProvince",
                    table: "MyCompanyInformation",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<double>(
                name: "SalesTaxRate",
                table: "MyCompanyInformation",
                type: "double",
                nullable: true,
                oldClrType: typeof(double),
                oldType: "double"
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "PostalCode",
                    table: "MyCompanyInformation",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "PhoneNumber",
                    table: "MyCompanyInformation",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<int>(
                name: "KassaBonnummer",
                table: "MyCompanyInformation",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int"
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "FaxNumber",
                    table: "MyCompanyInformation",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<int>(
                name: "Factuurnummer",
                table: "MyCompanyInformation",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int"
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "EmailAdres",
                    table: "MyCompanyInformation",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "DefaultInvoiceDescription",
                    table: "MyCompanyInformation",
                    type: "longtext",
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "longtext"
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Country",
                    table: "MyCompanyInformation",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "CompanyName",
                    table: "MyCompanyInformation",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "City",
                    table: "MyCompanyInformation",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Address",
                    table: "MyCompanyInformation",
                    type: "varchar(255)",
                    maxLength: 255,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(255)",
                    oldMaxLength: 255
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Levertijd",
                    table: "LevertijdModel",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Levering",
                    table: "Levering",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Woonplaats",
                    table: "Leverancier",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Telefoon",
                    table: "Leverancier",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Postcode",
                    table: "Leverancier",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Notities",
                    table: "Leverancier",
                    type: "longtext",
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "longtext"
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Naam",
                    table: "Leverancier",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Fax",
                    table: "Leverancier",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "EmailAdres",
                    table: "Leverancier",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Contactpersoon",
                    table: "Leverancier",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Adres",
                    table: "Leverancier",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Woonplaats",
                    table: "Klant",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Telefoon",
                    table: "Klant",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Postcode",
                    table: "Klant",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "NotitiesContactpersoon",
                    table: "Klant",
                    type: "longtext",
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "longtext"
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Notities",
                    table: "Klant",
                    type: "longtext",
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "longtext"
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Naam",
                    table: "Klant",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "GevondenIn",
                    table: "Klant",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Geblokkeerd",
                    table: "Klant",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Fax",
                    table: "Klant",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "FactuurWoonplaats",
                    table: "Klant",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "FactuurPostcode",
                    table: "Klant",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "FactuurNaam",
                    table: "Klant",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "FactuurEmail",
                    table: "Klant",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "FactuurContactpersoon",
                    table: "Klant",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "FactuurAdres",
                    table: "Klant",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "EmailAdres",
                    table: "Klant",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<int>(
                name: "Debiteurnummer",
                table: "Klant",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int"
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Contactpersoon",
                    table: "Klant",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "BTWnummer",
                    table: "Klant",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Adres",
                    table: "Klant",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<int>(
                name: "Sorteervolgorde",
                table: "HuurcontractRegels",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int"
            );

            migrationBuilder.AlterColumn<double>(
                name: "Prijs",
                table: "HuurcontractRegels",
                type: "double",
                nullable: true,
                oldClrType: typeof(double),
                oldType: "double"
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Omschrijving",
                    table: "HuurcontractRegels",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Notities",
                    table: "HuurcontractRegels",
                    type: "longtext",
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "longtext"
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<int>(
                name: "HuurcontractId",
                table: "HuurcontractRegels",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int"
            );

            migrationBuilder.AlterColumn<int>(
                name: "Hoeveelheid",
                table: "HuurcontractRegels",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int"
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Artikelnummer",
                    table: "HuurcontractRegels",
                    type: "varchar(20)",
                    maxLength: 20,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(20)",
                    oldMaxLength: 20
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<int>(
                name: "WerknemerId",
                table: "Huurcontract",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int"
            );

            migrationBuilder.AlterColumn<DateTime>(
                name: "Orderdatum",
                table: "Huurcontract",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)"
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "OfferteInfo",
                    table: "Huurcontract",
                    type: "longtext",
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "longtext"
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Notities",
                    table: "Huurcontract",
                    type: "longtext",
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "longtext"
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<int>(
                name: "KlantId",
                table: "Huurcontract",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int"
            );

            migrationBuilder.AlterColumn<DateTime>(
                name: "HurenVanaf",
                table: "Huurcontract",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)"
            );

            migrationBuilder.AlterColumn<DateTime>(
                name: "HurenTot",
                table: "Huurcontract",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)"
            );

            migrationBuilder.AlterColumn<bool>(
                name: "Geprint",
                table: "Huurcontract",
                type: "TINYINT(1)",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "tinyint(1)"
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Gefactureerd",
                    table: "Huurcontract",
                    type: "varchar(15)",
                    maxLength: 15,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(15)",
                    oldMaxLength: 15
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "EmailAdres",
                    table: "Huurcontract",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "ContactPersoon",
                    table: "Huurcontract",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Bijzonderheden",
                    table: "Huurcontract",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Betaling",
                    table: "Huurcontract",
                    type: "varchar(255)",
                    maxLength: 255,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(255)",
                    oldMaxLength: 255
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<double>(
                name: "BTW",
                table: "Huurcontract",
                type: "double",
                nullable: true,
                oldClrType: typeof(double),
                oldType: "double"
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "AfleverWoonplaats",
                    table: "Huurcontract",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "AfleverTelefoon",
                    table: "Huurcontract",
                    type: "varchar(15)",
                    maxLength: 15,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(15)",
                    oldMaxLength: 15
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "AfleverNaam",
                    table: "Huurcontract",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "AfleverContactpersoon",
                    table: "Huurcontract",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "AfleverAdres",
                    table: "Huurcontract",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Afgeleverd",
                    table: "Huurcontract",
                    type: "varchar(255)",
                    maxLength: 255,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(255)",
                    oldMaxLength: 255
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Acceptatie",
                    table: "Huurcontract",
                    type: "varchar(255)",
                    maxLength: 255,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(255)",
                    oldMaxLength: 255
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AddColumn<string>(
                    name: "AfleverPostcode",
                    table: "Huurcontract",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "HerinneringTextBrief",
                    table: "HerinneringText",
                    type: "TEXT",
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "TEXT"
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "HerinneringText",
                    table: "HerinneringText",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<decimal>(
                name: "OpenstaandBedrag",
                table: "HerinneringFactuur",
                type: "decimal(65,30)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)"
            );

            migrationBuilder.AlterColumn<decimal>(
                name: "FactuurBedrag",
                table: "HerinneringFactuur",
                type: "decimal(65,30)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)"
            );

            migrationBuilder.AlterColumn<int>(
                name: "WerknemerId",
                table: "Herinnering",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int"
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Onderwerp",
                    table: "Herinnering",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<int>(
                name: "KlantId",
                table: "Herinnering",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int"
            );

            migrationBuilder.AlterColumn<DateTime>(
                name: "Herinneringdatum",
                table: "Herinnering",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)"
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "HerinneringText",
                    table: "Herinnering",
                    type: "longtext",
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "longtext"
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "FactuurWoonplaats",
                    table: "Herinnering",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "FactuurPostcode",
                    table: "Herinnering",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "FactuurNaam",
                    table: "Herinnering",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "FactuurAdres",
                    table: "Herinnering",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "EmailAdres",
                    table: "Herinnering",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "BriefTerAttentieVan",
                    table: "Herinnering",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "FactuurText",
                    table: "FactuurText",
                    type: "varchar(255)",
                    maxLength: 255,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<int>(
                name: "Sorteervolgorde",
                table: "FactuurRegels",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int"
            );

            migrationBuilder.AlterColumn<double>(
                name: "Prijs",
                table: "FactuurRegels",
                type: "double",
                nullable: true,
                oldClrType: typeof(double),
                oldType: "double"
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Omschrijving",
                    table: "FactuurRegels",
                    type: "varchar(70)",
                    maxLength: 70,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(70)",
                    oldMaxLength: 70
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<int>(
                name: "Hoeveelheid",
                table: "FactuurRegels",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int"
            );

            migrationBuilder.AlterColumn<int>(
                name: "FactuurId",
                table: "FactuurRegels",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int"
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Artikelnummer",
                    table: "FactuurRegels",
                    type: "varchar(20)",
                    maxLength: 20,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(20)",
                    oldMaxLength: 20
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<bool>(
                name: "Verstuurd",
                table: "Factuur",
                type: "TINYINT(1)",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "tinyint(1)"
            );

            migrationBuilder.AlterColumn<int>(
                name: "Order",
                table: "Factuur",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int"
            );

            migrationBuilder.AlterColumn<decimal>(
                name: "OpenstaandBedrag",
                table: "Factuur",
                type: "decimal(65,30)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)"
            );

            migrationBuilder.AlterColumn<int>(
                name: "KlantId",
                table: "Factuur",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int"
            );

            migrationBuilder.AlterColumn<int>(
                name: "Huurcontract",
                table: "Factuur",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int"
            );

            migrationBuilder.AlterColumn<bool>(
                name: "Geprint",
                table: "Factuur",
                type: "TINYINT(1)",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "tinyint(1)"
            );

            migrationBuilder.AlterColumn<int>(
                name: "Factuurnummer",
                table: "Factuur",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int"
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "FactuurText",
                    table: "Factuur",
                    type: "longtext",
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "longtext"
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "FactuurReferentie",
                    table: "Factuur",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "FactuurPostcode",
                    table: "Factuur",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "FactuurNaam",
                    table: "Factuur",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "FactuurContactpersoon",
                    table: "Factuur",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "EmailAdres",
                    table: "Factuur",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<bool>(
                name: "DigitaalGeprint",
                table: "Factuur",
                type: "TINYINT(1)",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "tinyint(1)"
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Contactpersoon",
                    table: "Factuur",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<bool>(
                name: "Betaald",
                table: "Factuur",
                type: "TINYINT(1)",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "tinyint(1)"
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "BTWnummer",
                    table: "Factuur",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "TypeCode",
                    table: "Druktype",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Type",
                    table: "Druktype",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<decimal>(
                name: "Marge",
                table: "Druktype",
                type: "decimal(65,30)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)"
            );

            migrationBuilder.AlterColumn<int>(
                name: "LeverancierId",
                table: "Druktype",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int"
            );

            migrationBuilder.AlterColumn<decimal>(
                name: "Korting",
                table: "Druktype",
                type: "decimal(65,30)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)"
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Betalingsvorm",
                    table: "Betalingsvorm",
                    type: "varchar(255)",
                    maxLength: 255,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Beeldmateriaal",
                    table: "Beeldmateriaal",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<int>(
                name: "Sorteervolgorde",
                table: "Artikelsubgroep",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int"
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Omschrijving",
                    table: "Artikelsubgroep",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Omschrijving",
                    table: "Artikelgroep",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<bool>(
                name: "Admin",
                table: "Werknemer",
                type: "TINYINT(1)",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "tinyint(1)"
            );

            migrationBuilder
                .AddColumn<string>(
                    name: "Referentie",
                    table: "PrijsopgaveVlaggenEnMasten",
                    type: "longtext",
                    nullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Notities",
                    table: "PrijsopgaveBedrukteVlaggen",
                    type: "longtext",
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "longtext"
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Bijzonderheden",
                    table: "PrijsopgaveBedrukteVlaggen",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "VoorraadArtikel",
                    table: "Artikel",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Verzendkosten",
                    table: "Artikel",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<decimal>(
                name: "Prijs",
                table: "Artikel",
                type: "decimal(65,30)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)"
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "OmschrijvingVoorKoppeling",
                    table: "Artikel",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "OmschrijvingLang",
                    table: "Artikel",
                    type: "varchar(255)",
                    maxLength: 255,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(255)",
                    oldMaxLength: 255
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Omschrijving",
                    table: "Artikel",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<int>(
                name: "MastId",
                table: "Artikel",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int"
            );

            migrationBuilder.AlterColumn<decimal>(
                name: "Inkoopprijs",
                table: "Artikel",
                type: "decimal(65,30)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)"
            );

            migrationBuilder.AlterColumn<int>(
                name: "FormaatId",
                table: "Artikel",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int"
            );

            migrationBuilder.AlterColumn<DateTime>(
                name: "DatumWijziging",
                table: "Artikel",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)"
            );

            migrationBuilder.AlterColumn<int>(
                name: "ArtikelSubgroep",
                table: "Artikel",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int"
            );

            migrationBuilder.AlterColumn<int>(
                name: "ArtikelGroep",
                table: "Artikel",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int"
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Afbeelding",
                    table: "Artikel",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: true,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<decimal>(
                name: "Actieprijs",
                table: "Artikel",
                type: "decimal(65,30)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)"
            );

            migrationBuilder.AlterColumn<DateTime>(
                name: "ActieVan",
                table: "Artikel",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)"
            );

            migrationBuilder.AlterColumn<DateTime>(
                name: "ActieTot",
                table: "Artikel",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)"
            );

            migrationBuilder.AlterColumn<int>(
                name: "Aantal",
                table: "Artikel",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int"
            );

            migrationBuilder.AddPrimaryKey(
                name: "PK_Werknemer",
                table: "Werknemer",
                column: "WerknemerId"
            );

            migrationBuilder.AddPrimaryKey(
                name: "PK_PrijsopgaveVlaggenEnMasten",
                table: "PrijsopgaveVlaggenEnMasten",
                column: "PrijsopgaveId"
            );

            migrationBuilder.AddPrimaryKey(
                name: "PK_PrijsopgaveBedrukteVlaggen",
                table: "PrijsopgaveBedrukteVlaggen",
                column: "PrijsopgaveId"
            );

            migrationBuilder.AddPrimaryKey(
                name: "PK_Artikel",
                table: "Artikel",
                columns: new[] { "ArtikelId", "Artikelnummer" }
            );

            migrationBuilder
                .CreateTable(
                    name: "Afmeting",
                    columns: table => new
                    {
                        FormaatId = table
                            .Column<int>(type: "int", nullable: false)
                            .Annotation(
                                "MySql:ValueGenerationStrategy",
                                MySqlValueGenerationStrategy.IdentityColumn
                            ),
                        Formaat = table
                            .Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                    },
                    constraints: table =>
                    {
                        table.PrimaryKey("PK_Afmeting", x => x.FormaatId);
                    }
                )
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .CreateTable(
                    name: "Brief",
                    columns: table => new
                    {
                        BriefId = table
                            .Column<int>(type: "int", nullable: false)
                            .Annotation(
                                "MySql:ValueGenerationStrategy",
                                MySqlValueGenerationStrategy.IdentityColumn
                            ),
                        KlantId = table.Column<int>(type: "int", nullable: true),
                        Briefdatum = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                        BriefTerAttentieVan = table
                            .Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                        Onderwerp = table
                            .Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                        BriefText = table
                            .Column<string>(type: "longtext", nullable: true)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                        WerknemerId = table.Column<int>(type: "int", nullable: true),
                    },
                    constraints: table =>
                    {
                        table.PrimaryKey("PK_Brief", x => x.BriefId);
                        table.ForeignKey(
                            name: "FK_Brief_Klant_KlantId",
                            column: x => x.KlantId,
                            principalTable: "Klant",
                            principalColumn: "KlantId"
                        );
                        table.ForeignKey(
                            name: "FK_Brief_Werknemer_WerknemerId",
                            column: x => x.WerknemerId,
                            principalTable: "Werknemer",
                            principalColumn: "WerknemerId"
                        );
                    }
                )
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .CreateTable(
                    name: "Doeksoort",
                    columns: table => new
                    {
                        DoeksoortId = table
                            .Column<int>(type: "int", nullable: false)
                            .Annotation(
                                "MySql:ValueGenerationStrategy",
                                MySqlValueGenerationStrategy.IdentityColumn
                            ),
                        Doeksoort = table
                            .Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                    },
                    constraints: table =>
                    {
                        table.PrimaryKey("PK_Doeksoort", x => x.DoeksoortId);
                    }
                )
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .CreateTable(
                    name: "InternetOfferte",
                    columns: table => new
                    {
                        OfferteId = table
                            .Column<int>(type: "int", nullable: false)
                            .Annotation(
                                "MySql:ValueGenerationStrategy",
                                MySqlValueGenerationStrategy.IdentityColumn
                            ),
                        KlantId = table.Column<int>(type: "int", nullable: true),
                        WerknemerId = table.Column<int>(type: "int", nullable: true),
                        DatumOfferte = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                        Afwerking = table
                            .Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                        Verpakking = table
                            .Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                        Levertijd = table
                            .Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                        Geprint = table.Column<bool>(type: "TINYINT(1)", nullable: true),
                        Bijzonderheden = table
                            .Column<string>(type: "longtext", nullable: true)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                        EmailAdres = table
                            .Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                        Betaling = table
                            .Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                        Contactpersoon = table
                            .Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                    },
                    constraints: table =>
                    {
                        table.PrimaryKey("PK_InternetOfferte", x => x.OfferteId);
                        table.ForeignKey(
                            name: "FK_InternetOfferte_Klant_KlantId",
                            column: x => x.KlantId,
                            principalTable: "Klant",
                            principalColumn: "KlantId"
                        );
                        table.ForeignKey(
                            name: "FK_InternetOfferte_Werknemer_WerknemerId",
                            column: x => x.WerknemerId,
                            principalTable: "Werknemer",
                            principalColumn: "WerknemerId"
                        );
                    }
                )
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .CreateTable(
                    name: "Keizen",
                    columns: table => new
                    {
                        Kiezen = table
                            .Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                    },
                    constraints: table =>
                    {
                        table.PrimaryKey("PK_Keizen", x => x.Kiezen);
                    }
                )
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .CreateTable(
                    name: "KeizenII",
                    columns: table => new
                    {
                        Kiezen = table
                            .Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                    },
                    constraints: table =>
                    {
                        table.PrimaryKey("PK_KeizenII", x => x.Kiezen);
                    }
                )
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .CreateTable(
                    name: "MastStokLengte",
                    columns: table => new
                    {
                        MastId = table
                            .Column<int>(type: "int", nullable: false)
                            .Annotation(
                                "MySql:ValueGenerationStrategy",
                                MySqlValueGenerationStrategy.IdentityColumn
                            ),
                        Lengte = table
                            .Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                    },
                    constraints: table =>
                    {
                        table.PrimaryKey("PK_MastStokLengte", x => x.MastId);
                    }
                )
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .CreateTable(
                    name: "OrderBevestiging",
                    columns: table => new
                    {
                        BevestigingId = table
                            .Column<int>(type: "int", nullable: false)
                            .Annotation(
                                "MySql:ValueGenerationStrategy",
                                MySqlValueGenerationStrategy.IdentityColumn
                            ),
                        Bevestiging = table
                            .Column<string>(type: "varchar(500)", maxLength: 500, nullable: false)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                    },
                    constraints: table =>
                    {
                        table.PrimaryKey("PK_OrderBevestiging", x => x.BevestigingId);
                    }
                )
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .CreateTable(
                    name: "Prijslijst",
                    columns: table => new
                    {
                        PrijslijstId = table
                            .Column<int>(type: "int", nullable: false)
                            .Annotation(
                                "MySql:ValueGenerationStrategy",
                                MySqlValueGenerationStrategy.IdentityColumn
                            ),
                        FormaatId = table.Column<int>(type: "int", nullable: false),
                        Hoeveelheid = table.Column<int>(type: "int", nullable: false),
                        TypeId = table.Column<int>(type: "int", nullable: false),
                        Kleuren = table.Column<int>(type: "int", nullable: false),
                        Prijs = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                        ArtikelCode = table
                            .Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                    },
                    constraints: table =>
                    {
                        table.PrimaryKey("PK_Prijslijst", x => x.PrijslijstId);
                    }
                )
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .CreateTable(
                    name: "ReferentieText",
                    columns: table => new
                    {
                        ReferentieId = table
                            .Column<int>(type: "int", nullable: false)
                            .Annotation(
                                "MySql:ValueGenerationStrategy",
                                MySqlValueGenerationStrategy.IdentityColumn
                            ),
                        ReferentieText = table
                            .Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                    },
                    constraints: table =>
                    {
                        table.PrimaryKey("PK_ReferentieText", x => x.ReferentieId);
                    }
                )
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .CreateTable(
                    name: "Sticker",
                    columns: table => new
                    {
                        StickerId = table
                            .Column<int>(type: "int", nullable: false)
                            .Annotation(
                                "MySql:ValueGenerationStrategy",
                                MySqlValueGenerationStrategy.IdentityColumn
                            ),
                        Sticker = table
                            .Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                    },
                    constraints: table =>
                    {
                        table.PrimaryKey("PK_Sticker", x => x.StickerId);
                    }
                )
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .CreateTable(
                    name: "Transactie",
                    columns: table => new
                    {
                        TransactieId = table
                            .Column<int>(type: "int", nullable: false)
                            .Annotation(
                                "MySql:ValueGenerationStrategy",
                                MySqlValueGenerationStrategy.IdentityColumn
                            ),
                        TransactieDatum = table.Column<DateTime>(
                            type: "datetime(6)",
                            nullable: false
                        ),
                        TransactieBedrag = table.Column<decimal>(
                            type: "decimal(18,2)",
                            nullable: false
                        ),
                        Kassabonnummer = table
                            .Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                        Beschrijving = table
                            .Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                        BetalingsvormId = table.Column<int>(type: "int", nullable: true),
                        OrderIdVlaggenenMasten = table.Column<int>(type: "int", nullable: true),
                        OrderIdBedrukteVlaggen = table.Column<int>(type: "int", nullable: true),
                        FactuurId = table.Column<int>(type: "int", nullable: true),
                        HuurcontractId = table.Column<int>(type: "int", nullable: true),
                        WinkelVerkoopId = table.Column<int>(type: "int", nullable: true),
                        WerknemerId = table.Column<int>(type: "int", nullable: true),
                        Verwerkt = table.Column<bool>(type: "TINYINT(1)", nullable: true),
                    },
                    constraints: table =>
                    {
                        table.PrimaryKey("PK_Transactie", x => x.TransactieId);
                    }
                )
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .CreateTable(
                    name: "VlagAfwerking",
                    columns: table => new
                    {
                        AfwerkingId = table
                            .Column<int>(type: "int", nullable: false)
                            .Annotation(
                                "MySql:ValueGenerationStrategy",
                                MySqlValueGenerationStrategy.IdentityColumn
                            ),
                        Afwerking = table
                            .Column<string>(type: "varchar(500)", maxLength: 500, nullable: false)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                    },
                    constraints: table =>
                    {
                        table.PrimaryKey("PK_VlagAfwerking", x => x.AfwerkingId);
                    }
                )
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .CreateTable(
                    name: "VlagMaterial",
                    columns: table => new
                    {
                        MateriaalId = table
                            .Column<int>(type: "int", nullable: false)
                            .Annotation(
                                "MySql:ValueGenerationStrategy",
                                MySqlValueGenerationStrategy.IdentityColumn
                            ),
                        Materiaal = table
                            .Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                    },
                    constraints: table =>
                    {
                        table.PrimaryKey("PK_VlagMaterial", x => x.MateriaalId);
                    }
                )
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .CreateTable(
                    name: "VlagVerpakking",
                    columns: table => new
                    {
                        VerpakkingId = table
                            .Column<int>(type: "int", nullable: false)
                            .Annotation(
                                "MySql:ValueGenerationStrategy",
                                MySqlValueGenerationStrategy.IdentityColumn
                            ),
                        Verpakking = table
                            .Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                    },
                    constraints: table =>
                    {
                        table.PrimaryKey("PK_VlagVerpakking", x => x.VerpakkingId);
                    }
                )
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .CreateTable(
                    name: "VoorraadText",
                    columns: table => new
                    {
                        VoorraadTextId = table
                            .Column<int>(type: "int", nullable: false)
                            .Annotation(
                                "MySql:ValueGenerationStrategy",
                                MySqlValueGenerationStrategy.IdentityColumn
                            ),
                        VoorraadText = table
                            .Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                    },
                    constraints: table =>
                    {
                        table.PrimaryKey("PK_VoorraadText", x => x.VoorraadTextId);
                    }
                )
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .CreateTable(
                    name: "Winkelverkoop",
                    columns: table => new
                    {
                        WinkelVerkoopId = table
                            .Column<int>(type: "int", nullable: false)
                            .Annotation(
                                "MySql:ValueGenerationStrategy",
                                MySqlValueGenerationStrategy.IdentityColumn
                            ),
                        DatumWinkelverkoop = table.Column<DateTime>(
                            type: "datetime(6)",
                            nullable: false
                        ),
                        Kassabonnummer = table
                            .Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                        Referentie = table
                            .Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                        Notities = table
                            .Column<string>(type: "longtext", nullable: true)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                        KlantId = table.Column<int>(type: "int", nullable: true),
                        Naam = table
                            .Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                        Adres = table
                            .Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                        Woonplaats = table
                            .Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                        Postcode = table
                            .Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                        Geprint = table.Column<bool>(type: "TINYINT(1)", nullable: true),
                        Betalingsvorm = table
                            .Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                        Werknemer = table
                            .Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                        BTW = table.Column<double>(type: "double", nullable: false),
                    },
                    constraints: table =>
                    {
                        table.PrimaryKey("PK_Winkelverkoop", x => x.WinkelVerkoopId);
                    }
                )
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .CreateTable(
                    name: "InternetOfferteRegels",
                    columns: table => new
                    {
                        OfferteRegelId = table
                            .Column<int>(type: "int", nullable: false)
                            .Annotation(
                                "MySql:ValueGenerationStrategy",
                                MySqlValueGenerationStrategy.IdentityColumn
                            ),
                        OfferteId = table.Column<int>(type: "int", nullable: false),
                        Hoogte = table.Column<int>(type: "int", nullable: false),
                        Breedte = table.Column<int>(type: "int", nullable: false),
                        Aantal = table.Column<int>(type: "int", nullable: false),
                        Stuksprijs = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                        Omschrijving = table
                            .Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                        InternetOfferteOfferteId = table.Column<int>(type: "int", nullable: true),
                    },
                    constraints: table =>
                    {
                        table.PrimaryKey("PK_InternetOfferteRegels", x => x.OfferteRegelId);
                        table.ForeignKey(
                            name: "FK_InternetOfferteRegels_InternetOfferte_InternetOfferteOfferte~",
                            column: x => x.InternetOfferteOfferteId,
                            principalTable: "InternetOfferte",
                            principalColumn: "OfferteId"
                        );
                    }
                )
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .CreateTable(
                    name: "WinkelverkoopRegels",
                    columns: table => new
                    {
                        WinkelVerkoopRegelId = table
                            .Column<int>(type: "int", nullable: false)
                            .Annotation(
                                "MySql:ValueGenerationStrategy",
                                MySqlValueGenerationStrategy.IdentityColumn
                            ),
                        WinkelVerkoopId = table.Column<int>(type: "int", nullable: false),
                        Artikelnummer = table
                            .Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                        Hoeveelheid = table.Column<int>(type: "int", nullable: false),
                        Omschrijving = table
                            .Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                        Prijs = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                        Sorteervolgorde = table.Column<int>(type: "int", nullable: false),
                    },
                    constraints: table =>
                    {
                        table.PrimaryKey("PK_WinkelverkoopRegels", x => x.WinkelVerkoopRegelId);
                        table.ForeignKey(
                            name: "FK_WinkelverkoopRegels_Winkelverkoop_WinkelVerkoopId",
                            column: x => x.WinkelVerkoopId,
                            principalTable: "Winkelverkoop",
                            principalColumn: "WinkelVerkoopId",
                            onDelete: ReferentialAction.Cascade
                        );
                    }
                )
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_PrijsopgaveVlaggenEnMastenRegels_PrijsopgaveId",
                table: "PrijsopgaveVlaggenEnMastenRegels",
                column: "PrijsopgaveId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_PrijsopgaveBedrukteVlaggenRegels_PrijsopgaveId",
                table: "PrijsopgaveBedrukteVlaggenRegels",
                column: "PrijsopgaveId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_OrderVlaggenEnMastenRegels_OrderId",
                table: "OrderVlaggenEnMastenRegels",
                column: "OrderId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_OrderVlaggenEnMasten_KlantId",
                table: "OrderVlaggenEnMasten",
                column: "KlantId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_OrderVlaggenEnMasten_WerknemerId",
                table: "OrderVlaggenEnMasten",
                column: "WerknemerId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_OrderBedrukteVlaggenRegels_OrderId",
                table: "OrderBedrukteVlaggenRegels",
                column: "OrderId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_OrderBedrukteVlaggen_KlantId",
                table: "OrderBedrukteVlaggen",
                column: "KlantId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_OrderBedrukteVlaggen_WerknemerId",
                table: "OrderBedrukteVlaggen",
                column: "WerknemerId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_HuurcontractRegels_HuurcontractId",
                table: "HuurcontractRegels",
                column: "HuurcontractId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Huurcontract_KlantId",
                table: "Huurcontract",
                column: "KlantId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Huurcontract_WerknemerId",
                table: "Huurcontract",
                column: "WerknemerId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Herinnering_KlantId",
                table: "Herinnering",
                column: "KlantId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Herinnering_WerknemerId",
                table: "Herinnering",
                column: "WerknemerId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_FactuurRegels_FactuurId",
                table: "FactuurRegels",
                column: "FactuurId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Factuur_KlantId",
                table: "Factuur",
                column: "KlantId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Druktype_LeverancierId",
                table: "Druktype",
                column: "LeverancierId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_PrijsopgaveVlaggenEnMasten_KlantId",
                table: "PrijsopgaveVlaggenEnMasten",
                column: "KlantId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_PrijsopgaveVlaggenEnMasten_WerknemerId",
                table: "PrijsopgaveVlaggenEnMasten",
                column: "WerknemerId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_PrijsopgaveBedrukteVlaggen_KlantId",
                table: "PrijsopgaveBedrukteVlaggen",
                column: "KlantId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_PrijsopgaveBedrukteVlaggen_WerknemerId",
                table: "PrijsopgaveBedrukteVlaggen",
                column: "WerknemerId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Brief_KlantId",
                table: "Brief",
                column: "KlantId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Brief_WerknemerId",
                table: "Brief",
                column: "WerknemerId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_InternetOfferte_KlantId",
                table: "InternetOfferte",
                column: "KlantId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_InternetOfferte_WerknemerId",
                table: "InternetOfferte",
                column: "WerknemerId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_InternetOfferteRegels_InternetOfferteOfferteId",
                table: "InternetOfferteRegels",
                column: "InternetOfferteOfferteId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_WinkelverkoopRegels_WinkelVerkoopId",
                table: "WinkelverkoopRegels",
                column: "WinkelVerkoopId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Artikel_Artikelgroep_ArtikelgroepModelArtikelGroepId",
                table: "Artikel",
                column: "ArtikelgroepModelArtikelGroepId",
                principalTable: "Artikelgroep",
                principalColumn: "ArtikelGroepId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Artikel_Artikelsubgroep_ArtikelsubgroepModelArtikelsubgroepId",
                table: "Artikel",
                column: "ArtikelsubgroepModelArtikelsubgroepId",
                principalTable: "Artikelsubgroep",
                principalColumn: "ArtikelsubgroepId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Druktype_Leverancier_LeverancierId",
                table: "Druktype",
                column: "LeverancierId",
                principalTable: "Leverancier",
                principalColumn: "LeverancierId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Factuur_Klant_KlantId",
                table: "Factuur",
                column: "KlantId",
                principalTable: "Klant",
                principalColumn: "KlantId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_FactuurRegels_Factuur_FactuurId",
                table: "FactuurRegels",
                column: "FactuurId",
                principalTable: "Factuur",
                principalColumn: "FactuurId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Herinnering_Klant_KlantId",
                table: "Herinnering",
                column: "KlantId",
                principalTable: "Klant",
                principalColumn: "KlantId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Herinnering_Werknemer_WerknemerId",
                table: "Herinnering",
                column: "WerknemerId",
                principalTable: "Werknemer",
                principalColumn: "WerknemerId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Huurcontract_Klant_KlantId",
                table: "Huurcontract",
                column: "KlantId",
                principalTable: "Klant",
                principalColumn: "KlantId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Huurcontract_Werknemer_WerknemerId",
                table: "Huurcontract",
                column: "WerknemerId",
                principalTable: "Werknemer",
                principalColumn: "WerknemerId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_HuurcontractRegels_Huurcontract_HuurcontractId",
                table: "HuurcontractRegels",
                column: "HuurcontractId",
                principalTable: "Huurcontract",
                principalColumn: "HuurcontractId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_OrderBedrukteVlaggen_Klant_KlantId",
                table: "OrderBedrukteVlaggen",
                column: "KlantId",
                principalTable: "Klant",
                principalColumn: "KlantId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_OrderBedrukteVlaggen_Werknemer_WerknemerId",
                table: "OrderBedrukteVlaggen",
                column: "WerknemerId",
                principalTable: "Werknemer",
                principalColumn: "WerknemerId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_OrderBedrukteVlaggenRegels_OrderBedrukteVlaggen_OrderId",
                table: "OrderBedrukteVlaggenRegels",
                column: "OrderId",
                principalTable: "OrderBedrukteVlaggen",
                principalColumn: "OrderId",
                onDelete: ReferentialAction.Cascade
            );

            migrationBuilder.AddForeignKey(
                name: "FK_OrderVlaggenEnMasten_Klant_KlantId",
                table: "OrderVlaggenEnMasten",
                column: "KlantId",
                principalTable: "Klant",
                principalColumn: "KlantId",
                onDelete: ReferentialAction.Cascade
            );

            migrationBuilder.AddForeignKey(
                name: "FK_OrderVlaggenEnMasten_Werknemer_WerknemerId",
                table: "OrderVlaggenEnMasten",
                column: "WerknemerId",
                principalTable: "Werknemer",
                principalColumn: "WerknemerId",
                onDelete: ReferentialAction.Cascade
            );

            migrationBuilder.AddForeignKey(
                name: "FK_OrderVlaggenEnMastenRegels_OrderVlaggenEnMasten_OrderId",
                table: "OrderVlaggenEnMastenRegels",
                column: "OrderId",
                principalTable: "OrderVlaggenEnMasten",
                principalColumn: "OrderId",
                onDelete: ReferentialAction.Cascade
            );

            migrationBuilder.AddForeignKey(
                name: "FK_PrijsopgaveBedrukteVlaggen_Klant_KlantId",
                table: "PrijsopgaveBedrukteVlaggen",
                column: "KlantId",
                principalTable: "Klant",
                principalColumn: "KlantId",
                onDelete: ReferentialAction.Cascade
            );

            migrationBuilder.AddForeignKey(
                name: "FK_PrijsopgaveBedrukteVlaggen_Werknemer_WerknemerId",
                table: "PrijsopgaveBedrukteVlaggen",
                column: "WerknemerId",
                principalTable: "Werknemer",
                principalColumn: "WerknemerId",
                onDelete: ReferentialAction.Cascade
            );

            migrationBuilder.AddForeignKey(
                name: "FK_PrijsopgaveBedrukteVlaggenRegels_PrijsopgaveBedrukteVlaggen_~",
                table: "PrijsopgaveBedrukteVlaggenRegels",
                column: "PrijsopgaveId",
                principalTable: "PrijsopgaveBedrukteVlaggen",
                principalColumn: "PrijsopgaveId",
                onDelete: ReferentialAction.Cascade
            );

            migrationBuilder.AddForeignKey(
                name: "FK_PrijsopgaveVlaggenEnMasten_Klant_KlantId",
                table: "PrijsopgaveVlaggenEnMasten",
                column: "KlantId",
                principalTable: "Klant",
                principalColumn: "KlantId",
                onDelete: ReferentialAction.Cascade
            );

            migrationBuilder.AddForeignKey(
                name: "FK_PrijsopgaveVlaggenEnMasten_Werknemer_WerknemerId",
                table: "PrijsopgaveVlaggenEnMasten",
                column: "WerknemerId",
                principalTable: "Werknemer",
                principalColumn: "WerknemerId",
                onDelete: ReferentialAction.Cascade
            );

            migrationBuilder.AddForeignKey(
                name: "FK_PrijsopgaveVlaggenEnMastenRegels_PrijsopgaveVlaggenEnMasten_~",
                table: "PrijsopgaveVlaggenEnMastenRegels",
                column: "PrijsopgaveId",
                principalTable: "PrijsopgaveVlaggenEnMasten",
                principalColumn: "PrijsopgaveId",
                onDelete: ReferentialAction.Cascade
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Artikel_Artikelgroep_ArtikelgroepModelArtikelGroepId",
                table: "Artikel"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Artikel_Artikelsubgroep_ArtikelsubgroepModelArtikelsubgroepId",
                table: "Artikel"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Druktype_Leverancier_LeverancierId",
                table: "Druktype"
            );

            migrationBuilder.DropForeignKey(name: "FK_Factuur_Klant_KlantId", table: "Factuur");

            migrationBuilder.DropForeignKey(
                name: "FK_FactuurRegels_Factuur_FactuurId",
                table: "FactuurRegels"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Herinnering_Klant_KlantId",
                table: "Herinnering"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Herinnering_Werknemer_WerknemerId",
                table: "Herinnering"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Huurcontract_Klant_KlantId",
                table: "Huurcontract"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_Huurcontract_Werknemer_WerknemerId",
                table: "Huurcontract"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_HuurcontractRegels_Huurcontract_HuurcontractId",
                table: "HuurcontractRegels"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_OrderBedrukteVlaggen_Klant_KlantId",
                table: "OrderBedrukteVlaggen"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_OrderBedrukteVlaggen_Werknemer_WerknemerId",
                table: "OrderBedrukteVlaggen"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_OrderBedrukteVlaggenRegels_OrderBedrukteVlaggen_OrderId",
                table: "OrderBedrukteVlaggenRegels"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_OrderVlaggenEnMasten_Klant_KlantId",
                table: "OrderVlaggenEnMasten"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_OrderVlaggenEnMasten_Werknemer_WerknemerId",
                table: "OrderVlaggenEnMasten"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_OrderVlaggenEnMastenRegels_OrderVlaggenEnMasten_OrderId",
                table: "OrderVlaggenEnMastenRegels"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_PrijsopgaveBedrukteVlaggen_Klant_KlantId",
                table: "PrijsopgaveBedrukteVlaggen"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_PrijsopgaveBedrukteVlaggen_Werknemer_WerknemerId",
                table: "PrijsopgaveBedrukteVlaggen"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_PrijsopgaveBedrukteVlaggenRegels_PrijsopgaveBedrukteVlaggen_~",
                table: "PrijsopgaveBedrukteVlaggenRegels"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_PrijsopgaveVlaggenEnMasten_Klant_KlantId",
                table: "PrijsopgaveVlaggenEnMasten"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_PrijsopgaveVlaggenEnMasten_Werknemer_WerknemerId",
                table: "PrijsopgaveVlaggenEnMasten"
            );

            migrationBuilder.DropForeignKey(
                name: "FK_PrijsopgaveVlaggenEnMastenRegels_PrijsopgaveVlaggenEnMasten_~",
                table: "PrijsopgaveVlaggenEnMastenRegels"
            );

            migrationBuilder.DropTable(name: "Afmeting");

            migrationBuilder.DropTable(name: "Brief");

            migrationBuilder.DropTable(name: "Doeksoort");

            migrationBuilder.DropTable(name: "InternetOfferteRegels");

            migrationBuilder.DropTable(name: "Keizen");

            migrationBuilder.DropTable(name: "KeizenII");

            migrationBuilder.DropTable(name: "MastStokLengte");

            migrationBuilder.DropTable(name: "OrderBevestiging");

            migrationBuilder.DropTable(name: "Prijslijst");

            migrationBuilder.DropTable(name: "ReferentieText");

            migrationBuilder.DropTable(name: "Sticker");

            migrationBuilder.DropTable(name: "Transactie");

            migrationBuilder.DropTable(name: "VlagAfwerking");

            migrationBuilder.DropTable(name: "VlagMaterial");

            migrationBuilder.DropTable(name: "VlagVerpakking");

            migrationBuilder.DropTable(name: "VoorraadText");

            migrationBuilder.DropTable(name: "WinkelverkoopRegels");

            migrationBuilder.DropTable(name: "InternetOfferte");

            migrationBuilder.DropTable(name: "Winkelverkoop");

            migrationBuilder.DropIndex(
                name: "IX_PrijsopgaveVlaggenEnMastenRegels_PrijsopgaveId",
                table: "PrijsopgaveVlaggenEnMastenRegels"
            );

            migrationBuilder.DropIndex(
                name: "IX_PrijsopgaveBedrukteVlaggenRegels_PrijsopgaveId",
                table: "PrijsopgaveBedrukteVlaggenRegels"
            );

            migrationBuilder.DropIndex(
                name: "IX_OrderVlaggenEnMastenRegels_OrderId",
                table: "OrderVlaggenEnMastenRegels"
            );

            migrationBuilder.DropIndex(
                name: "IX_OrderVlaggenEnMasten_KlantId",
                table: "OrderVlaggenEnMasten"
            );

            migrationBuilder.DropIndex(
                name: "IX_OrderVlaggenEnMasten_WerknemerId",
                table: "OrderVlaggenEnMasten"
            );

            migrationBuilder.DropIndex(
                name: "IX_OrderBedrukteVlaggenRegels_OrderId",
                table: "OrderBedrukteVlaggenRegels"
            );

            migrationBuilder.DropIndex(
                name: "IX_OrderBedrukteVlaggen_KlantId",
                table: "OrderBedrukteVlaggen"
            );

            migrationBuilder.DropIndex(
                name: "IX_OrderBedrukteVlaggen_WerknemerId",
                table: "OrderBedrukteVlaggen"
            );

            migrationBuilder.DropIndex(
                name: "IX_HuurcontractRegels_HuurcontractId",
                table: "HuurcontractRegels"
            );

            migrationBuilder.DropIndex(name: "IX_Huurcontract_KlantId", table: "Huurcontract");

            migrationBuilder.DropIndex(name: "IX_Huurcontract_WerknemerId", table: "Huurcontract");

            migrationBuilder.DropIndex(name: "IX_Herinnering_KlantId", table: "Herinnering");

            migrationBuilder.DropIndex(name: "IX_Herinnering_WerknemerId", table: "Herinnering");

            migrationBuilder.DropIndex(name: "IX_FactuurRegels_FactuurId", table: "FactuurRegels");

            migrationBuilder.DropIndex(name: "IX_Factuur_KlantId", table: "Factuur");

            migrationBuilder.DropIndex(name: "IX_Druktype_LeverancierId", table: "Druktype");

            migrationBuilder.DropPrimaryKey(name: "PK_Werknemer", table: "Werknemer");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PrijsopgaveVlaggenEnMasten",
                table: "PrijsopgaveVlaggenEnMasten"
            );

            migrationBuilder.DropIndex(
                name: "IX_PrijsopgaveVlaggenEnMasten_KlantId",
                table: "PrijsopgaveVlaggenEnMasten"
            );

            migrationBuilder.DropIndex(
                name: "IX_PrijsopgaveVlaggenEnMasten_WerknemerId",
                table: "PrijsopgaveVlaggenEnMasten"
            );

            migrationBuilder.DropPrimaryKey(
                name: "PK_PrijsopgaveBedrukteVlaggen",
                table: "PrijsopgaveBedrukteVlaggen"
            );

            migrationBuilder.DropIndex(
                name: "IX_PrijsopgaveBedrukteVlaggen_KlantId",
                table: "PrijsopgaveBedrukteVlaggen"
            );

            migrationBuilder.DropIndex(
                name: "IX_PrijsopgaveBedrukteVlaggen_WerknemerId",
                table: "PrijsopgaveBedrukteVlaggen"
            );

            migrationBuilder.DropPrimaryKey(name: "PK_Artikel", table: "Artikel");

            migrationBuilder.DropColumn(name: "Referentie", table: "OrderBedrukteVlaggen");

            migrationBuilder.DropColumn(name: "AfleverPostcode", table: "Huurcontract");

            migrationBuilder.DropColumn(name: "Referentie", table: "PrijsopgaveVlaggenEnMasten");

            migrationBuilder.RenameTable(name: "Werknemer", newName: "WerknemersModel");

            migrationBuilder.RenameTable(
                name: "PrijsopgaveVlaggenEnMasten",
                newName: "PrijsopgaveVlaggenEnMastenModel"
            );

            migrationBuilder.RenameTable(
                name: "PrijsopgaveBedrukteVlaggen",
                newName: "PrijsopgaveBedrukteVlaggenModel"
            );

            migrationBuilder.RenameTable(name: "Artikel", newName: "ArtikelModel");

            migrationBuilder.RenameIndex(
                name: "IX_Artikel_ArtikelsubgroepModelArtikelsubgroepId",
                table: "ArtikelModel",
                newName: "IX_ArtikelModel_ArtikelsubgroepModelArtikelsubgroepId"
            );

            migrationBuilder.RenameIndex(
                name: "IX_Artikel_ArtikelgroepModelArtikelGroepId",
                table: "ArtikelModel",
                newName: "IX_ArtikelModel_ArtikelgroepModelArtikelGroepId"
            );

            migrationBuilder.AddColumn<int>(
                name: "PrijsopgaveVlaggenEnMastenModelPrijsopgaveId",
                table: "PrijsopgaveVlaggenEnMastenRegels",
                type: "int",
                nullable: true
            );

            migrationBuilder.AddColumn<int>(
                name: "PrijsopgaveBedrukteVlaggenModelPrijsopgaveId",
                table: "PrijsopgaveBedrukteVlaggenRegels",
                type: "int",
                nullable: true
            );

            migrationBuilder.UpdateData(
                table: "OrderVlaggenEnMastenRegels",
                keyColumn: "Notities",
                keyValue: null,
                column: "Notities",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Notities",
                    table: "OrderVlaggenEnMastenRegels",
                    type: "longtext",
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "longtext",
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "OrderVlaggenEnMastenModelOrderId",
                table: "OrderVlaggenEnMastenRegels",
                type: "int",
                nullable: true
            );

            migrationBuilder.UpdateData(
                table: "OrderVlaggenEnMasten",
                keyColumn: "Notities",
                keyValue: null,
                column: "Notities",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Notities",
                    table: "OrderVlaggenEnMasten",
                    type: "longtext",
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "longtext",
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "OrderVlaggenEnMasten",
                keyColumn: "Bijzonderheden",
                keyValue: null,
                column: "Bijzonderheden",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Bijzonderheden",
                    table: "OrderVlaggenEnMasten",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder
                .AlterColumn<string>(
                    name: "Bevestiging",
                    table: "OrderVlaggenEnMasten",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(255)",
                    oldMaxLength: 255
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "KlantModelKlantId",
                table: "OrderVlaggenEnMasten",
                type: "int",
                nullable: true
            );

            migrationBuilder.AddColumn<int>(
                name: "WerknemersModelWerknemerId",
                table: "OrderVlaggenEnMasten",
                type: "int",
                nullable: true
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Betaling",
                    table: "OrderBetaling",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(255)",
                    oldMaxLength: 255
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "OrderBedrukteVlaggenRegels",
                keyColumn: "Notities",
                keyValue: null,
                column: "Notities",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Notities",
                    table: "OrderBedrukteVlaggenRegels",
                    type: "longtext",
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "longtext",
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "OrderBedrukteVlaggenRegels",
                keyColumn: "ExtraLevering",
                keyValue: null,
                column: "ExtraLevering",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "ExtraLevering",
                    table: "OrderBedrukteVlaggenRegels",
                    type: "varchar(70)",
                    maxLength: 70,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(70)",
                    oldMaxLength: 70,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "OrderBedrukteVlaggenModelOrderId",
                table: "OrderBedrukteVlaggenRegels",
                type: "int",
                nullable: true
            );

            migrationBuilder.AlterColumn<int>(
                name: "WerknemerId",
                table: "OrderBedrukteVlaggen",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true
            );

            migrationBuilder.UpdateData(
                table: "OrderBedrukteVlaggen",
                keyColumn: "Verpakking",
                keyValue: null,
                column: "Verpakking",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Verpakking",
                    table: "OrderBedrukteVlaggen",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "OrderBedrukteVlaggen",
                keyColumn: "Sticker",
                keyValue: null,
                column: "Sticker",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Sticker",
                    table: "OrderBedrukteVlaggen",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<DateTime>(
                name: "Produktiedatum",
                table: "OrderBedrukteVlaggen",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<bool>(
                name: "ProduktieKlaar",
                table: "OrderBedrukteVlaggen",
                type: "tinyint(1)",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "TINYINT(1)"
            );

            migrationBuilder.AlterColumn<int>(
                name: "PrijsopgaveId",
                table: "OrderBedrukteVlaggen",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true
            );

            migrationBuilder.UpdateData(
                table: "OrderBedrukteVlaggen",
                keyColumn: "Ordernummer",
                keyValue: null,
                column: "Ordernummer",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Ordernummer",
                    table: "OrderBedrukteVlaggen",
                    type: "varchar(10)",
                    maxLength: 10,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(10)",
                    oldMaxLength: 10,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<DateTime>(
                name: "Orderdatum",
                table: "OrderBedrukteVlaggen",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldNullable: true
            );

            migrationBuilder.UpdateData(
                table: "OrderBedrukteVlaggen",
                keyColumn: "NotitiesInkoop",
                keyValue: null,
                column: "NotitiesInkoop",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "NotitiesInkoop",
                    table: "OrderBedrukteVlaggen",
                    type: "longtext",
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "longtext",
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "OrderBedrukteVlaggen",
                keyColumn: "Notities",
                keyValue: null,
                column: "Notities",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Notities",
                    table: "OrderBedrukteVlaggen",
                    type: "longtext",
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "longtext",
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "OrderBedrukteVlaggen",
                keyColumn: "NaamVlag",
                keyValue: null,
                column: "NaamVlag",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "NaamVlag",
                    table: "OrderBedrukteVlaggen",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "OrderBedrukteVlaggen",
                keyColumn: "Materiaal",
                keyValue: null,
                column: "Materiaal",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Materiaal",
                    table: "OrderBedrukteVlaggen",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "OrderBedrukteVlaggen",
                keyColumn: "LokatieVlag",
                keyValue: null,
                column: "LokatieVlag",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "LokatieVlag",
                    table: "OrderBedrukteVlaggen",
                    type: "varchar(255)",
                    maxLength: 255,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(255)",
                    oldMaxLength: 255,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "OrderBedrukteVlaggen",
                keyColumn: "Levering",
                keyValue: null,
                column: "Levering",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Levering",
                    table: "OrderBedrukteVlaggen",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<int>(
                name: "LeverancierId",
                table: "OrderBedrukteVlaggen",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true
            );

            migrationBuilder.UpdateData(
                table: "OrderBedrukteVlaggen",
                keyColumn: "Label",
                keyValue: null,
                column: "Label",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Label",
                    table: "OrderBedrukteVlaggen",
                    type: "varchar(5)",
                    maxLength: 5,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(5)",
                    oldMaxLength: 5,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<int>(
                name: "KlantId",
                table: "OrderBedrukteVlaggen",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<int>(
                name: "HerhaalOrderId",
                table: "OrderBedrukteVlaggen",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<bool>(
                name: "Geprint",
                table: "OrderBedrukteVlaggen",
                type: "tinyint(1)",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "TINYINT(1)"
            );

            migrationBuilder.UpdateData(
                table: "OrderBedrukteVlaggen",
                keyColumn: "Gefactureerd",
                keyValue: null,
                column: "Gefactureerd",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Gefactureerd",
                    table: "OrderBedrukteVlaggen",
                    type: "varchar(15)",
                    maxLength: 15,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(15)",
                    oldMaxLength: 15,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "OrderBedrukteVlaggen",
                keyColumn: "EmailAdres",
                keyValue: null,
                column: "EmailAdres",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "EmailAdres",
                    table: "OrderBedrukteVlaggen",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "OrderBedrukteVlaggen",
                keyColumn: "Contactpersoon",
                keyValue: null,
                column: "Contactpersoon",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Contactpersoon",
                    table: "OrderBedrukteVlaggen",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "OrderBedrukteVlaggen",
                keyColumn: "Bijzonderheden",
                keyValue: null,
                column: "Bijzonderheden",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Bijzonderheden",
                    table: "OrderBedrukteVlaggen",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "OrderBedrukteVlaggen",
                keyColumn: "Bevestiging",
                keyValue: null,
                column: "Bevestiging",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Bevestiging",
                    table: "OrderBedrukteVlaggen",
                    type: "varchar(255)",
                    maxLength: 255,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(255)",
                    oldMaxLength: 255,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "OrderBedrukteVlaggen",
                keyColumn: "Betaling",
                keyValue: null,
                column: "Betaling",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Betaling",
                    table: "OrderBedrukteVlaggen",
                    type: "varchar(255)",
                    maxLength: 255,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(255)",
                    oldMaxLength: 255,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "OrderBedrukteVlaggen",
                keyColumn: "Beeldmateriaal",
                keyValue: null,
                column: "Beeldmateriaal",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Beeldmateriaal",
                    table: "OrderBedrukteVlaggen",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "OrderBedrukteVlaggen",
                keyColumn: "Afwerking",
                keyValue: null,
                column: "Afwerking",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Afwerking",
                    table: "OrderBedrukteVlaggen",
                    type: "varchar(255)",
                    maxLength: 255,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(255)",
                    oldMaxLength: 255,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<DateTime>(
                name: "Afleverdatum",
                table: "OrderBedrukteVlaggen",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<bool>(
                name: "Afgeleverd",
                table: "OrderBedrukteVlaggen",
                type: "tinyint(1)",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "TINYINT(1)"
            );

            migrationBuilder.AddColumn<int>(
                name: "KlantModelKlantId",
                table: "OrderBedrukteVlaggen",
                type: "int",
                nullable: true
            );

            migrationBuilder.AddColumn<int>(
                name: "WerknemersModelWerknemerId",
                table: "OrderBedrukteVlaggen",
                type: "int",
                nullable: true
            );

            migrationBuilder.UpdateData(
                table: "MyCompanyInformation",
                keyColumn: "StateOrProvince",
                keyValue: null,
                column: "StateOrProvince",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "StateOrProvince",
                    table: "MyCompanyInformation",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<double>(
                name: "SalesTaxRate",
                table: "MyCompanyInformation",
                type: "double",
                nullable: false,
                defaultValue: 0.0,
                oldClrType: typeof(double),
                oldType: "double",
                oldNullable: true
            );

            migrationBuilder.UpdateData(
                table: "MyCompanyInformation",
                keyColumn: "PostalCode",
                keyValue: null,
                column: "PostalCode",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "PostalCode",
                    table: "MyCompanyInformation",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "MyCompanyInformation",
                keyColumn: "PhoneNumber",
                keyValue: null,
                column: "PhoneNumber",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "PhoneNumber",
                    table: "MyCompanyInformation",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<int>(
                name: "KassaBonnummer",
                table: "MyCompanyInformation",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true
            );

            migrationBuilder.UpdateData(
                table: "MyCompanyInformation",
                keyColumn: "FaxNumber",
                keyValue: null,
                column: "FaxNumber",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "FaxNumber",
                    table: "MyCompanyInformation",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<int>(
                name: "Factuurnummer",
                table: "MyCompanyInformation",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true
            );

            migrationBuilder.UpdateData(
                table: "MyCompanyInformation",
                keyColumn: "EmailAdres",
                keyValue: null,
                column: "EmailAdres",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "EmailAdres",
                    table: "MyCompanyInformation",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "MyCompanyInformation",
                keyColumn: "DefaultInvoiceDescription",
                keyValue: null,
                column: "DefaultInvoiceDescription",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "DefaultInvoiceDescription",
                    table: "MyCompanyInformation",
                    type: "longtext",
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "longtext",
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "MyCompanyInformation",
                keyColumn: "Country",
                keyValue: null,
                column: "Country",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Country",
                    table: "MyCompanyInformation",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "MyCompanyInformation",
                keyColumn: "CompanyName",
                keyValue: null,
                column: "CompanyName",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "CompanyName",
                    table: "MyCompanyInformation",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "MyCompanyInformation",
                keyColumn: "City",
                keyValue: null,
                column: "City",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "City",
                    table: "MyCompanyInformation",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "MyCompanyInformation",
                keyColumn: "Address",
                keyValue: null,
                column: "Address",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Address",
                    table: "MyCompanyInformation",
                    type: "varchar(255)",
                    maxLength: 255,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(255)",
                    oldMaxLength: 255,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "LevertijdModel",
                keyColumn: "Levertijd",
                keyValue: null,
                column: "Levertijd",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Levertijd",
                    table: "LevertijdModel",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Levering",
                keyColumn: "Levering",
                keyValue: null,
                column: "Levering",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Levering",
                    table: "Levering",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Leverancier",
                keyColumn: "Woonplaats",
                keyValue: null,
                column: "Woonplaats",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Woonplaats",
                    table: "Leverancier",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Leverancier",
                keyColumn: "Telefoon",
                keyValue: null,
                column: "Telefoon",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Telefoon",
                    table: "Leverancier",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Leverancier",
                keyColumn: "Postcode",
                keyValue: null,
                column: "Postcode",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Postcode",
                    table: "Leverancier",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Leverancier",
                keyColumn: "Notities",
                keyValue: null,
                column: "Notities",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Notities",
                    table: "Leverancier",
                    type: "longtext",
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "longtext",
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Leverancier",
                keyColumn: "Naam",
                keyValue: null,
                column: "Naam",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Naam",
                    table: "Leverancier",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Leverancier",
                keyColumn: "Fax",
                keyValue: null,
                column: "Fax",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Fax",
                    table: "Leverancier",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Leverancier",
                keyColumn: "EmailAdres",
                keyValue: null,
                column: "EmailAdres",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "EmailAdres",
                    table: "Leverancier",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Leverancier",
                keyColumn: "Contactpersoon",
                keyValue: null,
                column: "Contactpersoon",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Contactpersoon",
                    table: "Leverancier",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Leverancier",
                keyColumn: "Adres",
                keyValue: null,
                column: "Adres",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Adres",
                    table: "Leverancier",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Klant",
                keyColumn: "Woonplaats",
                keyValue: null,
                column: "Woonplaats",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Woonplaats",
                    table: "Klant",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Klant",
                keyColumn: "Telefoon",
                keyValue: null,
                column: "Telefoon",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Telefoon",
                    table: "Klant",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Klant",
                keyColumn: "Postcode",
                keyValue: null,
                column: "Postcode",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Postcode",
                    table: "Klant",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Klant",
                keyColumn: "NotitiesContactpersoon",
                keyValue: null,
                column: "NotitiesContactpersoon",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "NotitiesContactpersoon",
                    table: "Klant",
                    type: "longtext",
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "longtext",
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Klant",
                keyColumn: "Notities",
                keyValue: null,
                column: "Notities",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Notities",
                    table: "Klant",
                    type: "longtext",
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "longtext",
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Klant",
                keyColumn: "Naam",
                keyValue: null,
                column: "Naam",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Naam",
                    table: "Klant",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Klant",
                keyColumn: "GevondenIn",
                keyValue: null,
                column: "GevondenIn",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "GevondenIn",
                    table: "Klant",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Klant",
                keyColumn: "Geblokkeerd",
                keyValue: null,
                column: "Geblokkeerd",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Geblokkeerd",
                    table: "Klant",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Klant",
                keyColumn: "Fax",
                keyValue: null,
                column: "Fax",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Fax",
                    table: "Klant",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Klant",
                keyColumn: "FactuurWoonplaats",
                keyValue: null,
                column: "FactuurWoonplaats",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "FactuurWoonplaats",
                    table: "Klant",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Klant",
                keyColumn: "FactuurPostcode",
                keyValue: null,
                column: "FactuurPostcode",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "FactuurPostcode",
                    table: "Klant",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Klant",
                keyColumn: "FactuurNaam",
                keyValue: null,
                column: "FactuurNaam",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "FactuurNaam",
                    table: "Klant",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Klant",
                keyColumn: "FactuurEmail",
                keyValue: null,
                column: "FactuurEmail",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "FactuurEmail",
                    table: "Klant",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Klant",
                keyColumn: "FactuurContactpersoon",
                keyValue: null,
                column: "FactuurContactpersoon",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "FactuurContactpersoon",
                    table: "Klant",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Klant",
                keyColumn: "FactuurAdres",
                keyValue: null,
                column: "FactuurAdres",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "FactuurAdres",
                    table: "Klant",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Klant",
                keyColumn: "EmailAdres",
                keyValue: null,
                column: "EmailAdres",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "EmailAdres",
                    table: "Klant",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<int>(
                name: "Debiteurnummer",
                table: "Klant",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true
            );

            migrationBuilder.UpdateData(
                table: "Klant",
                keyColumn: "Contactpersoon",
                keyValue: null,
                column: "Contactpersoon",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Contactpersoon",
                    table: "Klant",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Klant",
                keyColumn: "BTWnummer",
                keyValue: null,
                column: "BTWnummer",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "BTWnummer",
                    table: "Klant",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Klant",
                keyColumn: "Adres",
                keyValue: null,
                column: "Adres",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Adres",
                    table: "Klant",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<int>(
                name: "Sorteervolgorde",
                table: "HuurcontractRegels",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<double>(
                name: "Prijs",
                table: "HuurcontractRegels",
                type: "double",
                nullable: false,
                defaultValue: 0.0,
                oldClrType: typeof(double),
                oldType: "double",
                oldNullable: true
            );

            migrationBuilder.UpdateData(
                table: "HuurcontractRegels",
                keyColumn: "Omschrijving",
                keyValue: null,
                column: "Omschrijving",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Omschrijving",
                    table: "HuurcontractRegels",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "HuurcontractRegels",
                keyColumn: "Notities",
                keyValue: null,
                column: "Notities",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Notities",
                    table: "HuurcontractRegels",
                    type: "longtext",
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "longtext",
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<int>(
                name: "HuurcontractId",
                table: "HuurcontractRegels",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<int>(
                name: "Hoeveelheid",
                table: "HuurcontractRegels",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true
            );

            migrationBuilder.UpdateData(
                table: "HuurcontractRegels",
                keyColumn: "Artikelnummer",
                keyValue: null,
                column: "Artikelnummer",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Artikelnummer",
                    table: "HuurcontractRegels",
                    type: "varchar(20)",
                    maxLength: 20,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(20)",
                    oldMaxLength: 20,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<int>(
                name: "WerknemerId",
                table: "Huurcontract",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<DateTime>(
                name: "Orderdatum",
                table: "Huurcontract",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldNullable: true
            );

            migrationBuilder.UpdateData(
                table: "Huurcontract",
                keyColumn: "OfferteInfo",
                keyValue: null,
                column: "OfferteInfo",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "OfferteInfo",
                    table: "Huurcontract",
                    type: "longtext",
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "longtext",
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Huurcontract",
                keyColumn: "Notities",
                keyValue: null,
                column: "Notities",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Notities",
                    table: "Huurcontract",
                    type: "longtext",
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "longtext",
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<int>(
                name: "KlantId",
                table: "Huurcontract",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<DateTime>(
                name: "HurenVanaf",
                table: "Huurcontract",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<DateTime>(
                name: "HurenTot",
                table: "Huurcontract",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<bool>(
                name: "Geprint",
                table: "Huurcontract",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "TINYINT(1)",
                oldNullable: true
            );

            migrationBuilder.UpdateData(
                table: "Huurcontract",
                keyColumn: "Gefactureerd",
                keyValue: null,
                column: "Gefactureerd",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Gefactureerd",
                    table: "Huurcontract",
                    type: "varchar(15)",
                    maxLength: 15,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(15)",
                    oldMaxLength: 15,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Huurcontract",
                keyColumn: "EmailAdres",
                keyValue: null,
                column: "EmailAdres",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "EmailAdres",
                    table: "Huurcontract",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Huurcontract",
                keyColumn: "ContactPersoon",
                keyValue: null,
                column: "ContactPersoon",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "ContactPersoon",
                    table: "Huurcontract",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Huurcontract",
                keyColumn: "Bijzonderheden",
                keyValue: null,
                column: "Bijzonderheden",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Bijzonderheden",
                    table: "Huurcontract",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Huurcontract",
                keyColumn: "Betaling",
                keyValue: null,
                column: "Betaling",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Betaling",
                    table: "Huurcontract",
                    type: "varchar(255)",
                    maxLength: 255,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(255)",
                    oldMaxLength: 255,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<double>(
                name: "BTW",
                table: "Huurcontract",
                type: "double",
                nullable: false,
                defaultValue: 0.0,
                oldClrType: typeof(double),
                oldType: "double",
                oldNullable: true
            );

            migrationBuilder.UpdateData(
                table: "Huurcontract",
                keyColumn: "AfleverWoonplaats",
                keyValue: null,
                column: "AfleverWoonplaats",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "AfleverWoonplaats",
                    table: "Huurcontract",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Huurcontract",
                keyColumn: "AfleverTelefoon",
                keyValue: null,
                column: "AfleverTelefoon",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "AfleverTelefoon",
                    table: "Huurcontract",
                    type: "varchar(15)",
                    maxLength: 15,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(15)",
                    oldMaxLength: 15,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Huurcontract",
                keyColumn: "AfleverNaam",
                keyValue: null,
                column: "AfleverNaam",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "AfleverNaam",
                    table: "Huurcontract",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Huurcontract",
                keyColumn: "AfleverContactpersoon",
                keyValue: null,
                column: "AfleverContactpersoon",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "AfleverContactpersoon",
                    table: "Huurcontract",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Huurcontract",
                keyColumn: "AfleverAdres",
                keyValue: null,
                column: "AfleverAdres",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "AfleverAdres",
                    table: "Huurcontract",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Huurcontract",
                keyColumn: "Afgeleverd",
                keyValue: null,
                column: "Afgeleverd",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Afgeleverd",
                    table: "Huurcontract",
                    type: "varchar(255)",
                    maxLength: 255,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(255)",
                    oldMaxLength: 255,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Huurcontract",
                keyColumn: "Acceptatie",
                keyValue: null,
                column: "Acceptatie",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Acceptatie",
                    table: "Huurcontract",
                    type: "varchar(255)",
                    maxLength: 255,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(255)",
                    oldMaxLength: 255,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "KlantModelKlantId",
                table: "Huurcontract",
                type: "int",
                nullable: true
            );

            migrationBuilder.AddColumn<int>(
                name: "WerknemersModelWerknemerId",
                table: "Huurcontract",
                type: "int",
                nullable: true
            );

            migrationBuilder.UpdateData(
                table: "HerinneringText",
                keyColumn: "HerinneringTextBrief",
                keyValue: null,
                column: "HerinneringTextBrief",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "HerinneringTextBrief",
                    table: "HerinneringText",
                    type: "TEXT",
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "TEXT",
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "HerinneringText",
                keyColumn: "HerinneringText",
                keyValue: null,
                column: "HerinneringText",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "HerinneringText",
                    table: "HerinneringText",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<decimal>(
                name: "OpenstaandBedrag",
                table: "HerinneringFactuur",
                type: "decimal(65,30)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<decimal>(
                name: "FactuurBedrag",
                table: "HerinneringFactuur",
                type: "decimal(65,30)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<int>(
                name: "WerknemerId",
                table: "Herinnering",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true
            );

            migrationBuilder.UpdateData(
                table: "Herinnering",
                keyColumn: "Onderwerp",
                keyValue: null,
                column: "Onderwerp",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Onderwerp",
                    table: "Herinnering",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<int>(
                name: "KlantId",
                table: "Herinnering",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<DateTime>(
                name: "Herinneringdatum",
                table: "Herinnering",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldNullable: true
            );

            migrationBuilder.UpdateData(
                table: "Herinnering",
                keyColumn: "HerinneringText",
                keyValue: null,
                column: "HerinneringText",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "HerinneringText",
                    table: "Herinnering",
                    type: "longtext",
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "longtext",
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Herinnering",
                keyColumn: "FactuurWoonplaats",
                keyValue: null,
                column: "FactuurWoonplaats",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "FactuurWoonplaats",
                    table: "Herinnering",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Herinnering",
                keyColumn: "FactuurPostcode",
                keyValue: null,
                column: "FactuurPostcode",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "FactuurPostcode",
                    table: "Herinnering",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Herinnering",
                keyColumn: "FactuurNaam",
                keyValue: null,
                column: "FactuurNaam",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "FactuurNaam",
                    table: "Herinnering",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Herinnering",
                keyColumn: "FactuurAdres",
                keyValue: null,
                column: "FactuurAdres",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "FactuurAdres",
                    table: "Herinnering",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Herinnering",
                keyColumn: "EmailAdres",
                keyValue: null,
                column: "EmailAdres",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "EmailAdres",
                    table: "Herinnering",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Herinnering",
                keyColumn: "BriefTerAttentieVan",
                keyValue: null,
                column: "BriefTerAttentieVan",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "BriefTerAttentieVan",
                    table: "Herinnering",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "KlantModelKlantId",
                table: "Herinnering",
                type: "int",
                nullable: true
            );

            migrationBuilder.AddColumn<int>(
                name: "WerknemersModelWerknemerId",
                table: "Herinnering",
                type: "int",
                nullable: true
            );

            migrationBuilder.UpdateData(
                table: "FactuurText",
                keyColumn: "FactuurText",
                keyValue: null,
                column: "FactuurText",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "FactuurText",
                    table: "FactuurText",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(255)",
                    oldMaxLength: 255,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<int>(
                name: "Sorteervolgorde",
                table: "FactuurRegels",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<double>(
                name: "Prijs",
                table: "FactuurRegels",
                type: "double",
                nullable: false,
                defaultValue: 0.0,
                oldClrType: typeof(double),
                oldType: "double",
                oldNullable: true
            );

            migrationBuilder.UpdateData(
                table: "FactuurRegels",
                keyColumn: "Omschrijving",
                keyValue: null,
                column: "Omschrijving",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Omschrijving",
                    table: "FactuurRegels",
                    type: "varchar(70)",
                    maxLength: 70,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(70)",
                    oldMaxLength: 70,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<int>(
                name: "Hoeveelheid",
                table: "FactuurRegels",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<int>(
                name: "FactuurId",
                table: "FactuurRegels",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true
            );

            migrationBuilder.UpdateData(
                table: "FactuurRegels",
                keyColumn: "Artikelnummer",
                keyValue: null,
                column: "Artikelnummer",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Artikelnummer",
                    table: "FactuurRegels",
                    type: "varchar(20)",
                    maxLength: 20,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(20)",
                    oldMaxLength: 20,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<bool>(
                name: "Verstuurd",
                table: "Factuur",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "TINYINT(1)",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<int>(
                name: "Order",
                table: "Factuur",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<decimal>(
                name: "OpenstaandBedrag",
                table: "Factuur",
                type: "decimal(65,30)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<int>(
                name: "KlantId",
                table: "Factuur",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<int>(
                name: "Huurcontract",
                table: "Factuur",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<bool>(
                name: "Geprint",
                table: "Factuur",
                type: "tinyint(1)",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "TINYINT(1)"
            );

            migrationBuilder.AlterColumn<int>(
                name: "Factuurnummer",
                table: "Factuur",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true
            );

            migrationBuilder.UpdateData(
                table: "Factuur",
                keyColumn: "FactuurText",
                keyValue: null,
                column: "FactuurText",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "FactuurText",
                    table: "Factuur",
                    type: "longtext",
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "longtext",
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Factuur",
                keyColumn: "FactuurReferentie",
                keyValue: null,
                column: "FactuurReferentie",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "FactuurReferentie",
                    table: "Factuur",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Factuur",
                keyColumn: "FactuurPostcode",
                keyValue: null,
                column: "FactuurPostcode",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "FactuurPostcode",
                    table: "Factuur",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Factuur",
                keyColumn: "FactuurNaam",
                keyValue: null,
                column: "FactuurNaam",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "FactuurNaam",
                    table: "Factuur",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Factuur",
                keyColumn: "FactuurContactpersoon",
                keyValue: null,
                column: "FactuurContactpersoon",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "FactuurContactpersoon",
                    table: "Factuur",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Factuur",
                keyColumn: "EmailAdres",
                keyValue: null,
                column: "EmailAdres",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "EmailAdres",
                    table: "Factuur",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<bool>(
                name: "DigitaalGeprint",
                table: "Factuur",
                type: "tinyint(1)",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "TINYINT(1)"
            );

            migrationBuilder.UpdateData(
                table: "Factuur",
                keyColumn: "Contactpersoon",
                keyValue: null,
                column: "Contactpersoon",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Contactpersoon",
                    table: "Factuur",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<bool>(
                name: "Betaald",
                table: "Factuur",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "TINYINT(1)",
                oldNullable: true
            );

            migrationBuilder.UpdateData(
                table: "Factuur",
                keyColumn: "BTWnummer",
                keyValue: null,
                column: "BTWnummer",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "BTWnummer",
                    table: "Factuur",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "KlantModelKlantId",
                table: "Factuur",
                type: "int",
                nullable: true
            );

            migrationBuilder.UpdateData(
                table: "Druktype",
                keyColumn: "TypeCode",
                keyValue: null,
                column: "TypeCode",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "TypeCode",
                    table: "Druktype",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Druktype",
                keyColumn: "Type",
                keyValue: null,
                column: "Type",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Type",
                    table: "Druktype",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<decimal>(
                name: "Marge",
                table: "Druktype",
                type: "decimal(65,30)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<int>(
                name: "LeverancierId",
                table: "Druktype",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<decimal>(
                name: "Korting",
                table: "Druktype",
                type: "decimal(65,30)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)",
                oldNullable: true
            );

            migrationBuilder.UpdateData(
                table: "Betalingsvorm",
                keyColumn: "Betalingsvorm",
                keyValue: null,
                column: "Betalingsvorm",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Betalingsvorm",
                    table: "Betalingsvorm",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(255)",
                    oldMaxLength: 255,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Beeldmateriaal",
                keyColumn: "Beeldmateriaal",
                keyValue: null,
                column: "Beeldmateriaal",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Beeldmateriaal",
                    table: "Beeldmateriaal",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<int>(
                name: "Sorteervolgorde",
                table: "Artikelsubgroep",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true
            );

            migrationBuilder.UpdateData(
                table: "Artikelsubgroep",
                keyColumn: "Omschrijving",
                keyValue: null,
                column: "Omschrijving",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Omschrijving",
                    table: "Artikelsubgroep",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Artikelgroep",
                keyColumn: "Omschrijving",
                keyValue: null,
                column: "Omschrijving",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Omschrijving",
                    table: "Artikelgroep",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<bool>(
                name: "Admin",
                table: "WerknemersModel",
                type: "tinyint(1)",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "TINYINT(1)"
            );

            migrationBuilder.AddColumn<int>(
                name: "KlantModelKlantId",
                table: "PrijsopgaveVlaggenEnMastenModel",
                type: "int",
                nullable: true
            );

            migrationBuilder.AddColumn<int>(
                name: "WerknemersModelWerknemerId",
                table: "PrijsopgaveVlaggenEnMastenModel",
                type: "int",
                nullable: true
            );

            migrationBuilder.UpdateData(
                table: "PrijsopgaveBedrukteVlaggenModel",
                keyColumn: "Notities",
                keyValue: null,
                column: "Notities",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Notities",
                    table: "PrijsopgaveBedrukteVlaggenModel",
                    type: "longtext",
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "longtext",
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "PrijsopgaveBedrukteVlaggenModel",
                keyColumn: "Bijzonderheden",
                keyValue: null,
                column: "Bijzonderheden",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Bijzonderheden",
                    table: "PrijsopgaveBedrukteVlaggenModel",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "KlantModelKlantId",
                table: "PrijsopgaveBedrukteVlaggenModel",
                type: "int",
                nullable: true
            );

            migrationBuilder.AddColumn<int>(
                name: "WerknemersModelWerknemerId",
                table: "PrijsopgaveBedrukteVlaggenModel",
                type: "int",
                nullable: true
            );

            migrationBuilder.UpdateData(
                table: "ArtikelModel",
                keyColumn: "VoorraadArtikel",
                keyValue: null,
                column: "VoorraadArtikel",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "VoorraadArtikel",
                    table: "ArtikelModel",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "ArtikelModel",
                keyColumn: "Verzendkosten",
                keyValue: null,
                column: "Verzendkosten",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Verzendkosten",
                    table: "ArtikelModel",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<decimal>(
                name: "Prijs",
                table: "ArtikelModel",
                type: "decimal(65,30)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)",
                oldNullable: true
            );

            migrationBuilder.UpdateData(
                table: "ArtikelModel",
                keyColumn: "OmschrijvingVoorKoppeling",
                keyValue: null,
                column: "OmschrijvingVoorKoppeling",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "OmschrijvingVoorKoppeling",
                    table: "ArtikelModel",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "ArtikelModel",
                keyColumn: "OmschrijvingLang",
                keyValue: null,
                column: "OmschrijvingLang",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "OmschrijvingLang",
                    table: "ArtikelModel",
                    type: "varchar(255)",
                    maxLength: 255,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(255)",
                    oldMaxLength: 255,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "ArtikelModel",
                keyColumn: "Omschrijving",
                keyValue: null,
                column: "Omschrijving",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Omschrijving",
                    table: "ArtikelModel",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<int>(
                name: "MastId",
                table: "ArtikelModel",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<decimal>(
                name: "Inkoopprijs",
                table: "ArtikelModel",
                type: "decimal(65,30)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<int>(
                name: "FormaatId",
                table: "ArtikelModel",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<DateTime>(
                name: "DatumWijziging",
                table: "ArtikelModel",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<int>(
                name: "ArtikelSubgroep",
                table: "ArtikelModel",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<int>(
                name: "ArtikelGroep",
                table: "ArtikelModel",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true
            );

            migrationBuilder.UpdateData(
                table: "ArtikelModel",
                keyColumn: "Afbeelding",
                keyValue: null,
                column: "Afbeelding",
                value: ""
            );

            migrationBuilder
                .AlterColumn<string>(
                    name: "Afbeelding",
                    table: "ArtikelModel",
                    type: "varchar(50)",
                    maxLength: 50,
                    nullable: false,
                    oldClrType: typeof(string),
                    oldType: "varchar(50)",
                    oldMaxLength: 50,
                    oldNullable: true
                )
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<decimal>(
                name: "Actieprijs",
                table: "ArtikelModel",
                type: "decimal(65,30)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<DateTime>(
                name: "ActieVan",
                table: "ArtikelModel",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<DateTime>(
                name: "ActieTot",
                table: "ArtikelModel",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldNullable: true
            );

            migrationBuilder.AlterColumn<int>(
                name: "Aantal",
                table: "ArtikelModel",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true
            );

            migrationBuilder.AddPrimaryKey(
                name: "PK_WerknemersModel",
                table: "WerknemersModel",
                column: "WerknemerId"
            );

            migrationBuilder.AddPrimaryKey(
                name: "PK_PrijsopgaveVlaggenEnMastenModel",
                table: "PrijsopgaveVlaggenEnMastenModel",
                column: "PrijsopgaveId"
            );

            migrationBuilder.AddPrimaryKey(
                name: "PK_PrijsopgaveBedrukteVlaggenModel",
                table: "PrijsopgaveBedrukteVlaggenModel",
                column: "PrijsopgaveId"
            );

            migrationBuilder.AddPrimaryKey(
                name: "PK_ArtikelModel",
                table: "ArtikelModel",
                columns: new[] { "ArtikelId", "Artikelnummer" }
            );

            migrationBuilder.CreateIndex(
                name: "IX_PrijsopgaveVlaggenEnMastenRegels_PrijsopgaveVlaggenEnMastenM~",
                table: "PrijsopgaveVlaggenEnMastenRegels",
                column: "PrijsopgaveVlaggenEnMastenModelPrijsopgaveId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_PrijsopgaveBedrukteVlaggenRegels_PrijsopgaveBedrukteVlaggenM~",
                table: "PrijsopgaveBedrukteVlaggenRegels",
                column: "PrijsopgaveBedrukteVlaggenModelPrijsopgaveId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_OrderVlaggenEnMastenRegels_OrderVlaggenEnMastenModelOrderId",
                table: "OrderVlaggenEnMastenRegels",
                column: "OrderVlaggenEnMastenModelOrderId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_OrderVlaggenEnMasten_KlantModelKlantId",
                table: "OrderVlaggenEnMasten",
                column: "KlantModelKlantId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_OrderVlaggenEnMasten_WerknemersModelWerknemerId",
                table: "OrderVlaggenEnMasten",
                column: "WerknemersModelWerknemerId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_OrderBedrukteVlaggenRegels_OrderBedrukteVlaggenModelOrderId",
                table: "OrderBedrukteVlaggenRegels",
                column: "OrderBedrukteVlaggenModelOrderId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_OrderBedrukteVlaggen_KlantModelKlantId",
                table: "OrderBedrukteVlaggen",
                column: "KlantModelKlantId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_OrderBedrukteVlaggen_WerknemersModelWerknemerId",
                table: "OrderBedrukteVlaggen",
                column: "WerknemersModelWerknemerId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Huurcontract_KlantModelKlantId",
                table: "Huurcontract",
                column: "KlantModelKlantId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Huurcontract_WerknemersModelWerknemerId",
                table: "Huurcontract",
                column: "WerknemersModelWerknemerId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Herinnering_KlantModelKlantId",
                table: "Herinnering",
                column: "KlantModelKlantId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Herinnering_WerknemersModelWerknemerId",
                table: "Herinnering",
                column: "WerknemersModelWerknemerId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Factuur_KlantModelKlantId",
                table: "Factuur",
                column: "KlantModelKlantId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_PrijsopgaveVlaggenEnMastenModel_KlantModelKlantId",
                table: "PrijsopgaveVlaggenEnMastenModel",
                column: "KlantModelKlantId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_PrijsopgaveVlaggenEnMastenModel_WerknemersModelWerknemerId",
                table: "PrijsopgaveVlaggenEnMastenModel",
                column: "WerknemersModelWerknemerId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_PrijsopgaveBedrukteVlaggenModel_KlantModelKlantId",
                table: "PrijsopgaveBedrukteVlaggenModel",
                column: "KlantModelKlantId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_PrijsopgaveBedrukteVlaggenModel_WerknemersModelWerknemerId",
                table: "PrijsopgaveBedrukteVlaggenModel",
                column: "WerknemersModelWerknemerId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_ArtikelModel_Artikelgroep_ArtikelgroepModelArtikelGroepId",
                table: "ArtikelModel",
                column: "ArtikelgroepModelArtikelGroepId",
                principalTable: "Artikelgroep",
                principalColumn: "ArtikelGroepId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_ArtikelModel_Artikelsubgroep_ArtikelsubgroepModelArtikelsubg~",
                table: "ArtikelModel",
                column: "ArtikelsubgroepModelArtikelsubgroepId",
                principalTable: "Artikelsubgroep",
                principalColumn: "ArtikelsubgroepId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Factuur_Klant_KlantModelKlantId",
                table: "Factuur",
                column: "KlantModelKlantId",
                principalTable: "Klant",
                principalColumn: "KlantId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Herinnering_Klant_KlantModelKlantId",
                table: "Herinnering",
                column: "KlantModelKlantId",
                principalTable: "Klant",
                principalColumn: "KlantId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Herinnering_WerknemersModel_WerknemersModelWerknemerId",
                table: "Herinnering",
                column: "WerknemersModelWerknemerId",
                principalTable: "WerknemersModel",
                principalColumn: "WerknemerId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Huurcontract_Klant_KlantModelKlantId",
                table: "Huurcontract",
                column: "KlantModelKlantId",
                principalTable: "Klant",
                principalColumn: "KlantId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_Huurcontract_WerknemersModel_WerknemersModelWerknemerId",
                table: "Huurcontract",
                column: "WerknemersModelWerknemerId",
                principalTable: "WerknemersModel",
                principalColumn: "WerknemerId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_OrderBedrukteVlaggen_Klant_KlantModelKlantId",
                table: "OrderBedrukteVlaggen",
                column: "KlantModelKlantId",
                principalTable: "Klant",
                principalColumn: "KlantId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_OrderBedrukteVlaggen_WerknemersModel_WerknemersModelWerkneme~",
                table: "OrderBedrukteVlaggen",
                column: "WerknemersModelWerknemerId",
                principalTable: "WerknemersModel",
                principalColumn: "WerknemerId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_OrderBedrukteVlaggenRegels_OrderBedrukteVlaggen_OrderBedrukt~",
                table: "OrderBedrukteVlaggenRegels",
                column: "OrderBedrukteVlaggenModelOrderId",
                principalTable: "OrderBedrukteVlaggen",
                principalColumn: "OrderId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_OrderVlaggenEnMasten_Klant_KlantModelKlantId",
                table: "OrderVlaggenEnMasten",
                column: "KlantModelKlantId",
                principalTable: "Klant",
                principalColumn: "KlantId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_OrderVlaggenEnMasten_WerknemersModel_WerknemersModelWerkneme~",
                table: "OrderVlaggenEnMasten",
                column: "WerknemersModelWerknemerId",
                principalTable: "WerknemersModel",
                principalColumn: "WerknemerId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_OrderVlaggenEnMastenRegels_OrderVlaggenEnMasten_OrderVlaggen~",
                table: "OrderVlaggenEnMastenRegels",
                column: "OrderVlaggenEnMastenModelOrderId",
                principalTable: "OrderVlaggenEnMasten",
                principalColumn: "OrderId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_PrijsopgaveBedrukteVlaggenModel_Klant_KlantModelKlantId",
                table: "PrijsopgaveBedrukteVlaggenModel",
                column: "KlantModelKlantId",
                principalTable: "Klant",
                principalColumn: "KlantId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_PrijsopgaveBedrukteVlaggenModel_WerknemersModel_WerknemersMo~",
                table: "PrijsopgaveBedrukteVlaggenModel",
                column: "WerknemersModelWerknemerId",
                principalTable: "WerknemersModel",
                principalColumn: "WerknemerId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_PrijsopgaveBedrukteVlaggenRegels_PrijsopgaveBedrukteVlaggenM~",
                table: "PrijsopgaveBedrukteVlaggenRegels",
                column: "PrijsopgaveBedrukteVlaggenModelPrijsopgaveId",
                principalTable: "PrijsopgaveBedrukteVlaggenModel",
                principalColumn: "PrijsopgaveId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_PrijsopgaveVlaggenEnMastenModel_Klant_KlantModelKlantId",
                table: "PrijsopgaveVlaggenEnMastenModel",
                column: "KlantModelKlantId",
                principalTable: "Klant",
                principalColumn: "KlantId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_PrijsopgaveVlaggenEnMastenModel_WerknemersModel_WerknemersMo~",
                table: "PrijsopgaveVlaggenEnMastenModel",
                column: "WerknemersModelWerknemerId",
                principalTable: "WerknemersModel",
                principalColumn: "WerknemerId"
            );

            migrationBuilder.AddForeignKey(
                name: "FK_PrijsopgaveVlaggenEnMastenRegels_PrijsopgaveVlaggenEnMastenM~",
                table: "PrijsopgaveVlaggenEnMastenRegels",
                column: "PrijsopgaveVlaggenEnMastenModelPrijsopgaveId",
                principalTable: "PrijsopgaveVlaggenEnMastenModel",
                principalColumn: "PrijsopgaveId"
            );
        }
    }
}
