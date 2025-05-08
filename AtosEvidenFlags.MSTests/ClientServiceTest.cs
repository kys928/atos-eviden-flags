using AtosEvidenFlags.BLL.Interfaces.TestingInterfaces;
using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.MSTests
{
    [TestClass]
    public class ClientTests
    {
        private IClientManager? _clientManager;
        private ClientService? _clientService;

        [TestInitialize]
        public void Setup()
        {
            _clientManager = new ClientManager();
            _clientService = new ClientService(_clientManager);
        }

        // Test for creating a client with valid properties
        [TestMethod]
        public async Task CreateClientAsync_WithValidClient_DoesNotThrow()
        {
            KlantModel client = new KlantModel
            {
                Naam = "John",
                Adres = "Main Street",
                Woonplaats = "Amsterdam",
                Postcode = "1234AB",
                Telefoon = "0123456789",
                Fax = "9876543210",
                EmailAdres = "test@example.com",
                Contactpersoon = "Jane",
                BTWnummer = "NL123456789B01",
                Notities = "All good",
                Debiteurnummer = 1001,
                FactuurNaam = "John Invoice",
                FactuurAdres = "Invoice Street",
                FactuurWoonplaats = "Utrecht",
                FactuurPostcode = "5678CD",
                FactuurContactpersoon = "Janet",
                NotitiesContactpersoon = "Good contact",
                GevondenIn = "Google",
                FactuurEmail = "invoice@example.com",
                Geblokkeerd = "No",
            };

            await _clientService!.CreateClientAsync(client);
        }

        // Test that ensures property can't be over valid length
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public async Task CreateClientAsync_WithTooLongName_ThrowsArgumentException()
        {
            KlantModel client = new KlantModel
            {
                Naam = new string('x', 51),
                Adres = "Main Street",
                Woonplaats = "Amsterdam",
                Postcode = "1234AB",
                Telefoon = "0123456789",
                Fax = "9876543210",
                EmailAdres = "test@example.com",
                Contactpersoon = "Jane",
                BTWnummer = "NL123456789B01",
                Notities = "All good",
                Debiteurnummer = 1001,
                FactuurNaam = "John Invoice",
                FactuurAdres = "Invoice Street",
                FactuurWoonplaats = "Utrecht",
                FactuurPostcode = "5678CD",
                FactuurContactpersoon = "Janet",
                NotitiesContactpersoon = "Good contact",
                GevondenIn = "Google",
                FactuurEmail = "invoice@example.com",
                Geblokkeerd = "No",
            };

            await _clientService!.CreateClientAsync(client);
        }

        // Test to return correct client
        [TestMethod]
        public async Task GetClientInfoAsync_WithExistentClientId_ReturnsCorrectClient()
        {
            // Arrange
            var clientId = 1;
            var expectedName = "John Doe";

            // Act
            var result = await _clientService!.GetClientInfoAsync(clientId);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(expectedName, result.Naam);
        }

        // Test for clientID nonexistent
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public async Task GetClientInfoAsync_WithNonExistentClientId_ThrowsArgumentException()
        {
            // Arrange
            var clientId = 10000;

            // Act
            var result = await _clientService!.GetClientInfoAsync(clientId);
        }

        // Test for Invalid clientID (negative clientID)
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public async Task GetClientInfoAsync_WithInvalidClientId_ThrowsInvalidOperationException()
        {
            // Arrange
            var clientId = -1;

            // Act
            var result = await _clientService!.GetClientInfoAsync(clientId);
        }
    }
}
