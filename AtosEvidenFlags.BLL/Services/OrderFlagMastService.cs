using AtosEvidenFlags.BLL.Interfaces.TestingInterfaces;
using AtosEvidenFlags.BLL.Interfaces;
using AtosEvidenFlags.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtosEvidenFlags.BLL.Services
{
    public class OrderFlagMastService : IOrderFlagMastService
    {
        private readonly IOrderFlagMastManager _orderFlagMastManager;
        public OrderFlagMastService(IOrderFlagMastManager orderflagmastmanager) {
            this._orderFlagMastManager = orderflagmastmanager;
        }

        public async Task<IEnumerable<OrderVlaggenEnMastenModel>> GetClientFlagMastOrders(int ClientId) {
            if (ClientId <= 0) {
                throw new ArgumentException("ClientId cannot be negative or zero.");
            }
            return await _orderFlagMastManager.GetClientFlagMastOrders(ClientId);
        }

        public async Task CreateFlagMastOrder(OrderVlaggenEnMastenModel newOrder) {
            if (!ValidateFields(newOrder)) {
                throw new ArgumentException("One of the fields exceeded their maximum length.");
            }
            //Repo reference that creates the newOrder
        }

        public async Task DeleteFlagMastOrder(OrderVlaggenEnMastenModel targetOrder) {
            var allOrders = await _orderFlagMastManager.GetAllFlagMastOrders();
            bool orderExists = allOrders.Any(x => x.OrderId == targetOrder.OrderId);
            if (!orderExists) {
                throw new ArgumentException("No such order exists.");
            }
            //Repo reference that deletes the targetOrder
        }


        //Code that i definitely wrote and didn't steal from Stefano's Clientservice
        private bool ValidateFields(object client)
        {
            var properties = client.GetType().GetProperties();
            foreach (var prop in properties)
            {
                var maxLengthAttr =
                    prop.GetCustomAttributes(typeof(MaxLengthAttribute), false).FirstOrDefault()
                    as MaxLengthAttribute;

                if (maxLengthAttr != null)
                {
                    var value = prop.GetValue(client) as string;
                    if (value != null && value.Length > maxLengthAttr.Length)
                    {
                        Console.WriteLine(
                            $"Property {prop.Name} exceeds max length of {maxLengthAttr.Length}."
                        );
                        return false;
                    }
                }
            }
            return true;
        }
    }
}
