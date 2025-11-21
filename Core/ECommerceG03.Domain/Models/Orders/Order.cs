using System;
using System.Collections.Generic;

namespace ECommerceG03.Domain.Models.Orders
{
    public class Order
    {
        public int Id { get; set; }
        public string BuyerEmail { get; set; }
        public DateTime OrderDate { get; set; }
        public OrderAddress ShipToAddress { get; set; }
        public DeliveryMethod DeliveryMethod { get; set; }
        public IReadOnlyList<OrderItem> Items { get; set; }
        public decimal Subtotal { get; set; }
    }
}
