using System;
using AtosEvidenFlags.BLL;
using AtosEvidenFlags.BLL.Interfaces.TestingInterfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AtosEvidenFlags.MSTests
{
    [TestClass]
    public class ClientTests
    {
        private IClientManager _clientManager;
        private ClientService _clientService;

        [TestInitialize]
        public void Setup()
        {
            _clientManager = new ClientManager();
            _clientService = new ClientService(_clientManager);
        }

        [TestMethod]
        public async Task GetClientInfoAsync_ReturnsCorrectClient()
        {
            // Arrange
            var clientId = 1001; // This should match one of the Debiteurnummer values in your ClientManager
            var expectedName = "John Doe";

            // Act
            var result = await _clientService.GetClientInfoAsync(clientId);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(expectedName, result.Naam);
        }

        [TestMethod]
        public async Task CreateClientAsync_WithValidClient_DoesNotThrow()
        {
            await _clientService.CreateClientAsync(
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

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public async void CreateClientAsync_WithTooLongName_ThrowsArgumentException()
        {
            await _clientService.CreateClientAsync(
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
    }
}
