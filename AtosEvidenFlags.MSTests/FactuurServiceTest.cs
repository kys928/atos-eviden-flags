using AtosEvidenFlags.BLL.DTO;
using AtosEvidenFlags.BLL.Interfaces.TestingInterfaces;
using AtosEvidenFlags.BLL.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Threading.Tasks;

namespace AtosEvidenFlags.MSTests
{
    [TestClass]
    public class FactuurTests
    {
        private IFactuurManager? _factuurManager;
        private FactuurService? _factuurService;

        [TestInitialize]
        public void Setup()
        {
            _factuurManager = new FactuurManager();
            _factuurService = new FactuurService(_factuurManager);
        }

        [TestMethod]
        public async Task CreateFactuurAsync_WithValidData_DoesNotThrow()
        {
            await _factuurService!.CreateFactuurAsync(
                factuurnummer: 1002,
                order: 2002,
                huurcontract: 3002,
                klantId: 1,
                factuurdatum: new DateTime(2025, 5, 1),
                vervaldatum: new DateTime(2025, 5, 31),
                betaling: "Creditcard",
                btw: 21.0,
                geprint: true,
                digitaalGeprint: false,
                factuurAdres: "Invoice Street 2",
                factuurWoonplaats: "Rotterdam",
                factuurPostcode: "2000BB",
                factuurContactpersoon: "Alice Smith",
                factuurNaam: "Valid Invoice",
                factuurReferentie: "Ref-1002",
                factuurText: "Please pay within 30 days.",
                betaald: false,
                openstaandBedrag: 750.00m,
                emailAdres: "alice@example.com",
                contactpersoon: "Bob Smith",
                btwnummer: "NL123456789B02",
                verstuurd: false
            );
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public async Task CreateFactuurAsync_WithTooLongFactuurNaam_ThrowsArgumentException()
        {
            await _factuurService!.CreateFactuurAsync(
                factuurnummer: 1003,
                order: 2003,
                huurcontract: 3003,
                klantId: 1,
                factuurdatum: new DateTime(2025, 6, 1),
                vervaldatum: new DateTime(2025, 6, 30),
                betaling: "Contant",
                btw: 21.0,
                geprint: false,
                digitaalGeprint: true,
                factuurAdres: "Invoice Street 3",
                factuurWoonplaats: "Utrecht",
                factuurPostcode: "3000AC",
                factuurContactpersoon: "Bob Johnson",
                factuurNaam: new string('A', 51), // Exceeds max length if 50 is the limit.
                factuurReferentie: "Ref-1003",
                factuurText: "Invoice text here.",
                betaald: false,
                openstaandBedrag: 500.00m,
                emailAdres: "bob@example.com",
                contactpersoon: "Carol Johnson",
                btwnummer: "NL123456789B03",
                verstuurd: true
            );
        }

        [TestMethod]
        public async Task GetFactuurInfoAsync_WithExistentFactuurId_ReturnsCorrectFactuur()
        {
            int factuurId = 1;
            var result = await _factuurService!.GetFactuurInfoAsync(factuurId);
            Assert.IsNotNull(result);
            Assert.AreEqual(1001, result.Factuurnummer);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public async Task GetFactuurInfoAsync_WithNonExistentFactuurId_ThrowsArgumentException()
        {
            int factuurId = 10000;
            await _factuurService!.GetFactuurInfoAsync(factuurId);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public async Task GetFactuurInfoAsync_WithInvalidFactuurId_ThrowsInvalidOperationException()
        {
            int factuurId = -1;
            await _factuurService!.GetFactuurInfoAsync(factuurId);
        }
    }
}