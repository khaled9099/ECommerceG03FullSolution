using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ECommerceG03.Abstraction.Interfaces;
using ECommerceG03.Core.DTOs;
using ECommerceG03.Domain.Models.Orders;

namespace ECommerceG03.Services
{
    public class OrderService : IOrderService
    {
        // In-memory list to simulate a datastore
        private readonly List<Order> _orders = new List<Order>
        {
            new Order
            {
                Id = 1,
                BuyerEmail = "alice@example.com",
                OrderDate = System.DateTime.UtcNow,
                Subtotal = 100,
                Items = new List<OrderItem>
                {
                    new OrderItem { Id = 1, ProductName = "Widget A", Price = 50, Quantity = 1 },
                    new OrderItem { Id = 2, ProductName = "Widget B", Price = 25, Quantity = 2 }
                }
            },
            new Order
            {
                Id = 2,
                BuyerEmail = "bob@example.com",
                OrderDate = System.DateTime.UtcNow,
                Subtotal = 200,
                Items = new List<OrderItem>
                {
                    new OrderItem { Id = 3, ProductName = "Widget C", Price = 100, Quantity = 2 },
                }
            }
        };

        public Task<IEnumerable<OrderToReturnDto>> GetAllOrdersForUserAsync(string buyerEmail)
        {
            var orders = _orders
                .Where(o => o.BuyerEmail.ToLower() == buyerEmail.ToLower())
                .Select(o => new OrderToReturnDto
                {
                    Id = o.Id,
                    BuyerEmail = o.BuyerEmail,
                    OrderDate = o.OrderDate,
                    Subtotal = o.Subtotal,
                    Items = o.Items.Select(i => new OrderItemDto
                    {
                        ProductName = i.ProductName,
                        Price = i.Price,
                        Quantity = i.Quantity
                    }).ToList()
                });

            return Task.FromResult(orders);
        }

        public Task<OrderToReturnDto> GetOrderByIdAsync(int id, string buyerEmail)
        {
            var o = _orders.SingleOrDefault(x => x.Id == id && x.BuyerEmail.ToLower() == buyerEmail.ToLower());
            if (o == null) return Task.FromResult<OrderToReturnDto>(null);

            var dto = new OrderToReturnDto
            {
                Id = o.Id,
                BuyerEmail = o.BuyerEmail,
                OrderDate = o.OrderDate,
                Subtotal = o.Subtotal,
                Items = o.Items.Select(i => new OrderItemDto
                {
                    ProductName = i.ProductName,
                    Price = i.Price,
                    Quantity = i.Quantity
                }).ToList()
            };

            return Task.FromResult(dto);
        }
    }
}
