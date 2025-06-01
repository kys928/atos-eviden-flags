using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AtosEvidenFlags.MSTests.Managers;
using AtosEvidenFlags.BLL.Interfaces.TestingInterfaces;
using AtosEvidenFlags.BLL.Services;
using AtosEvidenFlags.DAL.Models;

namespace AtosEvidenFlags.MSTests
{
    [TestClass]
    public class OrderFlagMastServiceTest
    {
        private IOrderFlagMastManager? _orderFlagMastManager;
        private OrderFlagMastService _orderFlagMastService;

        [TestInitialize]
        public void setup() {
            _orderFlagMastManager = new OrderFlagMastManager();
            _orderFlagMastService = new OrderFlagMastService(_orderFlagMastManager);
        }


        //Test for getting all orders with a valid client Id
        [TestMethod]
        public async Task GetAllOrdersWithExistingId() {
            await _orderFlagMastService.GetClientFlagMastOrders(1);
        }


        //Test for getting all orders with an invalid client Id
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public async Task GetAllOrdersWithInvalidId()
        {
            await _orderFlagMastService.GetClientFlagMastOrders(0);
        }


        //Test for creating an order with correct parameters
        [TestMethod]
        public async Task CreateOrderWithCorrectInput() {
            OrderVlaggenEnMastenModel input = new OrderVlaggenEnMastenModel
            {
                OrderId = 2,
                Ordernummer = "ORD1002",
                Orderdatum = new DateTime(2025, 4, 5),
                Afleverdatum = new DateTime(2025, 4, 15),
                KlantId = 2,
                Betaling = "Contant",
                Bevestiging = "Nee",
                PrijsopgaveId = 202,
                BTW = 9.0,
                Bijzonderheden = "",
                Notities = "Extra vlag nodig",
                Geprint = "Ja",
                Afgeleverd = "Ja",
                Gefactureerd = "Ja",
                AfleverAdres = "Laan 12",
                AfleverWoonplaats = "Rotterdam",
                AfleverPostcode = "3000BB",
                AfleverContactpersoon = "Lisa Vermeer",
                AfleverTelefoon = "0623456789",
                AfleverNaam = "Organisatie B",
                WerknemerId = 2,
                EmailAdres = "lisa@orgb.nl",
                Contactpersoon = "Lisa Vermeer"
            };
            _orderFlagMastService.CreateFlagMastOrder(input);
        }


        //Test for creating an order with an ordernummer thats too long
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public async Task CreateOrderWithIncorrectInput()
        {
            OrderVlaggenEnMastenModel input = new OrderVlaggenEnMastenModel
            {
                OrderId = 2,
                Ordernummer = "ORD1002fbdskjafglksdjgfnasdgfjhsdgfjhasdgfhjgsdajkhfgsdahjfghjasdgfjhsdagfjhasgfhjgsafjkhgsadjhfgsjakfgjashgfjkhsagdfjhgadhjadfjhdagsjfghaskh",
                Orderdatum = new DateTime(2025, 4, 5),
                Afleverdatum = new DateTime(2025, 4, 15),
                KlantId = 2,
                Betaling = "Contant",
                Bevestiging = "Nee",
                PrijsopgaveId = 202,
                BTW = 9.0,
                Bijzonderheden = "",
                Notities = "Extra vlag nodig",
                Geprint = "Ja",
                Afgeleverd = "Ja",
                Gefactureerd = "Ja",
                AfleverAdres = "Laan 12",
                AfleverWoonplaats = "Rotterdam",
                AfleverPostcode = "3000BB",
                AfleverContactpersoon = "Lisa Vermeer",
                AfleverTelefoon = "0623456789",
                AfleverNaam = "Organisatie B",
                WerknemerId = 2,
                EmailAdres = "lisa@orgb.nl",
                Contactpersoon = "Lisa Vermeer"
            };
            await _orderFlagMastService.CreateFlagMastOrder(input);
        }


        //Test for deleting an order that exists
        [TestMethod]
        public async Task DeleteExistingOrder() {
            OrderVlaggenEnMastenModel input = new OrderVlaggenEnMastenModel
            {
                OrderId = 2,
                Ordernummer = "ORD1002",
                Orderdatum = new DateTime(2025, 4, 5),
                Afleverdatum = new DateTime(2025, 4, 15),
                KlantId = 2,
                Betaling = "Contant",
                Bevestiging = "Nee",
                PrijsopgaveId = 202,
                BTW = 9.0,
                Bijzonderheden = "",
                Notities = "Extra vlag nodig",
                Geprint = "Ja",
                Afgeleverd = "Ja",
                Gefactureerd = "Ja",
                AfleverAdres = "Laan 12",
                AfleverWoonplaats = "Rotterdam",
                AfleverPostcode = "3000BB",
                AfleverContactpersoon = "Lisa Vermeer",
                AfleverTelefoon = "0623456789",
                AfleverNaam = "Organisatie B",
                WerknemerId = 2,
                EmailAdres = "lisa@orgb.nl",
                Contactpersoon = "Lisa Vermeer"
            };
            await _orderFlagMastService.DeleteFlagMastOrder(input);
        }


        //Test for deleting an order that does not exists
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public async Task DeleteNotExistingOrder()
        {
            OrderVlaggenEnMastenModel input = new OrderVlaggenEnMastenModel
            {
                OrderId = 5435432,
                Ordernummer = "ORD1002",
                Orderdatum = new DateTime(2025, 4, 5),
                Afleverdatum = new DateTime(2025, 4, 15),
                KlantId = 2,
                Betaling = "Contant",
                Bevestiging = "Nee",
                PrijsopgaveId = 202,
                BTW = 9.0,
                Bijzonderheden = "",
                Notities = "Extra vlag nodig",
                Geprint = "Ja",
                Afgeleverd = "Ja",
                Gefactureerd = "Ja",
                AfleverAdres = "Laan 12",
                AfleverWoonplaats = "Rotterdam",
                AfleverPostcode = "3000BB",
                AfleverContactpersoon = "Lisa Vermeer",
                AfleverTelefoon = "0623456789",
                AfleverNaam = "Organisatie B",
                WerknemerId = 2,
                EmailAdres = "lisa@orgb.nl",
                Contactpersoon = "Lisa Vermeer"
            };
            await _orderFlagMastService.DeleteFlagMastOrder(input);
        }
    }
}
