using System.Data.SqlClient;

namespace FlavorCrave.Models
{
    public class Ingredient
    {
        public int IngredientId { get; set; }
        public string IngredientName { get; set; }
        public decimal QuantityInStock { get; set; }
        public string Unit { get; set; }

        public Ingredient() { }

        public Ingredient(int ingredientId, string ingredientName, decimal quantityInStock, string unit)
        {
            IngredientId = ingredientId;
            IngredientName = ingredientName;
            QuantityInStock = quantityInStock;
            Unit = unit;
        }

        // Reduces stock when a Chef completes an order
        public static void DeductStock(int ingredientId, decimal amount)
        {
            string query = "UPDATE Ingredients SET QuantityInStock = QuantityInStock - @Amount WHERE IngredientId = @IngredientId";
            var parameters = new[]
            {
                new SqlParameter("@Amount", amount),
                new SqlParameter("@IngredientId", ingredientId)
            };
            DatabaseHelper.ExecuteNonQuery(query, parameters);
        }
    }
}