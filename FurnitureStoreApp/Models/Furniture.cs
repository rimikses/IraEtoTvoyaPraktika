// FurnitureStoreApp/Models/Furniture.cs
using System;

namespace FurnitureStoreApp.Models
{
    public enum FurnitureCategory
    {
        Chairs,
        Tables,
        Sofas,
        Beds,
        Wardrobes,
        Cabinets
    }

    public class Furniture
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public FurnitureCategory Category { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public string ImagePath { get; set; }
        public DateTime AddedDate { get; set; }
        public bool IsAvailable { get; set; }
        public string Dimensions { get; set; }
        public string Material { get; set; }
    }
}