using System;
using System.Data.SqlClient;

namespace FlavorCrave.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public int? ChefId { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } // Pending, In Progress, Completed, Cancelled
        public decimal TotalAmount { get; set; }

        public Order() { }

        // Creates a new order in the database. Returns the new OrderId.
        public static int PlaceOrder(int customerId, decimal totalAmount)
        {
            string query = @"INSERT INTO Orders (CustomerId, Status, TotalAmount) 
                              OUTPUT INSERTED.OrderId
                              VALUES (@CustomerId, 'Pending', @TotalAmount)";
            var parameters = new[]
            {
                new SqlParameter("@CustomerId", customerId),
                new SqlParameter("@TotalAmount", totalAmount)
            };

            var result = DatabaseHelper.ExecuteQuery(query, parameters);
            return Convert.ToInt32(result.Rows[0]["OrderId"]);
        }

        // Updates the status of an order (used by Chef)
        public static void UpdateStatus(int orderId, string newStatus)
        {
            string query = "UPDATE Orders SET Status = @Status WHERE OrderId = @OrderId";
            var parameters = new[]
            {
                new SqlParameter("@Status", newStatus),
                new SqlParameter("@OrderId", orderId)
            };
            DatabaseHelper.ExecuteNonQuery(query, parameters);
        }
    }
}