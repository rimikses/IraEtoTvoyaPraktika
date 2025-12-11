// FurnitureStoreApp/Services/DataService.cs
using FurnitureStoreApp.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace FurnitureStoreApp.Services
{
    public class DataService
    {
        private readonly string _furnitureFilePath = @"Data\furniture.json";
        private readonly string _ordersFilePath = @"Data\orders.json";
        private List<Furniture> _furniture;
        private List<Order> _orders;

        public DataService()
        {
            LoadFurniture();
            LoadOrders();
        }

        private void LoadFurniture()
        {
            if (File.Exists(_furnitureFilePath))
            {
                var json = File.ReadAllText(_furnitureFilePath);
                _furniture = JsonConvert.DeserializeObject<List<Furniture>>(json) ?? new List<Furniture>();
            }
            else
            {
                _furniture = GenerateSampleFurniture();
                SaveFurniture();
            }
        }

        private void LoadOrders()
        {
            if (File.Exists(_ordersFilePath))
            {
                var json = File.ReadAllText(_ordersFilePath);
                _orders = JsonConvert.DeserializeObject<List<Order>>(json) ?? new List<Order>();
            }
            else
            {
                _orders = new List<Order>();
                SaveOrders();
            }
        }

        private List<Furniture> GenerateSampleFurniture()
        {
            var furnitureList = new List<Furniture>();

            furnitureList.Add(new Furniture
            {
                Id = 1,
                Name = "Комфортное кресло",
                Category = FurnitureCategory.Chairs,
                Price = 12500,
                StockQuantity = 15,
                Description = "Мягкое кресло для отдыха",
                ImagePath = "",
                AddedDate = DateTime.Now,
                IsAvailable = true,
                Dimensions = "60x80x60",
                Material = "Ткань, дерево"
            });

            furnitureList.Add(new Furniture
            {
                Id = 2,
                Name = "Дубовый стол",
                Category = FurnitureCategory.Tables,
                Price = 25000,
                StockQuantity = 8,
                Description = "Массивный стол из дуба",
                ImagePath = "",
                AddedDate = DateTime.Now,
                IsAvailable = true,
                Dimensions = "150x75x90",
                Material = "Дуб"
            });

            furnitureList.Add(new Furniture
            {
                Id = 3,
                Name = "Угловой диван",
                Category = FurnitureCategory.Sofas,
                Price = 45000,
                StockQuantity = 5,
                Description = "Просторный угловой диван",
                ImagePath = "",
                AddedDate = DateTime.Now,
                IsAvailable = true,
                Dimensions = "250x90x100",
                Material = "Кожа, дерево"
            });

            furnitureList.Add(new Furniture
            {
                Id = 4,
                Name = "Двуспальная кровать",
                Category = FurnitureCategory.Beds,
                Price = 35000,
                StockQuantity = 10,
                Description = "Ортопедическая кровать с подъемным механизмом",
                ImagePath = "",
                AddedDate = DateTime.Now,
                IsAvailable = true,
                Dimensions = "200x160x60",
                Material = "МДФ, металл"
            });

            furnitureList.Add(new Furniture
            {
                Id = 5,
                Name = "Двухстворчатый шкаф",
                Category = FurnitureCategory.Wardrobes,
                Price = 28000,
                StockQuantity = 7,
                Description = "Вместительный шкаф-купе",
                ImagePath = "",
                AddedDate = DateTime.Now,
                IsAvailable = true,
                Dimensions = "200x240x60",
                Material = "ЛДСП, зеркало"
            });

            return furnitureList;
        }

        // Получение всех товаров
        public List<Furniture> GetAllFurniture() => _furniture;

        // Поиск товара по ID
        public Furniture GetFurnitureById(int id) => _furniture.FirstOrDefault(f => f.Id == id);

        // Поиск товаров по названию или описанию
        public List<Furniture> SearchFurniture(string query)
        {
            if (string.IsNullOrEmpty(query))
                return _furniture;

            query = query.ToLower();
            return _furniture.Where(f =>
                f.Name.ToLower().Contains(query) ||
                f.Description.ToLower().Contains(query) ||
                f.Material.ToLower().Contains(query)).ToList();
        }

        // Фильтрация по категории
        public List<Furniture> FilterByCategory(FurnitureCategory category)
        {
            return _furniture.Where(f => f.Category == category).ToList();
        }

        // Сортировка по цене
        public List<Furniture> SortByPrice(bool ascending = true)
        {
            if (ascending)
                return _furniture.OrderBy(f => f.Price).ToList();
            else
                return _furniture.OrderByDescending(f => f.Price).ToList();
        }

        // Сортировка по названию
        public List<Furniture> SortByName(bool ascending = true)
        {
            if (ascending)
                return _furniture.OrderBy(f => f.Name).ToList();
            else
                return _furniture.OrderByDescending(f => f.Name).ToList();
        }

        // Сортировка по дате добавления
        public List<Furniture> SortByDate(bool ascending = true)
        {
            if (ascending)
                return _furniture.OrderBy(f => f.AddedDate).ToList();
            else
                return _furniture.OrderByDescending(f => f.AddedDate).ToList();
        }

        // Фильтрация по доступности
        public List<Furniture> FilterByAvailability(bool isAvailable)
        {
            return _furniture.Where(f => f.IsAvailable == isAvailable).ToList();
        }

        // Получение товаров по диапазону цен
        public List<Furniture> FilterByPriceRange(decimal minPrice, decimal maxPrice)
        {
            return _furniture.Where(f => f.Price >= minPrice && f.Price <= maxPrice).ToList();
        }

        // Обновление количества товара на складе
        public void UpdateStockQuantity(int furnitureId, int quantity)
        {
            var furniture = _furniture.FirstOrDefault(f => f.Id == furnitureId);
            if (furniture != null)
            {
                furniture.StockQuantity = quantity;
                SaveFurniture();
            }
        }

        // Добавление нового товара
        public void AddFurniture(Furniture furniture)
        {
            // Генерируем новый ID
            furniture.Id = _furniture.Count > 0 ? _furniture.Max(f => f.Id) + 1 : 1;
            furniture.AddedDate = DateTime.Now;
            _furniture.Add(furniture);
            SaveFurniture();
        }

        // Обновление товара
        public void UpdateFurniture(Furniture furniture)
        {
            var existingFurniture = _furniture.FirstOrDefault(f => f.Id == furniture.Id);
            if (existingFurniture != null)
            {
                existingFurniture.Name = furniture.Name;
                existingFurniture.Description = furniture.Description;
                existingFurniture.Category = furniture.Category;
                existingFurniture.Price = furniture.Price;
                existingFurniture.StockQuantity = furniture.StockQuantity;
                existingFurniture.ImagePath = furniture.ImagePath;
                existingFurniture.IsAvailable = furniture.IsAvailable;
                existingFurniture.Dimensions = furniture.Dimensions;
                existingFurniture.Material = furniture.Material;
                SaveFurniture();
            }
        }

        // Удаление товара
        public void DeleteFurniture(int furnitureId)
        {
            var furniture = _furniture.FirstOrDefault(f => f.Id == furnitureId);
            if (furniture != null)
            {
                _furniture.Remove(furniture);
                SaveFurniture();
            }
        }

        // Сохранение товаров в файл
        public void SaveFurniture()
        {
            try
            {
                var json = JsonConvert.SerializeObject(_furniture, Formatting.Indented);
                Directory.CreateDirectory(Path.GetDirectoryName(_furnitureFilePath));
                File.WriteAllText(_furnitureFilePath, json);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при сохранении данных о товарах: {ex.Message}");
            }
        }

        // Работа с заказами
        public List<Order> GetAllOrders() => _orders;

        public Order GetOrderById(int id) => _orders.FirstOrDefault(o => o.Id == id);

        public List<Order> GetOrdersByUserId(int userId) =>
            _orders.Where(o => o.UserId == userId).ToList();

        public void AddOrder(Order order)
        {
            order.Id = _orders.Count > 0 ? _orders.Max(o => o.Id) + 1 : 1;
            order.OrderDate = DateTime.Now;
            _orders.Add(order);
            SaveOrders();
        }

        public void UpdateOrderStatus(int orderId, OrderStatus status)
        {
            var order = _orders.FirstOrDefault(o => o.Id == orderId);
            if (order != null)
            {
                order.Status = status;
                SaveOrders();
            }
        }

        private void SaveOrders()
        {
            try
            {
                var json = JsonConvert.SerializeObject(_orders, Formatting.Indented);
                Directory.CreateDirectory(Path.GetDirectoryName(_ordersFilePath));
                File.WriteAllText(_ordersFilePath, json);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при сохранении данных о заказах: {ex.Message}");
            }
        }

        // Статистика
        public int GetFurnitureCount() => _furniture.Count;

        public int GetOrdersCount() => _orders.Count;

        public decimal GetTotalInventoryValue() =>
            _furniture.Sum(f => f.Price * f.StockQuantity);

        public Dictionary<FurnitureCategory, int> GetCategoryStatistics()
        {
            return _furniture
                .GroupBy(f => f.Category)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        // Получение популярных товаров
        public List<Furniture> GetPopularFurniture(int count = 5)
        {
            // В реальном приложении здесь была бы логика подсчета популярности
            return _furniture
                .OrderByDescending(f => f.AddedDate)
                .Take(count)
                .ToList();
        }

        // Проверка наличия товара
        public bool IsFurnitureAvailable(int furnitureId, int quantity = 1)
        {
            var furniture = _furniture.FirstOrDefault(f => f.Id == furnitureId);
            return furniture != null && furniture.IsAvailable && furniture.StockQuantity >= quantity;
        }
    }
}