namespace AtosEvidenFlags.UnitTests;

public class ClientTest
{
    ClientManager clientManager;
    private readonly ClientService _clientService;

    public ClientTest()
    {
        clientManager = new ClientManager();
        _clientService = new ClientService();
    }

    [Fact]
    public void CreateClientAsync_WithValidClient_ReturnsTrue()
    {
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

        Assert.True(result);
    }

    [Fact]
    public void CreateClientAsync_WithTooLongName_ThrowsArgumentException()
    {
        string stringOf51Chars = new string('x', 51); // Assume MaxLength = 50 in KlantModel

        Assert.Throws<ArgumentException>(
            () =>
                _clientService.CreateClientAsync(
                    name: stringOf51Chars,
                    address: "Main Street",
                    residence: "qwertyuiopasdfghjklxvbnmqwertyuiopasdfghjklxvbnmqertyuiopasdfghjklzxcvbnm",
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
                )
        );
    }
}
