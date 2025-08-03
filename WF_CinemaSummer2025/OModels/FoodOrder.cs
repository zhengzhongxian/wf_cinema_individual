using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;

namespace WF_CinemaSummer2025.OModels
{
    public class FoodOrder
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("customer_name")]
        public string CustomerName { get; set; }

        [BsonElement("customer_phone")]
        public string CustomerPhone { get; set; }

        [BsonElement("items")]
        public List<FoodOrderItem> Items { get; set; }

        [BsonElement("total_amount")]
        public decimal TotalAmount { get; set; }

        [BsonElement("status")]
        public string Status { get; set; } // "Pending", "Completed", "Cancelled"

        [BsonElement("staff_id")]
        public string StaffId { get; set; }

        [BsonElement("payment_method")]
        public string PaymentMethod { get; set; }

        [BsonElement("is_paid")]
        public bool IsPaid { get; set; }

        [BsonElement("order_date")]
        public DateTime OrderDate { get; set; }

        [BsonElement("created_at")]
        public DateTime CreatedAt { get; set; }

        [BsonElement("updated_at")]
        public DateTime UpdatedAt { get; set; }

        [BsonElement("is_deleted")]
        public bool IsDeleted { get; set; }

        public FoodOrder()
        {
            Id = ObjectId.GenerateNewId().ToString();
            Items = new List<FoodOrderItem>();
            OrderDate = DateTime.Now;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
            Status = "Pending";
            IsPaid = false;
            IsDeleted = false;
        }
    }

    public class FoodOrderItem
    {
        [BsonElement("food_item_id")]
        public string FoodItemId { get; set; }

        [BsonElement("food_item_name")]
        public string FoodItemName { get; set; }

        [BsonElement("quantity")]
        public int Quantity { get; set; }

        [BsonElement("unit_price")]
        public decimal UnitPrice { get; set; }

        [BsonElement("subtotal")]
        public decimal Subtotal { get; set; }
    }
}
