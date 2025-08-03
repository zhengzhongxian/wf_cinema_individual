using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WF_CinemaSummer2025.OModels;

namespace WF_CinemaSummer2025.Services
{
    public class FoodService
    {
        private readonly IMongoDatabase _database;
        private readonly IMongoCollection<FoodItem> _foodItems;
        private readonly IMongoCollection<FoodOrder> _foodOrders;

        public FoodService()
        {
            try
            {
                var settings = MongoClientSettings.FromConnectionString("mongodb://localhost:27017");
                settings.ServerSelectionTimeout = TimeSpan.FromSeconds(5);
                settings.ConnectTimeout = TimeSpan.FromSeconds(5);

                var client = new MongoClient(settings);
                _database = client.GetDatabase("CinemaDB");
                _foodItems = _database.GetCollection<FoodItem>("food_items");
                _foodOrders = _database.GetCollection<FoodOrder>("food_orders");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error initializing FoodService: {ex.Message}");
                throw;
            }
        }

        #region FoodItem Operations

        public async Task<List<FoodItem>> GetAllFoodItemsAsync()
        {
            try
            {
                using (var cts = new System.Threading.CancellationTokenSource(TimeSpan.FromSeconds(5)))
                {
                    var result = await _foodItems.Find(x => !x.IsDeleted)
                        .Limit(100)
                        .ToListAsync(cts.Token);

                    System.Diagnostics.Debug.WriteLine($"Retrieved {result?.Count ?? 0} non-deleted items");
                    return result ?? new List<FoodItem>();
                }
            }
            catch (System.Threading.Tasks.TaskCanceledException)
            {
                System.Diagnostics.Debug.WriteLine("GetAllFoodItemsAsync timed out after 5 seconds");
                return new List<FoodItem>();
            }
            catch (Exception ex)
            {
                return new List<FoodItem>();
            }
        }

        public async Task<List<FoodItem>> GetAvailableFoodItemsAsync()
        {
            return await _foodItems.Find(x => !x.IsDeleted && x.IsAvailable && x.StockQuantity > 0).ToListAsync();
        }

        public async Task<FoodItem> GetFoodItemByIdAsync(string id)
        {
            return await _foodItems.Find(x => x.Id == id && !x.IsDeleted).FirstOrDefaultAsync();
        }

        public async Task<List<FoodItem>> GetFoodItemsByCategoryAsync(string category)
        {
            if (string.IsNullOrEmpty(category) || category == "Tất cả")
                return await GetAllFoodItemsAsync();

            return await _foodItems.Find(x => !x.IsDeleted && x.Category == category).ToListAsync();
        }

        public async Task<List<FoodItem>> SearchFoodItemsAsync(string searchTerm)
        {
            if (string.IsNullOrEmpty(searchTerm))
                return await GetAllFoodItemsAsync();

            var filter = Builders<FoodItem>.Filter.And(
                Builders<FoodItem>.Filter.Eq(x => x.IsDeleted, false),
                Builders<FoodItem>.Filter.Regex(x => x.Name, new MongoDB.Bson.BsonRegularExpression(searchTerm, "i"))
            );

            return await _foodItems.Find(filter).ToListAsync();
        }

        public async Task<string> AddFoodItemAsync(FoodItem foodItem)
        {
            try
            {
                if (string.IsNullOrEmpty(foodItem.Id))
                {
                    foodItem.Id = MongoDB.Bson.ObjectId.GenerateNewId().ToString();
                }

                foodItem.CreatedAt = DateTime.UtcNow;
                foodItem.UpdatedAt = DateTime.UtcNow;

                await _foodItems.InsertOneAsync(foodItem);
                return foodItem.Id;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<bool> UpdateFoodItemAsync(FoodItem foodItem)
        {
            try
            {
                foodItem.UpdatedAt = DateTime.UtcNow;

                var result = await _foodItems.ReplaceOneAsync(x => x.Id == foodItem.Id, foodItem);
                return result.ModifiedCount > 0;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<bool> SoftDeleteFoodItemAsync(string id)
        {
            try
            {
                var update = Builders<FoodItem>.Update.Set(x => x.IsDeleted, true);
                var result = await _foodItems.UpdateOneAsync(x => x.Id == id, update);
                return result.ModifiedCount > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> UpdateStockQuantityAsync(string id, int newQuantity)
        {
            try
            {
                var update = Builders<FoodItem>.Update.Set(x => x.StockQuantity, newQuantity);
                var result = await _foodItems.UpdateOneAsync(x => x.Id == id, update);
                return result.ModifiedCount > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        #endregion

        #region FoodOrder Operations

        public async Task<string> AddFoodOrderAsync(FoodOrder foodOrder)
        {
            try
            {
                if (string.IsNullOrEmpty(foodOrder.Id))
                {
                    foodOrder.Id = MongoDB.Bson.ObjectId.GenerateNewId().ToString();
                }

                foodOrder.OrderDate = DateTime.UtcNow;
                foodOrder.CreatedAt = DateTime.UtcNow;

                await _foodOrders.InsertOneAsync(foodOrder);

                foreach (var item in foodOrder.Items)
                {
                    var foodItem = await GetFoodItemByIdAsync(item.FoodItemId);
                    if (foodItem != null)
                    {
                        await UpdateStockQuantityAsync(item.FoodItemId, foodItem.StockQuantity - item.Quantity);
                    }
                }

                return foodOrder.Id;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<List<FoodOrder>> GetAllFoodOrdersAsync()
        {
            return await _foodOrders.Find(x => !x.IsDeleted).ToListAsync();
        }

        public async Task<FoodOrder> GetFoodOrderByIdAsync(string id)
        {
            return await _foodOrders.Find(x => x.Id == id && !x.IsDeleted).FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateFoodOrderAsync(FoodOrder foodOrder)
        {
            try
            {
                var result = await _foodOrders.ReplaceOneAsync(x => x.Id == foodOrder.Id, foodOrder);
                return result.ModifiedCount > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<decimal> GetTotalRevenueByMonthAsync(int year, int month)
        {
            try
            {
                var startDate = new DateTime(year, month, 1);
                var endDate = startDate.AddMonths(1);

                var filter = Builders<FoodOrder>.Filter.And(
                    Builders<FoodOrder>.Filter.Eq(x => x.IsDeleted, false),
                    Builders<FoodOrder>.Filter.Eq(x => x.IsPaid, true),
                    Builders<FoodOrder>.Filter.Gte(x => x.OrderDate, startDate),
                    Builders<FoodOrder>.Filter.Lt(x => x.OrderDate, endDate)
                );

                var orders = await _foodOrders.Find(filter).ToListAsync();
                return orders.Sum(x => x.TotalAmount);
            }
            catch (Exception)
            {
                return 0;
            }
        }

        #endregion

        #region Synchronous Wrappers

        public List<FoodItem> GetAllFoodItems()
        {
            try
            {

                var quickTask = Task.Run(async () => await GetAllFoodItemsAsync());

                if (quickTask.Wait(TimeSpan.FromSeconds(3)))
                {
                    var result = quickTask.Result;
                    //System.Diagnostics.Debug.WriteLine($"GetAllFoodItems completed with {result?.Count ?? 0} items");
                    return result;
                }
                else
                {
                    return new List<FoodItem>();
                }
            }
            catch (Exception ex)
            {
                return new List<FoodItem>();
            }
        }

        public List<FoodItem> GetAvailableFoodItems()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("Getting available food items...");

                var task = Task.Run(async () => await GetAvailableFoodItemsAsync());

                if (task.Wait(TimeSpan.FromSeconds(5)))
                {
                    var result = task.Result;
                    System.Diagnostics.Debug.WriteLine($"Retrieved {result?.Count ?? 0} available food items");
                    return result;
                }
                else
                {
                    return GetFallbackAvailableItems();
                }
            }
            catch (Exception ex)
            {
                return GetFallbackAvailableItems();
            }
        }

        private List<FoodItem> GetFallbackAvailableItems()
        {
            return new List<FoodItem>
            {
                new FoodItem
                {
                    Name = "Bắp rang bơ",
                    Description = "Bắp rang bơ thơm ngon",
                    Category = "Đồ ăn",
                    Price = 50000,
                    StockQuantity = 100,
                    IsAvailable = true
                },
                new FoodItem
                {
                    Name = "Coca Cola",
                    Description = "Nước ngọt có ga",
                    Category = "Thức uống",
                    Price = 25000,
                    StockQuantity = 50,
                    IsAvailable = true
                },
                new FoodItem
                {
                    Name = "Combo Bắp + Nước",
                    Description = "Combo tiết kiệm",
                    Category = "Combo",
                    Price = 70000,
                    StockQuantity = 30,
                    IsAvailable = true
                }
            };
        }

        //public List<FoodItem> SearchFoodItems(string searchTerm)
        //{
        //    try
        //    {
        //        var task = Task.Run(async () => await SearchFoodItemsAsync(searchTerm));
        //        return task.Wait(TimeSpan.FromSeconds(3)) ? task.Result : new List<FoodItem>();
        //    }
        //    catch (Exception ex)
        //    {
        //        System.Diagnostics.Debug.WriteLine($"Error in SearchFoodItems: {ex.Message}");
        //        return new List<FoodItem>();
        //    }
        //}

        public string AddFoodItem(FoodItem foodItem)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("Starting AddFoodItem...");

                var task = Task.Run(async () => await AddFoodItemAsync(foodItem));

                if (task.Wait(TimeSpan.FromSeconds(5)))
                {
                    var result = task.Result;
                    return result;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public bool UpdateFoodItem(FoodItem foodItem)
        {
            try
            {
                var task = Task.Run(async () => await UpdateFoodItemAsync(foodItem));

                if (task.Wait(TimeSpan.FromSeconds(5)))
                {
                    return task.Result;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool SoftDeleteFoodItem(string id)
        {
            try
            {
                var task = Task.Run(async () => await SoftDeleteFoodItemAsync(id));

                if (task.Wait(TimeSpan.FromSeconds(5)))
                {
                    return task.Result;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public string AddFoodOrder(FoodOrder foodOrder)
        {
            try
            {
                var task = Task.Run(async () => await AddFoodOrderAsync(foodOrder));

                if (task.Wait(TimeSpan.FromSeconds(5)))
                {
                    return task.Result;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public bool UpdateFoodOrder(FoodOrder foodOrder)
        {
            try
            {
                var task = Task.Run(async () => await UpdateFoodOrderAsync(foodOrder));

                if (task.Wait(TimeSpan.FromSeconds(5)))
                {
                    return task.Result;
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("UpdateFoodOrder timed out");
                    return false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in UpdateFoodOrder: {ex.Message}");
                return false;
            }
        }

        public decimal GetTotalRevenueByMonth(int year, int month)
        {
            try
            {
                var task = Task.Run(async () => await GetTotalRevenueByMonthAsync(year, month));

                if (task.Wait(TimeSpan.FromSeconds(3)))
                {
                    var result = task.Result;
                    System.Diagnostics.Debug.WriteLine($"Food revenue for {year}/{month}: {result:N0} VNĐ");
                    return result;
                }
                else
                {
                    return 0;
                }
            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        public List<string> GetCategories()
        {
            return new List<string> { "Đồ ăn", "Thức uống", "Combo" };
        }

        //public async Task<bool> CreateSampleDataAsync()
        //{
        //    try
        //    {
        //        var sampleItems = new List<FoodItem>
        //        {
        //            new FoodItem
        //            {
        //                Name = "Bắp rang bơ",
        //                Description = "Bắp rang bơ thơm ngon",
        //                Category = "Đồ ăn",
        //                Price = 50000,
        //                StockQuantity = 100,
        //                IsAvailable = true
        //            },
        //            new FoodItem
        //            {
        //                Name = "Coca Cola",
        //                Description = "Nước ngọt có ga",
        //                Category = "Thức uống",
        //                Price = 25000,
        //                StockQuantity = 50,
        //                IsAvailable = true
        //            },
        //            new FoodItem
        //            {
        //                Name = "Combo Bắp + Nước",
        //                Description = "Combo tiết kiệm",
        //                Category = "Combo",
        //                Price = 70000,
        //                StockQuantity = 30,
        //                IsAvailable = true
        //            }
        //        };

        //        await _foodItems.InsertManyAsync(sampleItems);
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        return false;
        //    }
        //}

        #endregion
    }
}
