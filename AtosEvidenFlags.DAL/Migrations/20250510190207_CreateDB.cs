using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AtosEvidenFlags.DAL.Migrations
{
    /// <inheritdoc />
    public partial class CreateDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Artikelgroep",
                columns: table => new
                {
                    ArtikelGroepId = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Omschrijving = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Artikelgroep", x => x.ArtikelGroepId);
                }
            );

            migrationBuilder.CreateTable(
                name: "Artikelsubgroep",
                columns: table => new
                {
                    ArtikelsubgroepId = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Omschrijving = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Sorteervolgorde = table.Column<int>(type: "int", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Artikelsubgroep", x => x.ArtikelsubgroepId);
                }
            );

            migrationBuilder.CreateTable(
                name: "Beeldmateriaal",
                columns: table => new
                {
                    BeeldmateriaalId = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Beeldmateriaal = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Beeldmateriaal", x => x.BeeldmateriaalId);
                }
            );

            migrationBuilder.CreateTable(
                name: "Betalingsvorm",
                columns: table => new
                {
                    BetalingsvormId = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Betalingsvorm = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Betalingsvorm", x => x.BetalingsvormId);
                }
            );

            migrationBuilder.CreateTable(
                name: "Druktype",
                columns: table => new
                {
                    TypeId = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    TypeCode = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Marge = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Korting = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LeverancierId = table.Column<int>(type: "int", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Druktype", x => x.TypeId);
                }
            );

            migrationBuilder.CreateTable(
                name: "FactuurRegels",
                columns: table => new
                {
                    FactuurregelId = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FactuurId = table.Column<int>(type: "int", nullable: false),
                    Artikelnummer = table.Column<string>(
                        type: "nvarchar(20)",
                        maxLength: 20,
                        nullable: false
                    ),
                    Hoeveelheid = table.Column<int>(type: "int", nullable: false),
                    Omschrijving = table.Column<string>(
                        type: "nvarchar(70)",
                        maxLength: 70,
                        nullable: false
                    ),
                    Prijs = table.Column<double>(type: "float", nullable: false),
                    Sorteervolgorde = table.Column<int>(type: "int", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FactuurRegels", x => x.FactuurregelId);
                }
            );

            migrationBuilder.CreateTable(
                name: "FactuurText",
                columns: table => new
                {
                    FactuurTextId = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FactuurText = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FactuurText", x => x.FactuurTextId);
                }
            );

            migrationBuilder.CreateTable(
                name: "HerinneringText",
                columns: table => new
                {
                    HerinneringTextId = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HerinneringText = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    HerinneringTextBrief = table.Column<string>(type: "TEXT", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HerinneringText", x => x.HerinneringTextId);
                }
            );

            migrationBuilder.CreateTable(
                name: "HuurcontractRegels",
                columns: table => new
                {
                    HuurcontractRegelId = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HuurcontractId = table.Column<int>(type: "int", nullable: false),
                    Artikelnummer = table.Column<string>(
                        type: "nvarchar(20)",
                        maxLength: 20,
                        nullable: false
                    ),
                    Omschrijving = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Hoeveelheid = table.Column<int>(type: "int", nullable: false),
                    Prijs = table.Column<double>(type: "float", nullable: false),
                    Notities = table.Column<string>(type: "TEXT", nullable: false),
                    Sorteervolgorde = table.Column<int>(type: "int", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HuurcontractRegels", x => x.HuurcontractRegelId);
                }
            );

            migrationBuilder.CreateTable(
                name: "Klant",
                columns: table => new
                {
                    KlantId = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naam = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Adres = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Woonplaats = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Postcode = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Telefoon = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Fax = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    EmailAdres = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Contactpersoon = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    BTWnummer = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Notities = table.Column<string>(type: "TEXT", nullable: false),
                    Debiteurnummer = table.Column<int>(type: "int", nullable: false),
                    FactuurNaam = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    FactuurAdres = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    FactuurWoonplaats = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    FactuurPostcode = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    FactuurContactpersoon = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    NotitiesContactpersoon = table.Column<string>(type: "TEXT", nullable: false),
                    GevondenIn = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    FactuurEmail = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Geblokkeerd = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Klant", x => x.KlantId);
                }
            );

            migrationBuilder.CreateTable(
                name: "Leverancier",
                columns: table => new
                {
                    LeverancierId = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naam = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Adres = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Woonplaats = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Postcode = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Telefoon = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Fax = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    EmailAdres = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Contactpersoon = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Notities = table.Column<string>(type: "TEXT", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Leverancier", x => x.LeverancierId);
                }
            );

            migrationBuilder.CreateTable(
                name: "Levering",
                columns: table => new
                {
                    LeveringId = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Levering = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Levering", x => x.LeveringId);
                }
            );

            migrationBuilder.CreateTable(
                name: "LevertijdModel",
                columns: table => new
                {
                    LevertijdId = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Levertijd = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LevertijdModel", x => x.LevertijdId);
                }
            );

            migrationBuilder.CreateTable(
                name: "MyCompanyInformation",
                columns: table => new
                {
                    SetupId = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SalesTaxRate = table.Column<double>(type: "float", nullable: false),
                    CompanyName = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Address = table.Column<string>(
                        type: "nvarchar(255)",
                        maxLength: 255,
                        nullable: false
                    ),
                    City = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    StateOrProvince = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    PostalCode = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Country = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    PhoneNumber = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    FaxNumber = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    EmailAdres = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    DefaultInvoiceDescription = table.Column<string>(type: "TEXT", nullable: false),
                    Factuurnummer = table.Column<int>(type: "int", nullable: false),
                    KassaBonnummer = table.Column<int>(type: "int", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MyCompanyInformation", x => x.SetupId);
                }
            );

            migrationBuilder.CreateTable(
                name: "OrderBetaling",
                columns: table => new
                {
                    BetalingId = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Betaling = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderBetaling", x => x.BetalingId);
                }
            );

            migrationBuilder.CreateTable(
                name: "Vlagformaat",
                columns: table => new
                {
                    FormaatId = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Formaat = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vlagformaat", x => x.FormaatId);
                }
            );

            migrationBuilder.CreateTable(
                name: "WerknemersModel",
                columns: table => new
                {
                    WerknemerId = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Werknemer = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Ondergetekende = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Password = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: false
                    ),
                    Admin = table.Column<bool>(type: "bit", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WerknemersModel", x => x.WerknemerId);
                }
            );

            migrationBuilder.CreateTable(
                name: "ArtikelModel",
                columns: table => new
                {
                    ArtikelId = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Artikelnummer = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    ArtikelGroep = table.Column<int>(type: "int", nullable: false),
                    ArtikelSubgroep = table.Column<int>(type: "int", nullable: false),
                    Omschrijving = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    OmschrijvingLang = table.Column<string>(
                        type: "nvarchar(255)",
                        maxLength: 255,
                        nullable: false
                    ),
                    OmschrijvingVoorKoppeling = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    FormaatId = table.Column<int>(type: "int", nullable: false),
                    MastId = table.Column<int>(type: "int", nullable: false),
                    Prijs = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Actieprijs = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Inkoopprijs = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    VoorraadArtikel = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Afbeelding = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Aantal = table.Column<int>(type: "int", nullable: false),
                    ActieVan = table.Column<DateTime>(type: "DATETIME", nullable: false),
                    ActieTot = table.Column<DateTime>(type: "DATETIME", nullable: false),
                    Verzendkosten = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    DatumWijziging = table.Column<DateTime>(type: "DATETIME", nullable: false),
                    ArtikelgroepModelArtikelGroepId = table.Column<int>(
                        type: "int",
                        nullable: true
                    ),
                    ArtikelsubgroepModelArtikelsubgroepId = table.Column<int>(
                        type: "int",
                        nullable: true
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArtikelModel", x => new { x.ArtikelId, x.Artikelnummer });
                    table.ForeignKey(
                        name: "FK_ArtikelModel_Artikelgroep_ArtikelgroepModelArtikelGroepId",
                        column: x => x.ArtikelgroepModelArtikelGroepId,
                        principalTable: "Artikelgroep",
                        principalColumn: "ArtikelGroepId"
                    );
                    table.ForeignKey(
                        name: "FK_ArtikelModel_Artikelsubgroep_ArtikelsubgroepModelArtikelsubgroepId",
                        column: x => x.ArtikelsubgroepModelArtikelsubgroepId,
                        principalTable: "Artikelsubgroep",
                        principalColumn: "ArtikelsubgroepId"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "Factuur",
                columns: table => new
                {
                    FactuurId = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Factuurnummer = table.Column<int>(type: "int", nullable: false),
                    Order = table.Column<int>(type: "int", nullable: false),
                    Huurcontract = table.Column<int>(type: "int", nullable: false),
                    KlantId = table.Column<int>(type: "int", nullable: false),
                    Factuurdatum = table.Column<DateTime>(type: "DATETIME", nullable: false),
                    Vervaldatum = table.Column<DateTime>(type: "DATETIME", nullable: false),
                    Betaling = table.Column<string>(
                        type: "nvarchar(255)",
                        maxLength: 255,
                        nullable: false
                    ),
                    BTW = table.Column<double>(type: "float", nullable: false),
                    Geprint = table.Column<bool>(type: "bit", nullable: false),
                    DigitaalGeprint = table.Column<bool>(type: "bit", nullable: false),
                    FactuurAdres = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    FactuurWoonplaats = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    FactuurPostcode = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    FactuurContactpersoon = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    FactuurNaam = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    FactuurReferentie = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    FactuurText = table.Column<string>(type: "TEXT", nullable: false),
                    Betaald = table.Column<bool>(type: "bit", nullable: false),
                    OpenstaandBedrag = table.Column<decimal>(
                        type: "decimal(18,2)",
                        nullable: false
                    ),
                    EmailAdres = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Contactpersoon = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    BTWnummer = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Verstuurd = table.Column<bool>(type: "bit", nullable: false),
                    KlantModelKlantId = table.Column<int>(type: "int", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Factuur", x => x.FactuurId);
                    table.ForeignKey(
                        name: "FK_Factuur_Klant_KlantModelKlantId",
                        column: x => x.KlantModelKlantId,
                        principalTable: "Klant",
                        principalColumn: "KlantId"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "Herinnering",
                columns: table => new
                {
                    HerinneringId = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KlantId = table.Column<int>(type: "int", nullable: false),
                    BriefTerAttentieVan = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Herinneringdatum = table.Column<DateTime>(type: "DATETIME", nullable: false),
                    Onderwerp = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    HerinneringText = table.Column<string>(type: "TEXT", nullable: false),
                    WerknemerId = table.Column<int>(type: "int", nullable: false),
                    FactuurAdres = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    FactuurWoonplaats = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    FactuurPostcode = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    FactuurNaam = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    EmailAdres = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    KlantModelKlantId = table.Column<int>(type: "int", nullable: true),
                    WerknemersModelWerknemerId = table.Column<int>(type: "int", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Herinnering", x => x.HerinneringId);
                    table.ForeignKey(
                        name: "FK_Herinnering_Klant_KlantModelKlantId",
                        column: x => x.KlantModelKlantId,
                        principalTable: "Klant",
                        principalColumn: "KlantId"
                    );
                    table.ForeignKey(
                        name: "FK_Herinnering_WerknemersModel_WerknemersModelWerknemerId",
                        column: x => x.WerknemersModelWerknemerId,
                        principalTable: "WerknemersModel",
                        principalColumn: "WerknemerId"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "Huurcontract",
                columns: table => new
                {
                    HuurcontractId = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KlantId = table.Column<int>(type: "int", nullable: false),
                    HurenVanaf = table.Column<DateTime>(type: "DATETIME", nullable: false),
                    HurenTot = table.Column<DateTime>(type: "DATETIME", nullable: false),
                    Orderdatum = table.Column<DateTime>(type: "DATETIME", nullable: false),
                    Acceptatie = table.Column<string>(
                        type: "nvarchar(255)",
                        maxLength: 255,
                        nullable: false
                    ),
                    BTW = table.Column<double>(type: "float", nullable: false),
                    Betaling = table.Column<string>(
                        type: "nvarchar(255)",
                        maxLength: 255,
                        nullable: false
                    ),
                    Bijzonderheden = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Notities = table.Column<string>(type: "TEXT", nullable: false),
                    Geprint = table.Column<bool>(type: "bit", nullable: false),
                    Afgeleverd = table.Column<string>(
                        type: "nvarchar(255)",
                        maxLength: 255,
                        nullable: false
                    ),
                    Gefactureerd = table.Column<string>(
                        type: "nvarchar(15)",
                        maxLength: 15,
                        nullable: false
                    ),
                    AfleverAdres = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    AfleverWoonplaats = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    AfleverContactpersoon = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    AfleverTelefoon = table.Column<string>(
                        type: "nvarchar(15)",
                        maxLength: 15,
                        nullable: false
                    ),
                    AfleverNaam = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    OfferteInfo = table.Column<string>(type: "TEXT", nullable: false),
                    WerknemerId = table.Column<int>(type: "int", nullable: false),
                    EmailAdres = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    ContactPersoon = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    KlantModelKlantId = table.Column<int>(type: "int", nullable: true),
                    WerknemersModelWerknemerId = table.Column<int>(type: "int", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Huurcontract", x => x.HuurcontractId);
                    table.ForeignKey(
                        name: "FK_Huurcontract_Klant_KlantModelKlantId",
                        column: x => x.KlantModelKlantId,
                        principalTable: "Klant",
                        principalColumn: "KlantId"
                    );
                    table.ForeignKey(
                        name: "FK_Huurcontract_WerknemersModel_WerknemersModelWerknemerId",
                        column: x => x.WerknemersModelWerknemerId,
                        principalTable: "WerknemersModel",
                        principalColumn: "WerknemerId"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "OrderBedrukteVlaggen",
                columns: table => new
                {
                    OrderId = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ordernummer = table.Column<string>(
                        type: "nvarchar(10)",
                        maxLength: 10,
                        nullable: false
                    ),
                    Orderdatum = table.Column<DateTime>(type: "DATETIME", nullable: false),
                    Afleverdatum = table.Column<DateTime>(type: "DATETIME", nullable: false),
                    Produktiedatum = table.Column<DateTime>(type: "DATETIME", nullable: false),
                    KlantId = table.Column<int>(type: "int", nullable: false),
                    LeverancierId = table.Column<int>(type: "int", nullable: false),
                    NaamVlag = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Materiaal = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Afwerking = table.Column<string>(
                        type: "nvarchar(255)",
                        maxLength: 255,
                        nullable: false
                    ),
                    Betaling = table.Column<string>(
                        type: "nvarchar(255)",
                        maxLength: 255,
                        nullable: false
                    ),
                    Bevestiging = table.Column<string>(
                        type: "nvarchar(255)",
                        maxLength: 255,
                        nullable: false
                    ),
                    Verpakking = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Beeldmateriaal = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    PrijsopgaveId = table.Column<int>(type: "int", nullable: false),
                    HerhaalOrderId = table.Column<int>(type: "int", nullable: false),
                    Notities = table.Column<string>(type: "TEXT", nullable: false),
                    NotitiesInkoop = table.Column<string>(type: "TEXT", nullable: false),
                    Bijzonderheden = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Geprint = table.Column<bool>(type: "bit", nullable: false),
                    ProduktieKlaar = table.Column<bool>(type: "bit", nullable: false),
                    Afgeleverd = table.Column<bool>(type: "bit", nullable: false),
                    Gefactureerd = table.Column<string>(
                        type: "nvarchar(15)",
                        maxLength: 15,
                        nullable: false
                    ),
                    WerknemerId = table.Column<int>(type: "int", nullable: false),
                    LokatieVlag = table.Column<string>(
                        type: "nvarchar(255)",
                        maxLength: 255,
                        nullable: false
                    ),
                    Label = table.Column<string>(
                        type: "nvarchar(5)",
                        maxLength: 5,
                        nullable: false
                    ),
                    Levering = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Sticker = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    EmailAdres = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Contactpersoon = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    KlantModelKlantId = table.Column<int>(type: "int", nullable: true),
                    WerknemersModelWerknemerId = table.Column<int>(type: "int", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderBedrukteVlaggen", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_OrderBedrukteVlaggen_Klant_KlantModelKlantId",
                        column: x => x.KlantModelKlantId,
                        principalTable: "Klant",
                        principalColumn: "KlantId"
                    );
                    table.ForeignKey(
                        name: "FK_OrderBedrukteVlaggen_WerknemersModel_WerknemersModelWerknemerId",
                        column: x => x.WerknemersModelWerknemerId,
                        principalTable: "WerknemersModel",
                        principalColumn: "WerknemerId"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "OrderVlaggenEnMasten",
                columns: table => new
                {
                    OrderId = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ordernummer = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Orderdatum = table.Column<DateTime>(type: "DATETIME", nullable: false),
                    Afleverdatum = table.Column<DateTime>(type: "DATETIME", nullable: false),
                    KlantId = table.Column<int>(type: "int", nullable: false),
                    Betaling = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Bevestiging = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    PrijsopgaveId = table.Column<int>(type: "int", nullable: false),
                    BTW = table.Column<double>(type: "float", nullable: false),
                    Bijzonderheden = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Notities = table.Column<string>(type: "TEXT", nullable: false),
                    Geprint = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Afgeleverd = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Gefactureerd = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    AfleverAdres = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    AfleverWoonplaats = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    AfleverPostcode = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    AfleverContactpersoon = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    AfleverTelefoon = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    AfleverNaam = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    WerknemerId = table.Column<int>(type: "int", nullable: false),
                    EmailAdres = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Contactpersoon = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    KlantModelKlantId = table.Column<int>(type: "int", nullable: true),
                    WerknemersModelWerknemerId = table.Column<int>(type: "int", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderVlaggenEnMasten", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_OrderVlaggenEnMasten_Klant_KlantModelKlantId",
                        column: x => x.KlantModelKlantId,
                        principalTable: "Klant",
                        principalColumn: "KlantId"
                    );
                    table.ForeignKey(
                        name: "FK_OrderVlaggenEnMasten_WerknemersModel_WerknemersModelWerknemerId",
                        column: x => x.WerknemersModelWerknemerId,
                        principalTable: "WerknemersModel",
                        principalColumn: "WerknemerId"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "PrijsopgaveBedrukteVlaggenModel",
                columns: table => new
                {
                    PrijsopgaveId = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Afwerking = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Bijzonderheden = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    DatumPrijsopgave = table.Column<DateTime>(type: "DATETIME", nullable: false),
                    KlantId = table.Column<int>(type: "int", nullable: false),
                    Levertijd = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Materiaal = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Verpakking = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    WerknemerId = table.Column<int>(type: "int", nullable: false),
                    BTW = table.Column<double>(type: "float", nullable: false),
                    Notities = table.Column<string>(type: "TEXT", nullable: false),
                    Geprint = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    OfferteInfo = table.Column<string>(type: "TEXT", nullable: false),
                    EmailAdres = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Contactpersoon = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    KlantModelKlantId = table.Column<int>(type: "int", nullable: true),
                    WerknemersModelWerknemerId = table.Column<int>(type: "int", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrijsopgaveBedrukteVlaggenModel", x => x.PrijsopgaveId);
                    table.ForeignKey(
                        name: "FK_PrijsopgaveBedrukteVlaggenModel_Klant_KlantModelKlantId",
                        column: x => x.KlantModelKlantId,
                        principalTable: "Klant",
                        principalColumn: "KlantId"
                    );
                    table.ForeignKey(
                        name: "FK_PrijsopgaveBedrukteVlaggenModel_WerknemersModel_WerknemersModelWerknemerId",
                        column: x => x.WerknemersModelWerknemerId,
                        principalTable: "WerknemersModel",
                        principalColumn: "WerknemerId"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "PrijsopgaveVlaggenEnMastenModel",
                columns: table => new
                {
                    PrijsopgaveId = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Bijzonderheden = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    DatumPrijsopgave = table.Column<DateTime>(type: "DATETIME", nullable: false),
                    KlantId = table.Column<int>(type: "int", nullable: false),
                    Levertijd = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    BTW = table.Column<double>(type: "float", nullable: false),
                    WerknemerId = table.Column<int>(type: "int", nullable: false),
                    Notities = table.Column<string>(type: "TEXT", nullable: false),
                    Geprint = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    OfferteInfo = table.Column<string>(type: "TEXT", nullable: false),
                    EmailAdres = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Contactpersoon = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Template = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    KlantModelKlantId = table.Column<int>(type: "int", nullable: true),
                    WerknemersModelWerknemerId = table.Column<int>(type: "int", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrijsopgaveVlaggenEnMastenModel", x => x.PrijsopgaveId);
                    table.ForeignKey(
                        name: "FK_PrijsopgaveVlaggenEnMastenModel_Klant_KlantModelKlantId",
                        column: x => x.KlantModelKlantId,
                        principalTable: "Klant",
                        principalColumn: "KlantId"
                    );
                    table.ForeignKey(
                        name: "FK_PrijsopgaveVlaggenEnMastenModel_WerknemersModel_WerknemersModelWerknemerId",
                        column: x => x.WerknemersModelWerknemerId,
                        principalTable: "WerknemersModel",
                        principalColumn: "WerknemerId"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "HerinneringFactuur",
                columns: table => new
                {
                    HerinneringId = table.Column<int>(type: "int", nullable: false),
                    FactuurId = table.Column<int>(type: "int", nullable: false),
                    OpenstaandBedrag = table.Column<decimal>(
                        type: "decimal(18,2)",
                        nullable: false
                    ),
                    FactuurBedrag = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    HerinneringModelHerinneringId = table.Column<int>(type: "int", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey(
                        "PK_HerinneringFactuur",
                        x => new { x.HerinneringId, x.FactuurId }
                    );
                    table.ForeignKey(
                        name: "FK_HerinneringFactuur_Herinnering_HerinneringModelHerinneringId",
                        column: x => x.HerinneringModelHerinneringId,
                        principalTable: "Herinnering",
                        principalColumn: "HerinneringId"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "OrderBedrukteVlaggenRegels",
                columns: table => new
                {
                    OrderRegelId = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    Formaat = table.Column<string>(
                        type: "nvarchar(255)",
                        maxLength: 255,
                        nullable: false
                    ),
                    Type = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Kleuren = table.Column<string>(
                        type: "nvarchar(255)",
                        maxLength: 255,
                        nullable: false
                    ),
                    Afbeelding = table.Column<string>(
                        type: "nvarchar(60)",
                        maxLength: 60,
                        nullable: false
                    ),
                    Hoeveelheid = table.Column<int>(type: "int", nullable: false),
                    Prijs = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Inkoopprijs = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BTW = table.Column<double>(type: "float", nullable: false),
                    Notities = table.Column<string>(type: "TEXT", nullable: false),
                    ExtraLevering = table.Column<string>(
                        type: "nvarchar(70)",
                        maxLength: 70,
                        nullable: false
                    ),
                    ExtraLeveringPrijs = table.Column<decimal>(
                        type: "decimal(18,2)",
                        nullable: false
                    ),
                    OrderBedrukteVlaggenModelOrderId = table.Column<int>(
                        type: "int",
                        nullable: true
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderBedrukteVlaggenRegels", x => x.OrderRegelId);
                    table.ForeignKey(
                        name: "FK_OrderBedrukteVlaggenRegels_OrderBedrukteVlaggen_OrderBedrukteVlaggenModelOrderId",
                        column: x => x.OrderBedrukteVlaggenModelOrderId,
                        principalTable: "OrderBedrukteVlaggen",
                        principalColumn: "OrderId"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "OrderVlaggenEnMastenRegels",
                columns: table => new
                {
                    OrderRegelId = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    Artikelnummer = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Omschrijving = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Hoeveelheid = table.Column<int>(type: "int", nullable: false),
                    Prijs = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Inkoopprijs = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Notities = table.Column<string>(type: "TEXT", nullable: false),
                    Sorteervolgorde = table.Column<int>(type: "int", nullable: false),
                    OrderVlaggenEnMastenModelOrderId = table.Column<int>(
                        type: "int",
                        nullable: true
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderVlaggenEnMastenRegels", x => x.OrderRegelId);
                    table.ForeignKey(
                        name: "FK_OrderVlaggenEnMastenRegels_OrderVlaggenEnMasten_OrderVlaggenEnMastenModelOrderId",
                        column: x => x.OrderVlaggenEnMastenModelOrderId,
                        principalTable: "OrderVlaggenEnMasten",
                        principalColumn: "OrderId"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "PrijsopgaveBedrukteVlaggenRegels",
                columns: table => new
                {
                    PrijsopgaveRegelId = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PrijsopgaveId = table.Column<int>(type: "int", nullable: false),
                    Formaat = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Type = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Kleuren = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Hoeveelheid = table.Column<int>(type: "int", nullable: false),
                    Prijs = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Inkoopprijs = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PrijsopgaveBedrukteVlaggenModelPrijsopgaveId = table.Column<int>(
                        type: "int",
                        nullable: true
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey(
                        "PK_PrijsopgaveBedrukteVlaggenRegels",
                        x => x.PrijsopgaveRegelId
                    );
                    table.ForeignKey(
                        name: "FK_PrijsopgaveBedrukteVlaggenRegels_PrijsopgaveBedrukteVlaggenModel_PrijsopgaveBedrukteVlaggenModelPrijsopgaveId",
                        column: x => x.PrijsopgaveBedrukteVlaggenModelPrijsopgaveId,
                        principalTable: "PrijsopgaveBedrukteVlaggenModel",
                        principalColumn: "PrijsopgaveId"
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "PrijsopgaveVlaggenEnMastenRegels",
                columns: table => new
                {
                    PrijsopgaveRegelId = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PrijsopgaveId = table.Column<int>(type: "int", nullable: false),
                    Hoeveelheid = table.Column<int>(type: "int", nullable: false),
                    Prijs = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Artikelnummer = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Omschrijving = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false
                    ),
                    Inkoopprijs = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Sorteervolgorde = table.Column<int>(type: "int", nullable: false),
                    PrijsopgaveVlaggenEnMastenModelPrijsopgaveId = table.Column<int>(
                        type: "int",
                        nullable: true
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey(
                        "PK_PrijsopgaveVlaggenEnMastenRegels",
                        x => x.PrijsopgaveRegelId
                    );
                    table.ForeignKey(
                        name: "FK_PrijsopgaveVlaggenEnMastenRegels_PrijsopgaveVlaggenEnMastenModel_PrijsopgaveVlaggenEnMastenModelPrijsopgaveId",
                        column: x => x.PrijsopgaveVlaggenEnMastenModelPrijsopgaveId,
                        principalTable: "PrijsopgaveVlaggenEnMastenModel",
                        principalColumn: "PrijsopgaveId"
                    );
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_ArtikelModel_ArtikelgroepModelArtikelGroepId",
                table: "ArtikelModel",
                column: "ArtikelgroepModelArtikelGroepId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_ArtikelModel_ArtikelsubgroepModelArtikelsubgroepId",
                table: "ArtikelModel",
                column: "ArtikelsubgroepModelArtikelsubgroepId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Factuur_KlantModelKlantId",
                table: "Factuur",
                column: "KlantModelKlantId"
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
                name: "IX_HerinneringFactuur_HerinneringModelHerinneringId",
                table: "HerinneringFactuur",
                column: "HerinneringModelHerinneringId"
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
                name: "IX_OrderBedrukteVlaggenRegels_OrderBedrukteVlaggenModelOrderId",
                table: "OrderBedrukteVlaggenRegels",
                column: "OrderBedrukteVlaggenModelOrderId"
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
                name: "IX_OrderVlaggenEnMastenRegels_OrderVlaggenEnMastenModelOrderId",
                table: "OrderVlaggenEnMastenRegels",
                column: "OrderVlaggenEnMastenModelOrderId"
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

            migrationBuilder.CreateIndex(
                name: "IX_PrijsopgaveBedrukteVlaggenRegels_PrijsopgaveBedrukteVlaggenModelPrijsopgaveId",
                table: "PrijsopgaveBedrukteVlaggenRegels",
                column: "PrijsopgaveBedrukteVlaggenModelPrijsopgaveId"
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
                name: "IX_PrijsopgaveVlaggenEnMastenRegels_PrijsopgaveVlaggenEnMastenModelPrijsopgaveId",
                table: "PrijsopgaveVlaggenEnMastenRegels",
                column: "PrijsopgaveVlaggenEnMastenModelPrijsopgaveId"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "ArtikelModel");

            migrationBuilder.DropTable(name: "Beeldmateriaal");

            migrationBuilder.DropTable(name: "Betalingsvorm");

            migrationBuilder.DropTable(name: "Druktype");

            migrationBuilder.DropTable(name: "Factuur");

            migrationBuilder.DropTable(name: "FactuurRegels");

            migrationBuilder.DropTable(name: "FactuurText");

            migrationBuilder.DropTable(name: "HerinneringFactuur");

            migrationBuilder.DropTable(name: "HerinneringText");

            migrationBuilder.DropTable(name: "Huurcontract");

            migrationBuilder.DropTable(name: "HuurcontractRegels");

            migrationBuilder.DropTable(name: "Leverancier");

            migrationBuilder.DropTable(name: "Levering");

            migrationBuilder.DropTable(name: "LevertijdModel");

            migrationBuilder.DropTable(name: "MyCompanyInformation");

            migrationBuilder.DropTable(name: "OrderBedrukteVlaggenRegels");

            migrationBuilder.DropTable(name: "OrderBetaling");

            migrationBuilder.DropTable(name: "OrderVlaggenEnMastenRegels");

            migrationBuilder.DropTable(name: "PrijsopgaveBedrukteVlaggenRegels");

            migrationBuilder.DropTable(name: "PrijsopgaveVlaggenEnMastenRegels");

            migrationBuilder.DropTable(name: "Vlagformaat");

            migrationBuilder.DropTable(name: "Artikelgroep");

            migrationBuilder.DropTable(name: "Artikelsubgroep");

            migrationBuilder.DropTable(name: "Herinnering");

            migrationBuilder.DropTable(name: "OrderBedrukteVlaggen");

            migrationBuilder.DropTable(name: "OrderVlaggenEnMasten");

            migrationBuilder.DropTable(name: "PrijsopgaveBedrukteVlaggenModel");

            migrationBuilder.DropTable(name: "PrijsopgaveVlaggenEnMastenModel");

            migrationBuilder.DropTable(name: "Klant");

            migrationBuilder.DropTable(name: "WerknemersModel");
        }
    }
}
