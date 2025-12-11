// FurnitureStoreApp/Models/Order.cs
using System;
using System.Collections.Generic;

namespace FurnitureStoreApp.Models
{
    public enum OrderStatus
    {
        Pending,
        Processing,
        Shipped,
        Delivered,
        Cancelled
    }

    public class Order
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public OrderStatus Status { get; set; }
        public string ShippingAddress { get; set; }
        public List<OrderItem> Items { get; set; }
    }

    public class OrderItem
    {
        public int FurnitureId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}