// FurnitureStoreApp/Services/CartService.cs
using FurnitureStoreApp.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace FurnitureStoreApp.Services
{
    public class CartService
    {
        private List<CartItem> cartItems;
        private readonly string cartFilePath = @"Data\cart.json";
        private int currentUserId;

        public CartService(int userId)
        {
            currentUserId = userId;
            cartItems = LoadCartItems();
        }

        private List<CartItem> LoadCartItems()
        {
            if (File.Exists(cartFilePath))
            {
                var json = File.ReadAllText(cartFilePath);
                var allItems = JsonConvert.DeserializeObject<List<CartItem>>(json) ?? new List<CartItem>();
                return allItems.Where(cartItem => cartItem.UserId == currentUserId).ToList();
            }
            return new List<CartItem>();
        }

        public void AddToCart(Furniture furniture, int quantity = 1)
        {
            var existingItem = cartItems.FirstOrDefault(cartItem => cartItem.FurnitureId == furniture.Id);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                var newItem = new CartItem
                {
                    Id = cartItems.Count > 0 ? cartItems.Max(cartItem => cartItem.Id) + 1 : 1,
                    UserId = currentUserId,
                    FurnitureId = furniture.Id,
                    FurnitureName = furniture.Name,
                    Price = furniture.Price,
                    Quantity = quantity,
                    AddedDate = DateTime.Now
                };
                cartItems.Add(newItem);
            }

            SaveCart();
        }

        public void RemoveFromCart(int cartItemId)
        {
            var cartItem = cartItems.FirstOrDefault(ci => ci.Id == cartItemId);
            if (cartItem != null)
            {
                cartItems.Remove(cartItem);
                SaveCart();
            }
        }

        public void UpdateQuantity(int cartItemId, int newQuantity)
        {
            var cartItem = cartItems.FirstOrDefault(ci => ci.Id == cartItemId);
            if (cartItem != null && newQuantity > 0)
            {
                cartItem.Quantity = newQuantity;
                SaveCart();
            }
        }

        public void ClearCart()
        {
            cartItems.Clear();
            SaveCart();
        }

        public List<CartItem> GetCartItems()
        {
            return cartItems;
        }

        public decimal GetTotalAmount()
        {
            return cartItems.Sum(cartItem => cartItem.Price * cartItem.Quantity);
        }

        public int GetTotalItems()
        {
            return cartItems.Sum(cartItem => cartItem.Quantity);
        }

        private void SaveCart()
        {
            var json = JsonConvert.SerializeObject(cartItems, Formatting.Indented);
            Directory.CreateDirectory(Path.GetDirectoryName(cartFilePath));
            File.WriteAllText(cartFilePath, json);
        }
    }

    public class CartItem
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int FurnitureId { get; set; }
        public string FurnitureName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public DateTime AddedDate { get; set; }
    }
}