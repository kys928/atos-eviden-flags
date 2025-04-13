using AtosEvidenFlags.BLL.Interfaces.TestingInterfaces;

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
            await _clientService!.CreateClientAsync(
                name: "John",
                address: "Main Street",
                residence: "Amsterdam",
                postcode: "1234AB",
                phoneNumber: "0123456789",
                fax: "9876543210",
                email: "test@example.com",
                contactPerson: "Jane",
                BTWNumber: "NL123456789B01",
                notes: "All good",
                debitNumber: 1001,
                nameOnInvoice: "John Invoice",
                invoiceAddress: "Invoice Street",
                invoiceResidence: "Utrecht",
                invoicePostcode: "5678CD",
                invoiceContactPerson: "Janet",
                notesContactPerson: "Good contact",
                foundIn: "Google",
                invoiceEmail: "invoice@example.com",
                blocked: "No"
            );
        }

        // Test that ensures property can't be over valid length
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public async Task CreateClientAsync_WithTooLongName_ThrowsArgumentException()
        {
            await _clientService!.CreateClientAsync(
                // Creates a string of 51 Xs, the limit is 50
                name: new string('x', 51),
                address: "Main Street",
                residence: "Amsterdam",
                postcode: "1234AB",
                phoneNumber: "0123456789",
                fax: "9876543210",
                email: "test@example.com",
                contactPerson: "Jane",
                BTWNumber: "NL123456789B01",
                notes: "All good",
                debitNumber: 1001,
                nameOnInvoice: "John Invoice",
                invoiceAddress: "Invoice Street",
                invoiceResidence: "Utrecht",
                invoicePostcode: "5678CD",
                invoiceContactPerson: "Janet",
                notesContactPerson: "Good contact",
                foundIn: "Google",
                invoiceEmail: "invoice@example.com",
                blocked: "No"
            );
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
