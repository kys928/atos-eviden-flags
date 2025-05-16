using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;
using System.Text.Json;
using AtosEvidenFlags.DAL.Models;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.EntityFrameworkCore;

namespace MigrationTool.Tools;

public class ImportCSVHelper
{
    public static async Task ImportAllAsync(ApplicationDbContext db)
    {
        string csvFolderPath = Path.Combine(Directory.GetCurrentDirectory(), "csvData");

        /* await ImportCSVAsync<AfmetingModel>(Path.Combine(csvFolderPath, "Afmeting.csv"), db); */
        await ImportCSVAsync<ArtikelModel>(Path.Combine(csvFolderPath, "Artikel.csv"), db);
        await ImportCSVAsync<ArtikelgroepModel>(
            Path.Combine(csvFolderPath, "Artikelgroep.csv"),
            db
        );
        await ImportCSVAsync<ArtikelsubgroepModel>(
            Path.Combine(csvFolderPath, "Artikelsubgroep.csv"),
            db
        );
        await ImportCSVAsync<BeeldmateriaalModel>(
            Path.Combine(csvFolderPath, "Beeldmateriaal.csv"),
            db
        );
        await ImportCSVAsync<BetalingsvormModel>(
            Path.Combine(csvFolderPath, "Betalingsvorm.csv"),
            db
        );
        /* await ImportCSVAsync<BriefModel>(Path.Combine(csvFolderPath, "Brief.csv"), db); */
        /* await ImportCSVAsync<DoeskoortModel>(Path.Combine(csvFolderPath, "Doesksoort.csv"), db); */
        await ImportCSVAsync<LeverancierModel>(Path.Combine(csvFolderPath, "Leverancier.csv"), db);
        await ImportCSVAsync<DruktypeModel>(Path.Combine(csvFolderPath, "Druk type.csv"), db);
        await ImportCSVAsync<KlantModel>(Path.Combine(csvFolderPath, "Klant.csv"), db);
        await ImportCSVAsync<WerknemersModel>(Path.Combine(csvFolderPath, "Werknemers.csv"), db);
        await ImportCSVAsync<FactuurModel>(Path.Combine(csvFolderPath, "Factuur.csv"), db);
        await ImportCSVAsync<FactuurRegelsModel>(
            Path.Combine(csvFolderPath, "Factuur regels.csv"),
            db
        );
        await ImportCSVAsync<FactuurTextModel>(Path.Combine(csvFolderPath, "Factuur text.csv"), db);
        await ImportCSVAsync<HerinneringFactuurModel>(
            Path.Combine(csvFolderPath, "Herinnering factuur.csv"),
            db
        );
        await ImportCSVAsync<HerinneringTextModel>(
            Path.Combine(csvFolderPath, "Herinnering text.csv"),
            db
        );
        await ImportCSVAsync<HerinneringModel>(Path.Combine(csvFolderPath, "Herinnering.csv"), db);
        await ImportCSVAsync<HuurcontractModel>(
            Path.Combine(csvFolderPath, "Huurcontract.csv"),
            db
        );
        await ImportCSVAsync<HuurcontractRegelsModel>(
            Path.Combine(csvFolderPath, "Huurcontract regels.csv"),
            db
        );
        /* await ImportCSVAsync<InternetOfferteModel>( */
        /*     Path.Combine(csvFolderPath, "InternetOfferte.csv"), */
        /*     db */
        /* ); */
        /* await ImportCSVAsync<InternetOfferteRegelsModel>( */
        /*     Path.Combine(csvFolderPath, "InternetOfferteRegels.csv"), */
        /*     db */
        /* ); */
        await ImportCSVAsync<KiezenModel>(Path.Combine(csvFolderPath, "Kiezen.csv"), db);
        await ImportCSVAsync<KiezenIIModel>(Path.Combine(csvFolderPath, "KiezenII.csv"), db);
        await ImportCSVAsync<LeveringModel>(Path.Combine(csvFolderPath, "Levering.csv"), db);
        await ImportCSVAsync<LevertijdModel>(Path.Combine(csvFolderPath, "Levertijd.csv"), db);
        /* await ImportCSVAsync<MastStokLengteModel>( */
        /*     Path.Combine(csvFolderPath, "Mast stok lengte.csv"), */
        /*     db */
        /* ); */
        await ImportCSVAsync<MyCompanyInformationModel>(
            Path.Combine(csvFolderPath, "My Company Information.csv"),
            db
        );
        await ImportCSVAsync<OrderBedrukteVlaggenModel>(
            Path.Combine(csvFolderPath, "Order bedrukte Vlaggen.csv"),
            db
        );
        await ImportCSVAsync<OrderBedrukteVlaggenRegelsModel>(
            Path.Combine(csvFolderPath, "Order bedrukte vlaggen regels.csv"),
            db
        );
        await ImportCSVAsync<OrderBetalingModel>(
            Path.Combine(csvFolderPath, "Order betaling.csv"),
            db
        );
        /* await ImportCSVAsync<OrderBevastigingModel>( */
        /*     Path.Combine(csvFolderPath, "Order bevestiging.csv"), */
        /*     db */
        /* ); */
        await ImportCSVAsync<OrderVlaggenEnMastenModel>(
            Path.Combine(csvFolderPath, "Order vlaggen en masten.csv"),
            db
        );
        await ImportCSVAsync<OrderVlaggenEnMastenRegelsModel>(
            Path.Combine(csvFolderPath, "Order vlaggen en masten regels.csv"),
            db
        );
        /* await ImportCSVAsync<PrijslijstModel>( */
        /*     Path.Combine(csvFolderPath, "Prijslijst.csv"), */
        /*     db */
        /* ); */
        await ImportCSVAsync<PrijsopgaveBedrukteVlaggenModel>(
            Path.Combine(csvFolderPath, "Prijsopgave bedrukte vlaggen.csv"),
            db
        );
        await ImportCSVAsync<PrijsopgaveBedrukteVlaggenRegelsModel>(
            Path.Combine(csvFolderPath, "Prijsopgave bedrukte vlaggen regels.csv"),
            db
        );
        await ImportCSVAsync<PrijsopgaveVlaggenEnMastenModel>(
            Path.Combine(csvFolderPath, "Prijsopgave vlaggen en masten.csv"),
            db
        );
        await ImportCSVAsync<PrijsopgaveVlaggenEnMastenRegelsModel>(
            Path.Combine(csvFolderPath, "Prijsopgave vlaggen en masten regels.csv"),
            db
        );
        /* await ImportCSVAsync<ReferentieTextModel>( */
        /*     Path.Combine(csvFolderPath, "Referentie text.csv"), */
        /*     db */
        /* ); */
        /* await ImportCSVAsync<StickerModel>(Path.Combine(csvFolderPath, "Sticker.csv"), db); */
        /* await ImportCSVAsync<TransactieModel>(Path.Combine(csvFolderPath, "Transactie.csv"), db); */

        /* await ImportCSVAsync<VlagAfwerkingModel>( */
        /*     Path.Combine(csvFolderPath, "Vlag afwerking.csv"), */
        /*     db */
        /* ); */
        await ImportCSVAsync<VlagformaatModel>(Path.Combine(csvFolderPath, "Vlag formaat.csv"), db);
        /* await ImportCSVAsync<VlagMaterial>( */
        /*     Path.Combine(csvFolderPath, "Vlag material.csv"), */
        /*     db */
        /* ); */
        /* await ImportCSVAsync<VlagVerpakking>( */
        /*     Path.Combine(csvFolderPath, "Vlag verpakking.csv"), */
        /*     db */
        /* ); */
        /* await ImportCSVAsync<VoorraadTextModel>(Path.Combine(csvFolderPath, "Voorraad text.csv"), db); */
        /* await ImportCSVAsync<Winkelverkoop>(Path.Combine(csvFolderPath, "Winkelverkoop.csv"), db); */
        /* await ImportCSVAsync<WinkelverkoopRegels>( */
        /*     Path.Combine(csvFolderPath, "WinkelverkoopRegels.csv"), */
        /*     db */
        /* ); */



        Console.WriteLine("All CSV imports completed.");
    }

    static async Task ImportCSVAsync<T>(string filePath, ApplicationDbContext db)
        where T : class
    {
        Console.WriteLine($"Importing: {Path.GetFileName(filePath)}");

        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            PrepareHeaderForMatch = args => args.Header.Trim(),
            MissingFieldFound = null,
            HeaderValidated = null,
            IgnoreBlankLines = true,
            TrimOptions = TrimOptions.Trim,
            Delimiter = ",",
        };

        using var reader = new StreamReader(filePath);
        using var csv = new CsvReader(reader, config);

        // Your converters
        csv.Context.TypeConverterCache.AddConverter<bool>(new DutchBooleanConverter());
        csv.Context.TypeConverterCache.AddConverter<bool?>(new DutchBooleanConverter());

        RegisterClassMapIfExists<T>(csv);

        var records = csv.GetRecords<T>().ToList();

        var entityType = db.Model.FindEntityType(typeof(T));
        // Normalize all records before adding
        foreach (var record in records)
        {
            var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var prop in properties)
            {
                if (!prop.CanWrite)
                    continue;

                string idName = typeof(T).Name.Substring(0, typeof(T).Name.Length - 5) + "Id";

                // Null navigation properties to avoid tracking conflicts
                if (!prop.PropertyType.IsValueType && prop.PropertyType != typeof(string))
                {
                    prop.SetValue(record, null);
                    continue;
                }

                // Normalize values like "ja"/"nee", decimal formatting, etc.
                NormalizeProperty(record, prop);
            }
        }

        config.BadDataFound = context =>
        {
            Console.WriteLine($"Bad data: {context.RawRecord}");
        };
        config.ReadingExceptionOccurred = ex =>
        {
            Console.WriteLine($"Error: {ex}");
            return false;
        };

        Console.WriteLine($"--- Previewing {records.Count} {typeof(T).Name} records ---");
        foreach (var record in records)
        {
            string json = JsonSerializer.Serialize(
                record,
                new JsonSerializerOptions { WriteIndented = true }
            );
            Console.WriteLine(json);
        }

        await db.Set<T>().AddRangeAsync(records);
        await db.SaveChangesAsync();

        Console.WriteLine($"Imported {records.Count} records into {typeof(T).Name}.");
    }

    static void NormalizeProperty(object record, PropertyInfo prop)
    {
        if (!prop.CanWrite)
            return;

        var value = prop.GetValue(record);
        if (value is not string str)
            return;

        var normalized = str.Trim().ToLowerInvariant();

        bool IsBoolType(Type t) => t == typeof(bool) || t == typeof(bool?);

        if (normalized == "ja")
        {
            if (IsBoolType(prop.PropertyType))
                prop.SetValue(record, true);
            else
                prop.SetValue(record, "1");
        }
        else if (normalized == "nee")
        {
            if (IsBoolType(prop.PropertyType))
                prop.SetValue(record, false);
            else
                prop.SetValue(record, "0");
        }
        else if (prop.PropertyType == typeof(decimal) || prop.PropertyType == typeof(decimal?))
        {
            if (
                decimal.TryParse(
                    normalized.Replace(',', '.'),
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out var result
                )
            )
                prop.SetValue(record, result);
            else
                prop.SetValue(record, 0m);
        }
        else if (prop.PropertyType == typeof(int?) && value == null)
        {
            prop.SetValue(record, 0);
        }
    }

    static void RegisterClassMapIfExists<T>(CsvReader csv)
    {
        var modelType = typeof(T);
        var mapTypeName = modelType.Name + "Map";

        // Search for ClassMap<T> in same assembly
        var mapType = Assembly
            .GetExecutingAssembly()
            .GetTypes()
            .FirstOrDefault(t =>
                typeof(ClassMap).IsAssignableFrom(t)
                && t.Name == mapTypeName
                && t.BaseType?.GenericTypeArguments.FirstOrDefault() == modelType
            );

        if (mapType != null)
        {
            var mapInstance = (ClassMap)Activator.CreateInstance(mapType)!;
            csv.Context.RegisterClassMap(mapInstance);
            Console.WriteLine($"Registered CSV ClassMap: {mapType.Name}");
        }
        else
        {
            Console.WriteLine($"No ClassMap found for {modelType.Name}, using default mapping.");
        }
    }
}
