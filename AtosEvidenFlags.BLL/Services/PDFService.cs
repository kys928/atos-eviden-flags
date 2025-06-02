using AtosEvidenFlags.DAL.Models;
using PdfSharpCore.Drawing;
using PdfSharpCore.Drawing.Layout;
using PdfSharpCore.Pdf;

namespace AtosEvidenFlags.BLL.Services
{
    public class PDFService : IPDFService
    {
        #region Setup

        XFont title = new XFont("Arial", 20, XFontStyle.Bold);
        XFont mainfont = new XFont("Arial", 12, XFontStyle.Regular);
        XFont big = new XFont("Arial", 14, XFontStyle.Regular);
        XFont small = new XFont("Arial", 7, XFontStyle.Regular);
        XFont bold = new XFont("Arial", 12, XFontStyle.Bold);
        XFont smalltitle = new XFont("Arial", 16, XFontStyle.Bold);

        XPen pen = new XPen(XColors.Black, 3);
        XPen thinpen = new XPen(XColors.Black, 2.5);
        #endregion
        //Makes the PDF for the flag & mast offers
        public byte[] PrijsopgaveVlaggenEnMastenToPDF(
            KlantModel klant,
            PrijsopgaveVlaggenEnMastenModel prijsopgave,
            List<PrijsopgaveVlaggenEnMastenRegelsModel> artikelen
        )
        {
            decimal btw = (decimal)prijsopgave.BTW;
            PdfDocument document = new();
            document.Info.Title = "Offerte Vlaggen & Masten";
            var mainPage = document.AddPage();
            var drawer = XGraphics.FromPdfPage(mainPage);

            //Title
            drawer.DrawString(
                "Offerte Vlaggen & Masten",
                title,
                XBrushes.Black,
                new XPoint(50, 50)
            );
            drawer.DrawString(
                $"Datum: {prijsopgave.DatumPrijsopgave.ToString("dd/MM/yyyy")}",
                mainfont,
                XBrushes.Black,
                new XPoint(50, 80)
            );
            //KlantenInfo
            drawer.DrawString($"{klant.Naam}", mainfont, XBrushes.Black, new XPoint(50, 120));
            drawer.DrawString(
                $"{klant.Adres}, {klant.Woonplaats} {klant.Postcode}",
                mainfont,
                XBrushes.Black,
                new XPoint(50, 150)
            );
            drawer.DrawString(
                $"Tel: {klant.Telefoon}",
                mainfont,
                XBrushes.Black,
                new XPoint(300, 120)
            );
            drawer.DrawString(
                $"T.A.V. {klant.Contactpersoon}",
                mainfont,
                XBrushes.Black,
                new XPoint(300, 150)
            );
            //Little text section
            drawer.DrawString(
                $"Beste Heer/Mevrouw,",
                mainfont,
                XBrushes.Black,
                new XPoint(50, 190)
            );
            drawer.DrawString(
                $"Met dank voor uw aanvraag ontvangt u hierbij onze prijsopgave volgens onderstaande specificatie:",
                mainfont,
                XBrushes.Black,
                new XPoint(40, 210)
            );
            //Upper table
            drawer.DrawString($"Aantal", mainfont, XBrushes.Black, new XPoint(50, 260));
            drawer.DrawString($"Omschrijving", mainfont, XBrushes.Black, new XPoint(150, 260));
            drawer.DrawString($"Prijs", mainfont, XBrushes.Black, new XPoint(450, 260));
            drawer.DrawString($"Totaal", mainfont, XBrushes.Black, new XPoint(500, 260));
            drawer.DrawLine(pen, 30, 270, 550, 270);

            //Actual table (aiaiai)
            int yposition = 290;
            foreach (PrijsopgaveVlaggenEnMastenRegelsModel x in artikelen)
            {
                drawer.DrawString(
                    x.Hoeveelheid.ToString(),
                    mainfont,
                    XBrushes.Black,
                    new XPoint(60, yposition)
                );
                drawer.DrawString(
                    x.Omschrijving,
                    mainfont,
                    XBrushes.Black,
                    new XPoint(150, yposition)
                );
                string formattedPrijs = x.Prijs.ToString("0.00") ?? "0.00";
                drawer.DrawString(
                    formattedPrijs,
                    mainfont,
                    XBrushes.Black,
                    new XPoint(450, yposition)
                );
                string formattedTotaal = (x.Hoeveelheid * x.Prijs).ToString("0.00") ?? "0.00";
                drawer.DrawString(
                    formattedTotaal,
                    mainfont,
                    XBrushes.Black,
                    new XPoint(500, yposition)
                );
                yposition += 20;
            }
            drawer.DrawLine(thinpen, 425, yposition, 550, yposition);
            yposition += 20;
            drawer.DrawString($"Netto:", mainfont, XBrushes.Black, new XPoint(450, yposition));
            decimal total = 0m;
            foreach (PrijsopgaveVlaggenEnMastenRegelsModel x in artikelen)
            {
                total += x.Prijs * x.Hoeveelheid;
            }
            drawer.DrawString(
                total.ToString("0.00"),
                mainfont,
                XBrushes.Black,
                new XPoint(500, yposition)
            );
            yposition += 20;
            drawer.DrawString(
                $"BTW: {btw.ToString("0.00")}",
                mainfont,
                XBrushes.Black,
                new XPoint(330, yposition)
            );
            drawer.DrawString($"BTW bedrag:", mainfont, XBrushes.Black, new XPoint(420, yposition));
            decimal btwbedrag = total * btw / 100;
            drawer.DrawString(
                btwbedrag.ToString("0.00"),
                mainfont,
                XBrushes.Black,
                new XPoint(500, yposition)
            );
            yposition += 20;
            drawer.DrawLine(thinpen, 425, yposition, 550, yposition);
            yposition += 20;
            drawer.DrawString($"Totaal:", mainfont, XBrushes.Black, new XPoint(450, yposition));
            decimal btwtotaal = total + btwbedrag;
            drawer.DrawString(
                btwtotaal.ToString("0.00"),
                mainfont,
                XBrushes.Black,
                new XPoint(500, yposition)
            );
            yposition += 30;

            //The rest of the details
            drawer.DrawString($"Notities:", mainfont, XBrushes.Black, new XPoint(50, yposition));
            drawer.DrawString(
                $"{prijsopgave.Notities}",
                mainfont,
                XBrushes.Black,
                new XPoint(100, yposition)
            );
            yposition += 30;
            drawer.DrawString($"Referentie:", mainfont, XBrushes.Black, new XPoint(50, yposition));
            drawer.DrawString(
                $"{prijsopgave.Referentie}",
                mainfont,
                XBrushes.Black,
                new XPoint(110, yposition)
            );
            yposition += 30;
            drawer.DrawString($"Levertijd:", mainfont, XBrushes.Black, new XPoint(50, yposition));
            drawer.DrawString(
                prijsopgave.Levertijd,
                mainfont,
                XBrushes.Black,
                new XPoint(100, yposition)
            );
            yposition += 50;
            //Closing remarks
            drawer.DrawString(
                $"De van toepassing zijnde leveringsvoorwaarden worden u op verzoek toegezonden:",
                mainfont,
                XBrushes.Black,
                new XPoint(50, yposition)
            );
            yposition += 20;
            drawer.DrawString(
                $"Deze offerte is geldig tot 2 maanden na de offertedatum.",
                mainfont,
                XBrushes.Black,
                new XPoint(50, yposition)
            );
            yposition += 20;
            drawer.DrawString(
                $"Indien u wenst over te gaan tot bestellen of nog vragen heeft, kunt u contact met ons opnemen.",
                mainfont,
                XBrushes.Black,
                new XPoint(50, yposition)
            );
            yposition += 30;
            drawer.DrawString(
                $"Met vriendelijke groet,",
                mainfont,
                XBrushes.Black,
                new XPoint(50, yposition)
            );
            yposition += 20;
            drawer.DrawString(
                $"Nieuwe Vlaggen en Masten",
                mainfont,
                XBrushes.Black,
                new XPoint(50, yposition)
            );
            yposition += 20;
            drawer.DrawString($"Directie", bold, XBrushes.Black, new XPoint(50, yposition));

            using var stream = new MemoryStream();
            {
                document.Save(stream, false);
                return stream.ToArray();
            }
        }

        //Makes the PDF for the printed flag offers
        public byte[] PrijsopgaveBedrukteVlaggenToPDF(
            KlantModel klant,
            PrijsopgaveBedrukteVlaggenModel prijsopgave,
            List<PrijsopgaveBedrukteVlaggenRegelsModel> regels
        )
        {
            PdfDocument document = new();
            document.Info.Title = "Offerte Bedrukte Vlaggen";
            var mainPage = document.AddPage();
            var drawer = XGraphics.FromPdfPage(mainPage);

            //Title
            drawer.DrawString(
                "Offerte Bedrukte Vlaggen",
                title,
                XBrushes.Black,
                new XPoint(50, 50)
            );
            drawer.DrawString(
                $"Datum: {prijsopgave.DatumPrijsopgave.ToString("dd/MM/yyyy")}",
                mainfont,
                XBrushes.Black,
                new XPoint(50, 80)
            );
            //KlantenInfo
            drawer.DrawString(klant.Naam, mainfont, XBrushes.Black, new XPoint(50, 120));
            drawer.DrawString(
                $"{klant.Adres}, {klant.Woonplaats} {klant.Postcode}",
                mainfont,
                XBrushes.Black,
                new XPoint(50, 150)
            );
            drawer.DrawString(
                $"Tel: {klant.Telefoon}",
                mainfont,
                XBrushes.Black,
                new XPoint(300, 120)
            );
            drawer.DrawString(
                $"T.A.V. {klant.Contactpersoon}",
                mainfont,
                XBrushes.Black,
                new XPoint(300, 150)
            );
            //Little text section
            drawer.DrawString(
                $"Beste Heer/Mevrouw,",
                mainfont,
                XBrushes.Black,
                new XPoint(50, 190)
            );
            drawer.DrawString(
                $"Met dank voor uw aanvraag ontvangt u hierbij onze prijsopgave volgens onderstaande specificatie:",
                mainfont,
                XBrushes.Black,
                new XPoint(40, 210)
            );
            //Upper table
            drawer.DrawString($"Afmeting", mainfont, XBrushes.Black, new XPoint(50, 260));
            drawer.DrawString($"Druksoort", mainfont, XBrushes.Black, new XPoint(150, 260));
            drawer.DrawString($"Kleuren", mainfont, XBrushes.Black, new XPoint(350, 260));
            drawer.DrawString($"Aantal", mainfont, XBrushes.Black, new XPoint(400, 260));
            drawer.DrawString($"Prijs", mainfont, XBrushes.Black, new XPoint(450, 260));
            drawer.DrawString($"Totaal", mainfont, XBrushes.Black, new XPoint(500, 260));
            drawer.DrawLine(pen, 30, 270, 550, 270);

            //Table
            int yposition = 290;
            foreach (PrijsopgaveBedrukteVlaggenRegelsModel x in regels)
            {
                drawer.DrawString(x.Formaat, mainfont, XBrushes.Black, new XPoint(50, yposition));
                drawer.DrawString(x.Type, mainfont, XBrushes.Black, new XPoint(150, yposition));
                drawer.DrawString(x.Kleuren, mainfont, XBrushes.Black, new XPoint(350, yposition));
                drawer.DrawString(
                    x.Hoeveelheid.ToString(),
                    mainfont,
                    XBrushes.Black,
                    new XPoint(400, yposition)
                );
                drawer.DrawString(
                    x.Prijs.ToString("0.00"),
                    mainfont,
                    XBrushes.Black,
                    new XPoint(450, yposition)
                );
                var totaal = (x.Hoeveelheid * x.Prijs).ToString("0.00");
                drawer.DrawString(totaal, mainfont, XBrushes.Black, new XPoint(500, yposition));
                yposition += 20;
            }
            drawer.DrawLine(thinpen, 425, yposition, 550, yposition);
            yposition += 20;
            drawer.DrawString($"Netto:", mainfont, XBrushes.Black, new XPoint(450, yposition));
            decimal total = 0;
            foreach (PrijsopgaveBedrukteVlaggenRegelsModel x in regels)
            {
                total += (x.Hoeveelheid * x.Prijs);
            }
            drawer.DrawString(
                total.ToString("0.00"),
                mainfont,
                XBrushes.Black,
                new XPoint(500, yposition)
            );
            yposition += 30;

            //Rest of the details
            drawer.DrawString($"Materiaal:", mainfont, XBrushes.Black, new XPoint(50, yposition));
            drawer.DrawString(
                $"{prijsopgave.Materiaal}",
                mainfont,
                XBrushes.Black,
                new XPoint(120, yposition)
            );
            yposition += 20;
            drawer.DrawString($"Afwerking:", mainfont, XBrushes.Black, new XPoint(50, yposition));
            drawer.DrawString(
                $"{prijsopgave.Afwerking}",
                mainfont,
                XBrushes.Black,
                new XPoint(120, yposition)
            );
            yposition += 20;
            drawer.DrawString($"Verpakking:", mainfont, XBrushes.Black, new XPoint(50, yposition));
            drawer.DrawString(
                $"{prijsopgave.Verpakking}",
                mainfont,
                XBrushes.Black,
                new XPoint(120, yposition)
            );
            yposition += 20;
            drawer.DrawString($"Aanleveren:", mainfont, XBrushes.Black, new XPoint(50, yposition));
            drawer.DrawString(
                $"Deze offerte is gebaseerd op bruikbaar beeldmateriaal door de klant aangeleverd",
                mainfont,
                XBrushes.Black,
                new XPoint(120, yposition)
            );
            yposition += 20;
            drawer.DrawString(
                $"(eps/ai bestanden). Aanleverspecificaties worden u op verzoek toegezonden.",
                mainfont,
                XBrushes.Black,
                new XPoint(120, yposition)
            );
            yposition += 20;
            drawer.DrawString($"Prijzen:", mainfont, XBrushes.Black, new XPoint(50, yposition));
            drawer.DrawString(
                $"Genoemde prijzen zijn exclusief btw en exclusief verzendkosten (standaard € 9,75)",
                mainfont,
                XBrushes.Black,
                new XPoint(120, yposition)
            );
            yposition += 20;
            drawer.DrawString($"Levertijd:", mainfont, XBrushes.Black, new XPoint(50, yposition));
            drawer.DrawString(
                $"{prijsopgave.Levertijd}",
                mainfont,
                XBrushes.Black,
                new XPoint(120, yposition)
            );
            yposition += 20;
            drawer.DrawString(
                $"De van toepassing zijnde leveringsvoorwaarden worden u op verzoek toegezonden.",
                mainfont,
                XBrushes.Black,
                new XPoint(120, yposition)
            );
            yposition += 20;
            drawer.DrawString(
                $"Deze offerte is geldig tot 2 maanden na de offertedatum.",
                mainfont,
                XBrushes.Black,
                new XPoint(120, yposition)
            );
            yposition += 50;

            drawer.DrawString(
                $"Indien u wenst over te gaan tot bestellen of nog vragen heeft, kunt u contact met ons opnemen.",
                mainfont,
                XBrushes.Black,
                new XPoint(50, yposition)
            );
            yposition += 30;
            drawer.DrawString(
                $"Met vriendelijke groet,",
                mainfont,
                XBrushes.Black,
                new XPoint(50, yposition)
            );
            yposition += 20;
            drawer.DrawString(
                $"Nieuwenhuizen vlaggen en masten",
                mainfont,
                XBrushes.Black,
                new XPoint(50, yposition)
            );
            yposition += 30;
            drawer.DrawString($"Afdeling ICT", mainfont, XBrushes.Black, new XPoint(50, yposition));

            using var stream = new MemoryStream();
            {
                document.Save(stream, false);
                return stream.ToArray();
            }
        }

        //Makes the PDFs for the flag & mast orders
        public List<byte[]> OrderVlaggenEnMastenToPDF(
            KlantModel klant,
            OrderVlaggenEnMastenModel order,
            List<OrderVlaggenEnMastenRegelsModel> regels
        )
        {
            #region Orderbon
            PdfDocument document = new();
            document.Info.Title = "Orderbon";
            var mainPage = document.AddPage();
            var drawer = XGraphics.FromPdfPage(mainPage);

            //Title
            drawer.DrawString("Orderbon", title, XBrushes.Black, new XPoint(50, 50));
            drawer.DrawString(
                $"Datum: {order.Orderdatum.ToString("dd/MM/yyyy")}",
                mainfont,
                XBrushes.Black,
                new XPoint(50, 80)
            );
            //KlantenInfo
            drawer.DrawString($"{klant.Naam}", mainfont, XBrushes.Black, new XPoint(50, 120));
            drawer.DrawString(
                $"{klant.Adres}, {klant.Woonplaats} {klant.Postcode}",
                mainfont,
                XBrushes.Black,
                new XPoint(50, 150)
            );
            drawer.DrawString(
                $"Telefoon: {klant.Telefoon}",
                mainfont,
                XBrushes.Black,
                new XPoint(300, 120)
            );
            drawer.DrawString(
                $"Mobiel: {klant.Telefoon}",
                mainfont,
                XBrushes.Black,
                new XPoint(300, 150)
            );
            drawer.DrawString(
                $"Ordernummer: {order.Ordernummer}",
                mainfont,
                XBrushes.Black,
                new XPoint(50, 180)
            );
            drawer.DrawString(
                $"T.A.V. {klant.Contactpersoon}",
                mainfont,
                XBrushes.Black,
                new XPoint(300, 180)
            );
            //Little text section
            drawer.DrawString(
                $"Hierbij bevestigen wij uw bestelling volgens onderstaande specificatie:",
                mainfont,
                XBrushes.Black,
                new XPoint(50, 230)
            );
            //Upper table
            drawer.DrawString($"Aantal", mainfont, XBrushes.Black, new XPoint(50, 260));
            drawer.DrawString($"Omschrijving", mainfont, XBrushes.Black, new XPoint(150, 260));
            drawer.DrawString($"Prijs", mainfont, XBrushes.Black, new XPoint(450, 260));
            drawer.DrawString($"Totaal", mainfont, XBrushes.Black, new XPoint(500, 260));
            drawer.DrawLine(pen, 30, 270, 550, 270);

            //Actual table (aiaiai)
            int yposition = 290;
            foreach (OrderVlaggenEnMastenRegelsModel x in regels)
            {
                drawer.DrawString(
                    x.Hoeveelheid.ToString(),
                    mainfont,
                    XBrushes.Black,
                    new XPoint(60, yposition)
                );
                drawer.DrawString(
                    x.Omschrijving,
                    mainfont,
                    XBrushes.Black,
                    new XPoint(150, yposition)
                );
                drawer.DrawString(
                    x.Prijs.ToString("0.00"),
                    mainfont,
                    XBrushes.Black,
                    new XPoint(450, yposition)
                );
                string totaal = (x.Hoeveelheid * x.Prijs).ToString("0.00");
                drawer.DrawString(totaal, mainfont, XBrushes.Black, new XPoint(500, yposition));
                yposition += 20;
            }

            //Makes the square with the address
            drawer.DrawLine(thinpen, 425, yposition, 550, yposition);
            drawer.DrawRectangle(thinpen, null, 30, yposition, 260, 100);
            int specialy = yposition;
            specialy += 15;
            string[] address = new string[]
            {
                $"{klant.FactuurNaam}",
                $"T.A.V. {klant.FactuurContactpersoon}",
                $"{klant.FactuurAdres}, {klant.FactuurWoonplaats} {klant.FactuurPostcode}",
                $"Telefoon: {klant.Telefoon}",
            };
            drawer.DrawString("Afleveradres", bold, XBrushes.Black, new XPoint(35, specialy));
            specialy += 15;
            foreach (string x in address)
            {
                drawer.DrawString(x, mainfont, XBrushes.Black, new XPoint(35, specialy));
                specialy += 15;
            }
            drawer.DrawRectangle(thinpen, null, 300, specialy, 260, 20);
            drawer.DrawString(
                $"Geplande leverdatum: {order.Afleverdatum.ToString("dd/MM/yyyy")}",
                mainfont,
                XBrushes.Black,
                new XPoint(310, specialy + 15)
            );

            //Back to the table
            yposition += 20;
            drawer.DrawString($"Netto:", mainfont, XBrushes.Black, new XPoint(450, yposition));
            decimal total = 0;
            foreach (OrderVlaggenEnMastenRegelsModel x in regels)
            {
                total += x.Hoeveelheid * x.Prijs;
            }
            drawer.DrawString(
                total.ToString("0.00"),
                mainfont,
                XBrushes.Black,
                new XPoint(500, yposition)
            );
            yposition += 20;
            drawer.DrawString(
                $"BTW: {order.BTW.ToString("0.00")}",
                mainfont,
                XBrushes.Black,
                new XPoint(330, yposition)
            );
            drawer.DrawString($"BTW bedrag:", mainfont, XBrushes.Black, new XPoint(420, yposition));
            decimal btwbedrag = total * (decimal)order.BTW / 100;
            drawer.DrawString(
                btwbedrag.ToString("0.00"),
                mainfont,
                XBrushes.Black,
                new XPoint(500, yposition)
            );
            yposition += 20;
            drawer.DrawLine(thinpen, 425, yposition, 550, yposition);
            yposition += 20;
            drawer.DrawString($"Totaal:", mainfont, XBrushes.Black, new XPoint(450, yposition));
            decimal btwtotaal = total + btwbedrag;
            drawer.DrawString(
                btwtotaal.ToString("0.00"),
                mainfont,
                XBrushes.Black,
                new XPoint(500, yposition)
            );
            yposition += 40;
            List<string> lines = new()
            {
                $"Notitie: {order.Notities}",
                $"Betaling: {order.Betaling}",
                $"Referentie: Fix me",
                $"Onze leveringsvoorwaarde worden u op verzoek toegezonden.",
                $"Wij danken u voor deze opdracht en geven u de verzekering, dat wij deze met de grootst mogelijke",
                $"zorgvuldigheid zullen begeleiden en afhandelen. ",
            };
            foreach (string x in lines)
            {
                drawer.DrawString(x, mainfont, XBrushes.Black, new XPoint(30, yposition));
                yposition += 20;
            }
            yposition += 30;
            drawer.DrawString("Hoogachtend,", mainfont, XBrushes.Black, new XPoint(50, yposition));
            drawer.DrawString(
                "Voor accoord,",
                mainfont,
                XBrushes.Black,
                new XPoint(300, yposition)
            );
            yposition += 20;
            drawer.DrawString("Directie", mainfont, XBrushes.Black, new XPoint(50, yposition));
            drawer.DrawString(
                "Duikvereniging ad fundum",
                mainfont,
                XBrushes.Black,
                new XPoint(300, yposition)
            );
            yposition += 20;
            drawer.DrawString(
                "Nieuwe Vlaggen en Masten",
                mainfont,
                XBrushes.Black,
                new XPoint(50, yposition)
            );
            drawer.DrawString("Drunen", mainfont, XBrushes.Black, new XPoint(300, yposition));
            #endregion

            #region Pakbon
            PdfDocument document2 = new();
            document2.Info.Title = "Pakbon";
            var mainPage2 = document2.AddPage();
            var drawer2 = XGraphics.FromPdfPage(mainPage2);

            //Title
            drawer2.DrawString("Pakbon", title, XBrushes.Black, new XPoint(50, 50));
            drawer2.DrawString(
                $"Datum: {order.Orderdatum.ToString("dd/MM/yyyy")}",
                mainfont,
                XBrushes.Black,
                new XPoint(50, 80)
            );

            //TopData
            drawer2.DrawString("Klantadres:", bold, XBrushes.Black, new XPoint(50, 100));
            drawer2.DrawString("Afleveradres:", bold, XBrushes.Black, new XPoint(300, 100));
            List<string> klantlines = new()
            {
                $"{klant.Naam}",
                $"T.A.V. {klant.Contactpersoon}",
                $"{klant.Adres}",
                $"{klant.Postcode} {klant.Woonplaats}",
            };
            List<string> Aflever = new()
            {
                $"{klant.FactuurNaam}",
                $"T.A.V. {klant.FactuurContactpersoon}",
                $"{klant.FactuurAdres}",
                $"{klant.FactuurPostcode} {klant.FactuurWoonplaats}",
            };
            int klantypos = 125;
            foreach (string x in klantlines)
            {
                drawer2.DrawString(x, mainfont, XBrushes.Black, new XPoint(50, klantypos));
                drawer2.DrawString(x, bold, XBrushes.Black, new XPoint(300, klantypos));
                klantypos += 15;
            }
            klantypos += 10;
            drawer2.DrawString(
                $"Tel: {klant.Telefoon}",
                mainfont,
                XBrushes.Black,
                new XPoint(50, klantypos)
            );
            klantypos += 5;
            drawer2.DrawString(
                $"Tel: {klant.NotitiesContactpersoon}",
                bold,
                XBrushes.Black,
                new XPoint(300, klantypos)
            );
            klantypos += 10;
            drawer2.DrawString(
                $"Mobiel: Fix me later",
                mainfont,
                XBrushes.Black,
                new XPoint(50, klantypos)
            );
            klantypos += 10;

            //Table
            drawer2.DrawLine(pen, 30, klantypos, 550, klantypos);
            klantypos += 25;
            drawer2.DrawString("Omschrijving", bold, XBrushes.Black, new XPoint(50, klantypos));
            drawer2.DrawString("Aantal", bold, XBrushes.Black, new XPoint(400, klantypos));
            klantypos += 20;
            foreach (OrderVlaggenEnMastenRegelsModel x in regels)
            {
                drawer2.DrawString(
                    x.Omschrijving,
                    mainfont,
                    XBrushes.Black,
                    new XPoint(50, klantypos)
                );
                drawer2.DrawString(
                    x.Hoeveelheid.ToString(),
                    mainfont,
                    XBrushes.Black,
                    new XPoint(400, klantypos)
                );
                klantypos += 15;
            }
            klantypos += 5;
            drawer2.DrawLine(pen, 30, klantypos, 550, klantypos);
            klantypos += 25;
            drawer2.DrawString(
                $"Notities: {order.Notities}",
                mainfont,
                XBrushes.Black,
                new XPoint(50, klantypos)
            );
            klantypos += 15;
            drawer2.DrawString(
                $"Referentie: Fix me",
                mainfont,
                XBrushes.Black,
                new XPoint(50, klantypos)
            );
            klantypos += 30;

            //Bottom section
            drawer2.DrawRectangle(thinpen, null, 30, klantypos, 260, 20);
            drawer2.DrawString(
                $"Order datum: {order.Orderdatum.ToString("dd/MM/yyyy")}",
                mainfont,
                XBrushes.Black,
                new XPoint(40, klantypos + 15)
            );
            drawer2.DrawRectangle(thinpen, null, 300, klantypos, 260, 20);
            drawer2.DrawString(
                $"Geplande leverdatum: {order.Afleverdatum.ToString("dd/MM/yyyy")}",
                mainfont,
                XBrushes.Black,
                new XPoint(310, klantypos + 15)
            );
            klantypos += 30;
            drawer2.DrawRectangle(thinpen, null, 30, klantypos, 260, 100);
            drawer2.DrawString(
                "Handtekening voor akkoord levering ",
                mainfont,
                XBrushes.Black,
                new XPoint(40, klantypos + 15)
            );
            drawer2.DrawString(
                "(Naam en Handtekening svp)",
                small,
                XBrushes.Black,
                new XPoint(180, klantypos + 90)
            );
            drawer2.DrawRectangle(thinpen, null, 300, klantypos, 260, 70);
            drawer2.DrawString(
                "Volledig afgewerkt d.d.:",
                mainfont,
                XBrushes.Black,
                new XPoint(310, klantypos + 15)
            );
            klantypos += 80;
            drawer2.DrawRectangle(thinpen, null, 300, klantypos, 260, 20);
            drawer2.DrawString(
                "Factuurnummer: ",
                mainfont,
                XBrushes.Black,
                new XPoint(310, klantypos + 15)
            );
            #endregion

            List<byte[]> result = new();

            using var stream1 = new MemoryStream();
            {
                document.Save(stream1, false);
                result.Add(stream1.ToArray());
            }
            using var stream2 = new MemoryStream();
            {
                document2.Save(stream2, false);
                result.Add(stream2.ToArray());
            }
            return result;
        }

        //Makes the PDFs for the printed flag orders
        public List<byte[]> OrderBedrukteVlaggenToPDF(
            KlantModel klant,
            OrderBedrukteVlaggenModel order,
            List<OrderBedrukteVlaggenRegelsModel> regels
        )
        {
            #region Pakbon
            PdfDocument document = new();
            document.Info.Title = "Order Geprinte Vlag - Pakbon";
            var mainPage = document.AddPage();
            var drawer = XGraphics.FromPdfPage(mainPage);

            //Title
            drawer.DrawString("Pakbon", title, XBrushes.Black, new XPoint(50, 50));
            drawer.DrawString(
                $"Datum: {(order.Orderdatum.HasValue ? order.Orderdatum.Value.ToString("dd/MM/yyyy") : "N/A")}",
                mainfont,
                XBrushes.Black,
                new XPoint(50, 80)
            );
            //KlantenInfo
            drawer.DrawString($"{klant.Naam}", mainfont, XBrushes.Black, new XPoint(50, 120));
            drawer.DrawString(
                $"{klant.Adres}, {klant.Woonplaats} {klant.Postcode}",
                mainfont,
                XBrushes.Black,
                new XPoint(50, 140)
            );
            drawer.DrawString(
                $"Tel: {klant.Telefoon}",
                mainfont,
                XBrushes.Black,
                new XPoint(300, 120)
            );
            drawer.DrawString(
                $"T.A.V. {klant.Contactpersoon}",
                mainfont,
                XBrushes.Black,
                new XPoint(300, 140)
            );
            //The other upper stuff
            drawer.DrawString(
                $"Ordernummer: {order.Ordernummer}",
                mainfont,
                XBrushes.Black,
                new XPoint(50, 170)
            );
            drawer.DrawString(
                $"Hierbij ontvangt u de door u bestelde goederen.",
                mainfont,
                XBrushes.Black,
                new XPoint(50, 200)
            );
            drawer.DrawString(
                $"Geleverd volgens uw opdracht d.d. {order.Afleverdatum}",
                mainfont,
                XBrushes.Black,
                new XPoint(50, 220)
            );
            //table head
            drawer.DrawString($"Afmeting", bold, XBrushes.Black, new XPoint(50, 260));
            drawer.DrawString($"Omschrijving", bold, XBrushes.Black, new XPoint(120, 260));
            drawer.DrawString($"Aantal", bold, XBrushes.Black, new XPoint(450, 260));
            drawer.DrawLine(pen, 30, 270, 550, 270);
            int ypos = 290;
            foreach (OrderBedrukteVlaggenRegelsModel x in regels)
            {
                drawer.DrawString(x.Formaat, mainfont, XBrushes.Black, new XPoint(50, ypos));
                drawer.DrawString(x.Type, mainfont, XBrushes.Black, new XPoint(120, ypos));
                drawer.DrawString(
                    x.Hoeveelheid.ToString(),
                    mainfont,
                    XBrushes.Black,
                    new XPoint(450, ypos)
                );
                ypos += 20;
            }
            ypos += 20;
            drawer.DrawString(
                $"Notities: {order.Notities}",
                mainfont,
                XBrushes.Black,
                new XPoint(50, ypos)
            );
            #endregion

            #region Confectiebon
            PdfDocument document2 = new();
            document.Info.Title = "Order Geprinte Vlag - Confectiebon";
            var mainPage2 = document2.AddPage();
            var drawer2 = XGraphics.FromPdfPage(mainPage2);

            XColor gray = XColor.FromArgb(192, 192, 192, 192);
            var brush = new XSolidBrush(gray);
            var small = new XFont("Arial", 9, XFontStyle.Bold);
            //KlantenInfo
            drawer2.DrawString($"{klant.Naam}", mainfont, XBrushes.Black, new XPoint(50, 50));
            drawer2.DrawString(
                $"{klant.Adres}, {klant.Woonplaats} {klant.Postcode}",
                mainfont,
                XBrushes.Black,
                new XPoint(50, 70)
            );
            drawer2.DrawString(
                $"Tel: {klant.Telefoon}",
                mainfont,
                XBrushes.Black,
                new XPoint(50, 90)
            );
            drawer2.DrawString(
                $"T.A.V. {klant.Contactpersoon}",
                mainfont,
                XBrushes.Black,
                new XPoint(50, 110)
            );

            //Orderno
            drawer2.DrawRectangle(brush, 230, 40, 90, 17);
            drawer2.DrawRectangle(thinpen, 230, 40, 90, 50);
            drawer2.DrawString($"Orderno.", bold, XBrushes.Black, new XPoint(240, 53));
            drawer2.DrawString(
                $"{order.Ordernummer}",
                mainfont,
                XBrushes.Black,
                new XPoint(240, 73)
            );

            //Planningconfectie
            drawer2.DrawRectangle(brush, 330, 40, 110, 17);
            drawer2.DrawRectangle(thinpen, 330, 40, 110, 50);
            drawer2.DrawString($"Planningcon.", bold, XBrushes.Black, new XPoint(340, 53));
            drawer2.DrawString(
                $"{order.ProduktieKlaar}",
                mainfont,
                XBrushes.Black,
                new XPoint(340, 73)
            );

            //Aflever
            drawer2.DrawRectangle(brush, 450, 40, 110, 17);
            drawer2.DrawRectangle(thinpen, 450, 40, 110, 50);
            drawer2.DrawString($"Aflever", bold, XBrushes.Black, new XPoint(460, 53));
            drawer2.DrawString($"{order.Afleverdatum}", bold, XBrushes.Black, new XPoint(460, 73));

            //OrderInfo
            drawer2.DrawRectangle(brush, 230, 100, 330, 25);
            drawer2.DrawRectangle(thinpen, 230, 100, 330, 200);
            drawer2.DrawString($"OrderInfo", bold, XBrushes.Black, new XPoint(240, 113));
            drawer2.DrawString(
                $"Naam: {order.NaamVlag}",
                mainfont,
                XBrushes.Black,
                new XPoint(240, 143)
            );
            drawer2.DrawString(
                $"Referntie thing: fix me later",
                mainfont,
                XBrushes.Black,
                new XPoint(240, 158)
            );
            drawer2.DrawString(
                $"Afbeelding: {regels[0].Afbeelding}",
                mainfont,
                XBrushes.Black,
                new XPoint(240, 178)
            );
            drawer2.DrawString(
                $"Materiaal: {order.Materiaal}",
                mainfont,
                XBrushes.Black,
                new XPoint(240, 198)
            );
            drawer2.DrawString(
                $"Kleuren: {regels[0].Kleuren}",
                mainfont,
                XBrushes.Black,
                new XPoint(240, 218)
            );
            drawer2.DrawString(
                $"Aantal: {regels[0].Hoeveelheid}",
                mainfont,
                XBrushes.Black,
                new XPoint(240, 238)
            );
            drawer2.DrawString(
                $"Afmeting: {regels[0].Formaat}",
                mainfont,
                XBrushes.Black,
                new XPoint(240, 258)
            );

            //OrderStatus
            drawer2.DrawRectangle(brush, 50, 120, 170, 17);
            drawer2.DrawRectangle(thinpen, 50, 120, 170, 50);
            drawer2.DrawString($"OrderStatus", bold, XBrushes.Black, new XPoint(60, 133));
            drawer2.DrawRectangle(thinpen, 60, 143, 20, 20);
            drawer2.DrawString(
                $"ORDERLOO {order.Orderdatum}",
                bold,
                XBrushes.Black,
                new XPoint(85, 158)
            );

            //Opmerking
            var rect = new XRect(60, 213, 150, 100);
            var rect2 = new XRect(60, 323, 150, 100);
            drawer2.DrawRectangle(brush, 50, 180, 170, 25);
            drawer2.DrawRectangle(thinpen, 50, 180, 170, 210);
            drawer2.DrawString($"Opmerking", bold, XBrushes.Black, new XPoint(60, 193));
            var tf = new XTextFormatter(drawer2);
            tf.Alignment = XParagraphAlignment.Left;
            tf.DrawString($"{order.NotitiesInkoop}", bold, XBrushes.Black, rect);
            tf.DrawString("OPmerkingbevestigin haegjsahfgj", bold, XBrushes.Black, rect2);

            //Labels
            drawer2.DrawRectangle(brush, 230, 310, 70, 25);
            drawer2.DrawRectangle(thinpen, 230, 310, 70, 80);
            drawer2.DrawString($"Labels", bold, XBrushes.Black, new XPoint(240, 323));
            drawer2.DrawString(order.Label, title, XBrushes.Black, new XPoint(250, 363));

            //Confectie
            drawer2.DrawRectangle(brush, 310, 310, 250, 25);
            drawer2.DrawRectangle(thinpen, 310, 310, 250, 80);
            drawer2.DrawString($"Confectie", bold, XBrushes.Black, new XPoint(320, 323));
            drawer2.DrawString($"Naam: ", mainfont, XBrushes.Black, new XPoint(320, 348));
            drawer2.DrawLine(thinpen, 360, 348, 480, 348);
            drawer2.DrawString($"Datum: ", mainfont, XBrushes.Black, new XPoint(320, 363));
            drawer2.DrawLine(thinpen, 360, 365, 480, 365);
            drawer2.DrawRectangle(thinpen, 320, 370, 15, 15);
            drawer2.DrawString($"Geen confectie", mainfont, XBrushes.Black, new XPoint(340, 382));
            drawer2.DrawLine(thinpen, 490, 368, 550, 368);
            drawer2.DrawString($"Aantal", mainfont, XBrushes.Black, new XPoint(500, 382));

            //Confectietekening
            var rect3 = new XRect(60, 430, 230, 230);
            drawer2.DrawRectangle(brush, 50, 400, 250, 25);
            drawer2.DrawRectangle(thinpen, 50, 400, 250, 270);
            drawer2.DrawString($"Afwerking", bold, XBrushes.Black, new XPoint(60, 413));
            tf.DrawString($"{order.Afwerking}", bold, XBrushes.Black, rect3);

            //Stickers
            drawer2.DrawRectangle(brush, 310, 400, 100, 25);
            drawer2.DrawRectangle(thinpen, 310, 400, 100, 90);
            drawer2.DrawString($"Stickers", bold, XBrushes.Black, new XPoint(320, 413));
            drawer2.DrawString($"{klant.Naam}", small, XBrushes.Black, new XPoint(315, 433));
            drawer2.DrawString($"{order.NaamVlag}", small, XBrushes.Black, new XPoint(315, 448));
            drawer2.DrawString($"{regels[0].Formaat}", small, XBrushes.Black, new XPoint(315, 465));

            //Geleverd
            drawer2.DrawRectangle(brush, 310, 500, 100, 25);
            drawer2.DrawRectangle(thinpen, 310, 500, 100, 80);
            drawer2.DrawString($"Geleverd", bold, XBrushes.Black, new XPoint(320, 513));
            drawer2.DrawString($"Aantal", mainfont, XBrushes.Black, new XPoint(320, 570));
            drawer2.DrawLine(thinpen, 320, 575, 400, 575);

            //Order Afgewerkt
            drawer2.DrawRectangle(brush, 310, 590, 100, 25);
            drawer2.DrawRectangle(thinpen, 310, 590, 100, 80);
            drawer2.DrawString($"Order Afgewerkt", bold, XBrushes.Black, new XPoint(313, 603));
            drawer2.DrawRectangle(thinpen, 320, 625, 20, 20);
            drawer2.DrawString($"Datum", mainfont, XBrushes.Black, new XPoint(320, 660));
            drawer2.DrawLine(thinpen, 320, 665, 400, 665);

            //Verpakking
            drawer2.DrawRectangle(brush, 420, 400, 140, 25);
            drawer2.DrawRectangle(thinpen, 420, 400, 140, 100);
            drawer2.DrawString($"Verpakking", bold, XBrushes.Black, new XPoint(430, 413));
            drawer2.DrawString(
                $"{order.Verpakking}",
                mainfont,
                XBrushes.Black,
                new XPoint(430, 448)
            );

            //Levering
            drawer2.DrawRectangle(brush, 420, 510, 140, 25);
            drawer2.DrawRectangle(thinpen, 420, 510, 140, 160);
            drawer2.DrawString($"Levering", bold, XBrushes.Black, new XPoint(430, 523));
            drawer2.DrawString($"GEBELD:", mainfont, XBrushes.Black, new XPoint(430, 660));
            drawer2.DrawLine(thinpen, 430, 665, 550, 665);

            //Factuur
            drawer2.DrawRectangle(brush, 50, 680, 140, 25);
            drawer2.DrawRectangle(thinpen, 50, 680, 140, 70);
            drawer2.DrawString($"Factuur", bold, XBrushes.Black, new XPoint(60, 693));

            //Combinatie
            drawer2.DrawRectangle(brush, 200, 680, 360, 25);
            drawer2.DrawRectangle(thinpen, 200, 680, 360, 70);
            drawer2.DrawString($"Combinatie", bold, XBrushes.Black, new XPoint(210, 693));
            drawer2.DrawRectangle(thinpen, 210, 710, 20, 20);
            drawer2.DrawString(
                $"LET OP: DEZE LEVERING COMBINEREN",
                bold,
                XBrushes.Black,
                new XPoint(240, 720)
            );
            #endregion

            List<byte[]> result = new();

            using var stream1 = new MemoryStream();
            {
                document.Save(stream1, false);
                result.Add(stream1.ToArray());
            }
            using var stream2 = new MemoryStream();
            {
                document.Save(stream2, false);
                result.Add(stream2.ToArray());
            }

            return result;
        }

        //Makes the PDF for the renting contract
        public byte[] HuurContractToPDF(
            KlantModel klant,
            HuurcontractModel contract,
            List<HuurcontractRegelsModel> regels
        )
        {
            PdfDocument document = new();
            document.Info.Title = "Offerte Bedrukte Vlaggen";
            var mainPage = document.AddPage();
            var drawer = XGraphics.FromPdfPage(mainPage);

            //Title
            drawer.DrawString("Huurcontract", title, XBrushes.Black, new XPoint(50, 50));
            drawer.DrawString(
                $"Datum: {contract.Orderdatum}",
                mainfont,
                XBrushes.Black,
                new XPoint(50, 80)
            );
            //KlantenInfo
            drawer.DrawString($"{klant.Naam}", mainfont, XBrushes.Black, new XPoint(50, 120));
            drawer.DrawString(
                $"{klant.Adres}, {klant.Woonplaats} {klant.Postcode}",
                mainfont,
                XBrushes.Black,
                new XPoint(50, 150)
            );
            drawer.DrawString(
                $"Telefoon: {klant.Telefoon}",
                mainfont,
                XBrushes.Black,
                new XPoint(300, 120)
            );
            drawer.DrawString(
                $"Mobiel: {klant.Telefoon}",
                mainfont,
                XBrushes.Black,
                new XPoint(300, 150)
            );
            drawer.DrawString(
                $"T.A.V. {klant.Contactpersoon}",
                mainfont,
                XBrushes.Black,
                new XPoint(300, 180)
            );
            //Little text section
            //(I'm sorry for this line but it's better than multilining it)
            drawer.DrawString(
                $"Huurperiode van {contract.HurenVanaf?.ToString("dd/MM/yyyy") ?? "N/A"} tot {contract.HurenTot?.ToString("dd/MM/yyyy") ?? "N/A"}",
                big,
                XBrushes.Black,
                new XPoint(50, 230)
            );
            //Upper table
            drawer.DrawString($"Aantal", mainfont, XBrushes.Black, new XPoint(50, 260));
            drawer.DrawString($"Omschrijving", mainfont, XBrushes.Black, new XPoint(150, 260));
            drawer.DrawString($"Prijs", mainfont, XBrushes.Black, new XPoint(450, 260));
            drawer.DrawString($"Totaal", mainfont, XBrushes.Black, new XPoint(500, 260));
            drawer.DrawLine(pen, 30, 270, 550, 270);

            //Actual table (aiaiai)
            int yposition = 290;
            foreach (HuurcontractRegelsModel x in regels)
            {
                drawer.DrawString(
                    x.Hoeveelheid.ToString(),
                    mainfont,
                    XBrushes.Black,
                    new XPoint(60, yposition)
                );
                drawer.DrawString(
                    x.Omschrijving,
                    mainfont,
                    XBrushes.Black,
                    new XPoint(150, yposition)
                );
                drawer.DrawString(
                    x.Prijs?.ToString("0.00") ?? "None",
                    mainfont,
                    XBrushes.Black,
                    new XPoint(450, yposition)
                );
                string totaal = ((x.Hoeveelheid ?? 0) * (x.Prijs ?? 0)).ToString("0.00");
                drawer.DrawString(totaal, mainfont, XBrushes.Black, new XPoint(500, yposition));
                yposition += 20;
            }

            //Makes the square with the address
            drawer.DrawLine(thinpen, 425, yposition, 550, yposition);
            drawer.DrawRectangle(thinpen, null, 30, yposition, 260, 100);
            int specialy = yposition;
            specialy += 15;
            string[] address = new string[]
            {
                $"{klant.FactuurNaam}",
                $"T.A.V. {klant.FactuurContactpersoon}",
                $"{klant.FactuurAdres}, {klant.FactuurWoonplaats} {klant.FactuurPostcode}",
                $"Telefoon: {klant.Telefoon}",
            };
            drawer.DrawString("Afleveradres", bold, XBrushes.Black, new XPoint(35, specialy));
            specialy += 15;
            foreach (string x in address)
            {
                drawer.DrawString(x, mainfont, XBrushes.Black, new XPoint(35, specialy));
                specialy += 15;
            }

            //Back to the table
            yposition += 20;
            drawer.DrawString($"Netto:", mainfont, XBrushes.Black, new XPoint(450, yposition));
            decimal total = 0;
            foreach (HuurcontractRegelsModel x in regels)
            {
                total += ((x.Hoeveelheid ?? 0) * (decimal)(x.Prijs ?? 0));
            }
            drawer.DrawString(
                total.ToString("0.00"),
                mainfont,
                XBrushes.Black,
                new XPoint(500, yposition)
            );
            yposition += 20;
            drawer.DrawString(
                $"BTW: {contract.BTW?.ToString("0.00") ?? ""}",
                mainfont,
                XBrushes.Black,
                new XPoint(330, yposition)
            );
            drawer.DrawString($"BTW bedrag:", mainfont, XBrushes.Black, new XPoint(420, yposition));
            decimal btwbedrag = total * (decimal)contract.BTW / 100;
            drawer.DrawString(
                btwbedrag.ToString("0.00"),
                mainfont,
                XBrushes.Black,
                new XPoint(500, yposition)
            );
            yposition += 20;
            drawer.DrawLine(thinpen, 425, yposition, 550, yposition);
            yposition += 20;
            drawer.DrawString($"Totaal:", mainfont, XBrushes.Black, new XPoint(450, yposition));
            decimal btwtotaal = total + btwbedrag;
            drawer.DrawString(
                btwtotaal.ToString("0.00"),
                mainfont,
                XBrushes.Black,
                new XPoint(500, yposition)
            );
            yposition += 30;

            //Footer
            int ydetails = 580;
            string[] details = new string[]
            {
                $"Referentie: Fix me later",
                $"Opmerking: {contract.Notities}",
                $"Betaling: {contract.Betaling}",
                $"Bij bevestiging van deze offerte graag aflever adres controleren / aanvullen.",
                $"De van toepassing zijnde leveringsvoorwaarden worden u op verzoek toegezonden.",
            };
            foreach (string x in details)
            {
                drawer.DrawString(x, mainfont, XBrushes.Black, new XPoint(35, ydetails));
                ydetails += 20;
            }

            drawer.DrawRectangle(thinpen, null, 30, 700, 240, 100);
            string[] conditions = new string[]
            {
                "De verhuurprijzen zijn exclusief bezorg en/of plaatsingskosten",
                "Vermiste en/of niet te repareren vlaggen en masten zullen tegen ",
                "nieuwprijs inclusief huur over de afgesproken periode aan de",
                "huurder in rekening worden gebracht. Beschadigde en/of vuile",
                "vlaggen en masten zullen op kosten van de huurder gerepareerd en/of ",
                "gereinigd worden.",
                "De huurperiode gaat in op de dag van verzending of afhalen en eindigt ",
                "op de dag van terugkomst.",
            };
            int yconditons = 710;
            foreach (string x in conditions)
            {
                drawer.DrawString(x, small, XBrushes.Black, new XPoint(35, yconditons));
                yconditons += 10;
            }

            drawer.DrawRectangle(thinpen, null, 300, 700, 240, 100);
            drawer.DrawString(
                "Handtekening voor akkoord offerte:",
                mainfont,
                XBrushes.Black,
                new XPoint(305, 720)
            );
            drawer.DrawString(
                "Naam in blokletters.......................................",
                mainfont,
                XBrushes.Black,
                new XPoint(305, 790)
            );

            using var stream = new MemoryStream();
            {
                document.Save(stream, false);
                return stream.ToArray();
            }
        }

        //Makes the PDF for the invoice
        public byte[] FactuurToPDF(
            KlantModel klant,
            FactuurModel factuur,
            List<FactuurRegelsModel> regels
        )
        {
            PdfDocument document = new();
            document.Info.Title = "Factuur";
            var mainPage = document.AddPage();
            var drawer = XGraphics.FromPdfPage(mainPage);

            //Title
            drawer.DrawString("Factuur", title, XBrushes.Black, new XPoint(50, 50));

            //TopData
            drawer.DrawString("Klantadres:", bold, XBrushes.Black, new XPoint(50, 80));
            List<string> klantlines = new()
            {
                $"{klant.Naam}",
                $"T.A.V. {klant.Contactpersoon}",
                $"{klant.Adres}",
                $"{klant.Postcode} {klant.Woonplaats}",
            };
            int klantypos = 100;
            foreach (string x in klantlines)
            {
                drawer.DrawString(x, mainfont, XBrushes.Black, new XPoint(50, klantypos));
                klantypos += 15;
            }
            klantypos += 15;
            drawer.DrawString(
                $"Factuurnummer: {factuur.Factuurnummer}",
                mainfont,
                XBrushes.Black,
                new XPoint(50, klantypos)
            );
            drawer.DrawString(
                $"Factuurdatum: {factuur.Factuurdatum}",
                mainfont,
                XBrushes.Black,
                new XPoint(400, klantypos)
            );
            klantypos += 15;
            drawer.DrawString(
                $"Referentie: Please inshallah fix",
                mainfont,
                XBrushes.Black,
                new XPoint(30, klantypos)
            );
            drawer.DrawString(
                $"Vervaldatum: {factuur.Vervaldatum}",
                mainfont,
                XBrushes.Black,
                new XPoint(400, klantypos)
            );
            klantypos += 15;
            var borderColor = new XSolidBrush(XColor.FromArgb(192, 192, 192));
            var fillColor = new XPen(XColor.FromArgb(128, 128, 128), 5);
            drawer.DrawRectangle(fillColor, 30, klantypos, 550, 25);
            drawer.DrawRectangle(borderColor, 30, klantypos, 550, 25);
            klantypos += 15;

            //Table
            drawer.DrawString("Aantal", bold, XBrushes.Black, new XPoint(40, klantypos));
            drawer.DrawString("Omschrijving", bold, XBrushes.Black, new XPoint(100, klantypos));
            drawer.DrawString("Prijs per Stuk", bold, XBrushes.Black, new XPoint(400, klantypos));
            drawer.DrawString("Nettobedrag", bold, XBrushes.Black, new XPoint(500, klantypos));
            klantypos += 30;
            drawer.DrawString(
                "geleverd volgens offerte / orderbevestiging:",
                mainfont,
                XBrushes.Black,
                new XPoint(100, klantypos)
            );
            klantypos += 25;
            double totaalGeenBtw = 0;
            foreach (FactuurRegelsModel x in regels)
            {
                drawer.DrawString(
                    x.Hoeveelheid.ToString(),
                    mainfont,
                    XBrushes.Black,
                    new XPoint(40, klantypos)
                );
                drawer.DrawString(
                    x.Omschrijving,
                    mainfont,
                    XBrushes.Black,
                    new XPoint(100, klantypos)
                );
                drawer.DrawString(
                    x.Prijs?.ToString("0.00") ?? "",
                    mainfont,
                    XBrushes.Black,
                    new XPoint(400, klantypos)
                );
                string totaal = ((x.Prijs ?? 0) * (x.Hoeveelheid ?? 0)).ToString("0.00");
                drawer.DrawString(totaal, mainfont, XBrushes.Black, new XPoint(500, klantypos));
                totaalGeenBtw += ((x.Prijs ?? 0) * (x.Hoeveelheid ?? 0));
                klantypos += 15;
            }
            klantypos += 15;
            var borderColor2 = new XSolidBrush(XColor.FromArgb(254, 225, 222));
            var fillColor2 = new XPen(XColor.FromArgb(255, 0, 0), 3);
            drawer.DrawRectangle(fillColor2, 30, klantypos, 550, 80);
            drawer.DrawRectangle(borderColor2, 30, klantypos, 550, 80);
            klantypos += 15;
            drawer.DrawString(
                $"{factuur.Betaling}",
                mainfont,
                XBrushes.Black,
                new XPoint(40, klantypos)
            );
            drawer.DrawString(
                $"Totaalbedrag excl. BTW : €",
                mainfont,
                XBrushes.Black,
                new XPoint(350, klantypos)
            );
            drawer.DrawString(
                totaalGeenBtw.ToString("0.00"),
                mainfont,
                XBrushes.Black,
                new XPoint(500, klantypos)
            );
            klantypos += 15;
            drawer.DrawString(
                $"Uw betaling graag onder vermelding van: {factuur.Factuurnummer}",
                mainfont,
                XBrushes.Black,
                new XPoint(40, klantypos)
            );
            drawer.DrawString(
                $"BTW {(factuur.BTW?.ToString("0.00") ?? "")}%: €",
                mainfont,
                XBrushes.Black,
                new XPoint(410, klantypos)
            );
            double btwnetto = totaalGeenBtw * factuur.BTW.Value / 100;
            drawer.DrawString(
                btwnetto.ToString("0.00"),
                mainfont,
                XBrushes.Black,
                new XPoint(500, klantypos)
            );
            klantypos += 15;
            drawer.DrawString(
                "IBAN: NL12 INGB 1234567890 ",
                bold,
                XBrushes.Black,
                new XPoint(40, klantypos)
            );
            drawer.DrawLine(thinpen, 500, klantypos - 10, 570, klantypos - 10);
            klantypos += 15;
            drawer.DrawString(
                "Totaal te voldoen: €",
                bold,
                XBrushes.Black,
                new XPoint(380, klantypos)
            );
            double final = btwnetto + totaalGeenBtw;
            drawer.DrawString(
                $"{final.ToString("0.00")}",
                bold,
                XBrushes.Black,
                new XPoint(500, klantypos)
            );
            drawer.DrawString(
                "Totaal te voldoen: €",
                bold,
                XBrushes.Black,
                new XPoint(380, klantypos)
            );
            drawer.DrawString(
                "Swift / bic: INGBNL2U",
                small,
                XBrushes.Black,
                new XPoint(40, klantypos)
            );
            klantypos += 15;
            drawer.DrawString(
                "BTW nr: NL1234.12.123.B01",
                small,
                XBrushes.Black,
                new XPoint(40, klantypos)
            );
            klantypos += 20;
            drawer.DrawString(
                "Levering geschiedt volgens onze leverings- en betalingsvoorwaarden. ",
                small,
                XBrushes.Black,
                new XPoint(40, klantypos)
            );
            klantypos += 15;
            drawer.DrawString(
                "Geleverde goederen blijven tot volledige en definitieve betaling ons eigendom.",
                small,
                XBrushes.Black,
                new XPoint(40, klantypos)
            );

            using var stream = new MemoryStream();
            {
                document.Save(stream, false);
                return stream.ToArray();
            }
        }

        //Makes the PDF for the reminder
        public byte[] HerinneringToPDF(KlantModel klant, HerinneringModel herinnering)
        {
            PdfDocument document = new();
            document.Info.Title = "Herinnering";
            var mainPage = document.AddPage();
            var drawer = XGraphics.FromPdfPage(mainPage);

            XFont title = new XFont("Verdana", 18, XFontStyle.Bold);
            XFont mainfont = new XFont("Verdana", 12, XFontStyle.Regular);
            XFont smalltitle = new XFont("Verdana", 14, XFontStyle.Bold);
            XFont bold = new XFont("Verdana", 12, XFontStyle.Bold);

            //Title
            drawer.DrawString("Herinnering", title, XBrushes.Black, new XPoint(50, 50));
            drawer.DrawString(
                $"Datum: {(herinnering.Herinneringdatum?.ToString("dd/MM/yyyy") ?? "N/A")}",
                mainfont,
                XBrushes.Black,
                new XPoint(50, 80)
            );
            //KlantenInfo
            drawer.DrawString($"{klant.Naam}", mainfont, XBrushes.Black, new XPoint(50, 120));
            drawer.DrawString(
                $"{klant.Adres}, {klant.Woonplaats} {klant.Postcode}",
                mainfont,
                XBrushes.Black,
                new XPoint(50, 150)
            );
            drawer.DrawString(
                $"Tel: {klant.Telefoon}",
                mainfont,
                XBrushes.Black,
                new XPoint(300, 120)
            );
            drawer.DrawString(
                $"T.A.V. {klant.Contactpersoon}",
                mainfont,
                XBrushes.Black,
                new XPoint(300, 150)
            );
            //Onderwerp
            drawer.DrawString($"Onderwerp", smalltitle, XBrushes.Black, new XPoint(50, 190));

            string text =
                "Beste klant,\r\n"
                + "Door een fout in het systeem, zijn alle orders na 04/05/2025 van het systeem verwijderd.\r\n"
                + "Indien u een order heeft geplaatst na deze datum, gelieve die order weer te plaatsen.\r\n"
                + "Onze excuses voor het ongemak.\r\n\r\n"
                + "Groeten,\r\n"
                + "Directie";

            // Define the text rectangle
            XRect textRect = new XRect(50, 210, 500, 700);

            // Draw wrapped text
            var tf = new XTextFormatter(drawer);
            tf.Alignment = XParagraphAlignment.Left;
            tf.DrawString(text, mainfont, XBrushes.Black, textRect);

            //Footer
            drawer.DrawString(
                $"Totaal openstaand bedrag van deze herinnering: ",
                bold,
                XBrushes.Black,
                new XPoint(130, 770)
            );
            drawer.DrawString($"24.50", bold, XBrushes.Black, new XPoint(410, 770));
            drawer.DrawString(
                $"Uw betaling graag met vermelding van factuurnummer op IBAN: 1234567890",
                bold,
                XBrushes.Black,
                new XPoint(70, 790)
            );

            using var stream = new MemoryStream();
            {
                document.Save(stream, false);
                return stream.ToArray();
            }
        }
    }
}
