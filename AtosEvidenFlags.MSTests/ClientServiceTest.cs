using System;
using AtosEvidenFlags.BLL;
using AtosEvidenFlags.BLL.Interfaces.TestingInterfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AtosEvidenFlags.MSTests
{
    [TestClass]
    public class ClientTests
    {
        private static IClientManager _clientManager = new IClientManager();
        private ClientService _clientService = new ClientService(_clientManager);

        [TestInitialize]
        public void Setup() { }

        [TestMethod]
        public void ReturnClientInfoAsync_ReturnsNames() { }

        [TestMethod]
        public void CreateClientAsync_WithValidClient_ReturnsTrue()
        {
            // Arrange
            // Act
            var result = _clientService.CreateClientAsync(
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

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void CreateClientAsync_WithTooLongName_ThrowsArgumentException()
        {
            // Act
            _clientService.CreateClientAsync(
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
