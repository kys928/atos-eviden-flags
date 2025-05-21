using AtosEvidenFlags.BLL.DTO;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;

namespace AtosEvidenFlags.BLL.Services
{
    public class PDFService : IPDFService
    {
        #region Setup

        XFont title = new XFont("Arial", 20, XFontStyle.Bold);
        XFont mainfont = new XFont("Arial", 12, XFontStyle.Regular);
        XFont bold = new XFont("Arial", 12, XFontStyle.Bold);

        XPen pen = new XPen(XColors.Black, 3);
        XPen thinpen = new XPen(XColors.Black, 2.5);
        #endregion
        public byte[] PrijsopgaveVlaggenEnMastenToPDF(
            KlantDTO klant,
            PrijsopgaveVlaggenEnMastenDTO prijsopgave,
            List<ArtikelDTO> artikelen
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
            foreach (ArtikelDTO x in artikelen)
            {
                drawer.DrawString(
                    x.Aantal.ToString(),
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
                string formattedPrijs = x.Prijs?.ToString("0.00") ?? "0.00";
                drawer.DrawString(
                    formattedPrijs,
                    mainfont,
                    XBrushes.Black,
                    new XPoint(450, yposition)
                );
                string formattedTotaal = (x.Aantal * x.Prijs)?.ToString("0.00") ?? "0.00";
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
            foreach (ArtikelDTO x in artikelen)
            {
                total += (x.Prijs ?? 0m) * (x.Aantal ?? 0);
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
    }
}
