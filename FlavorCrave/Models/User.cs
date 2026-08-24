using System;
using System.Data.SqlClient;

namespace FlavorCrave.Models
{
    // Base class - all 5 roles inherit from this.
   
    public class User
    {
        public int UserId { get; set; }
        public string LoginId { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }
        public decimal EWalletBalance { get; set; }

        public User() { }

        public User(int userId, string loginId, string password, string fullName, string role, decimal eWalletBalance)
        {
            UserId = userId;
            LoginId = loginId;
            Password = password;
            FullName = fullName;
            Role = role;
            EWalletBalance = eWalletBalance;
        }

        // Every role can update their own profile - shared behaviour
        public virtual bool UpdateProfile(string newFullName, string newPassword)
        {
            string query = "UPDATE Users SET FullName = @FullName, Password = @Password WHERE UserId = @UserId";
            var parameters = new[]
            {
                new SqlParameter("@FullName", newFullName),
                new SqlParameter("@Password", newPassword),
                new SqlParameter("@UserId", UserId)
            };
            int rows = DatabaseHelper.ExecuteNonQuery(query, parameters);

            if (rows > 0)
            {
                FullName = newFullName;
                Password = newPassword;
                return true;
            }
            return false;
        }

        // Checks login id + password against the database.
        // Returns the matching User object (as the correct subclass) or null if invalid.
        public static User Login(string loginId, string password)
        {
            string query = "SELECT * FROM Users WHERE LoginId = @LoginId AND Password = @Password";
            var parameters = new[]
            {
                new SqlParameter("@LoginId", loginId),
                new SqlParameter("@Password", password)
            };

            var table = DatabaseHelper.ExecuteQuery(query, parameters);

            if (table.Rows.Count == 0)
                return null; // no match found

            var row = table.Rows[0];
            int userId = Convert.ToInt32(row["UserId"]);
            string fullName = row["FullName"].ToString();
            string role = row["Role"].ToString();
            decimal balance = Convert.ToDecimal(row["EWalletBalance"]);

            // Return the correct subclass based on the Role column
            switch (role)
            {
                case "Admin":
                    return new Admin(userId, loginId, password, fullName, balance);
                case "Manager":
                    return new Manager(userId, loginId, password, fullName, balance);
                case "Cashier":
                    return new Cashier(userId, loginId, password, fullName, balance);
                case "Chef":
                    return new Chef(userId, loginId, password, fullName, balance);
                case "Customer":
                    return new Customer(userId, loginId, password, fullName, balance);
                default:
                    return null;
            }
        }
    }

    // ============================================
    // Subclasses - one per role.
    // ============================================

    public class Admin : User
    {
        public Admin(int userId, string loginId, string password, string fullName, decimal balance)
            : base(userId, loginId, password, fullName, "Admin", balance) { }

        // Adds a brand new user to the system
        public bool AddUser(string loginId, string password, string fullName, string role)
        {
            string query = "INSERT INTO Users (LoginId, Password, FullName, Role, EWalletBalance) VALUES (@LoginId, @Password, @FullName, @Role, 0)";
            var parameters = new[]
            {
                new SqlParameter("@LoginId", loginId),
                new SqlParameter("@Password", password),
                new SqlParameter("@FullName", fullName),
                new SqlParameter("@Role", role)
            };

            int rows = DatabaseHelper.ExecuteNonQuery(query, parameters);
            return rows > 0;
        }

        // Removes a user from the system by their UserId
        public bool RemoveUser(int userId)
        {
            string query = "DELETE FROM Users WHERE UserId = @UserId";
            var parameters = new[]
            {
                new SqlParameter("@UserId", userId)
            };

            int rows = DatabaseHelper.ExecuteNonQuery(query, parameters);
            return rows > 0;
        }

        // Admin can update ANY user's profile, not just their own
        public bool UpdateAnyUserProfile(int userId, string newFullName, string newPassword)
        {
            string query = "UPDATE Users SET FullName = @FullName, Password = @Password WHERE UserId = @UserId";
            var parameters = new[]
            {
                new SqlParameter("@FullName", newFullName),
                new SqlParameter("@Password", newPassword),
                new SqlParameter("@UserId", userId)
            };

            int rows = DatabaseHelper.ExecuteNonQuery(query, parameters);
            return rows > 0;
        }

        // Gets a list of ALL users in the system, for displaying in a table
        public static System.Data.DataTable GetAllUsers()
        {
            string query = "SELECT UserId, LoginId, FullName, Role, EWalletBalance FROM Users";
            return DatabaseHelper.ExecuteQuery(query);
        }

        // Checks if a login id is already taken (used before adding a new user)
        public static bool LoginIdExists(string loginId)
        {
            string query = "SELECT COUNT(*) FROM Users WHERE LoginId = @LoginId";
            var parameters = new[]
            {
                new SqlParameter("@LoginId", loginId)
            };
            var table = DatabaseHelper.ExecuteQuery(query, parameters);
            int count = Convert.ToInt32(table.Rows[0][0]);
            return count > 0;
        }

        // Adds a new ingredient to the system
        public bool AddIngredient(string name, string unit, decimal quantity)
        {
            string query = "INSERT INTO Ingredients (IngredientName, Unit, QuantityInStock) VALUES (@Name, @Unit, @Quantity)";
            var parameters = new[]
            {
                new SqlParameter("@Name", name),
                new SqlParameter("@Unit", unit),
                new SqlParameter("@Quantity", quantity)
            };

            int rows = DatabaseHelper.ExecuteNonQuery(query, parameters);
            return rows > 0;
        }

        // Removes an ingredient by its ID
        public bool RemoveIngredient(int ingredientId)
        {
            string query = "DELETE FROM Ingredients WHERE IngredientId = @IngredientId";
            var parameters = new[]
            {
                new SqlParameter("@IngredientId", ingredientId)
            };

            int rows = DatabaseHelper.ExecuteNonQuery(query, parameters);
            return rows > 0;
        }

        // Adds a new menu item to the system
        public bool AddMenuItem(string itemName, string category, decimal price)
        {
            string query = "INSERT INTO MenuItems (ItemName, Category, Price, IsAvailable) VALUES (@ItemName, @Category, @Price, 1)";
            var parameters = new[]
            {
                new SqlParameter("@ItemName", itemName),
                new SqlParameter("@Category", category),
                new SqlParameter("@Price", price)
            };

            int rows = DatabaseHelper.ExecuteNonQuery(query, parameters);
            return rows > 0;
        }

        // Removes a menu item by its ID
        public bool RemoveMenuItem(int menuItemId)
        {
            string query = "DELETE FROM MenuItems WHERE MenuItemId = @MenuItemId";
            var parameters = new[]
            {
                new SqlParameter("@MenuItemId", menuItemId)
            };

            int rows = DatabaseHelper.ExecuteNonQuery(query, parameters);
            return rows > 0;
        }

        // Links an ingredient to a menu item with the quantity that item requires
        public bool MapIngredientToMenu(int menuItemId, int ingredientId, decimal quantityRequired)
        {
            string query = "INSERT INTO MenuItemIngredients (MenuItemId, IngredientId, QuantityRequired) VALUES (@MenuItemId, @IngredientId, @QuantityRequired)";
            var parameters = new[]
            {
                new SqlParameter("@MenuItemId", menuItemId),
                new SqlParameter("@IngredientId", ingredientId),
                new SqlParameter("@QuantityRequired", quantityRequired)
            };

            int rows = DatabaseHelper.ExecuteNonQuery(query, parameters);
            return rows > 0;
        }

        // Gets all ingredient mappings for a specific menu item, for display
        public static System.Data.DataTable GetMappingsForMenuItem(int menuItemId)
        {
            string query = @"SELECT mi.MenuItemIngredientId, i.IngredientName, mi.QuantityRequired, i.Unit
                              FROM MenuItemIngredients mi
                              JOIN Ingredients i ON mi.IngredientId = i.IngredientId
                              WHERE mi.MenuItemId = @MenuItemId";
            var parameters = new[] { new SqlParameter("@MenuItemId", menuItemId) };
            return DatabaseHelper.ExecuteQuery(query, parameters);
        }
    }

    public class Manager : User
    {
        public Manager(int userId, string loginId, string password, string fullName, decimal balance)
            : base(userId, loginId, password, fullName, "Manager", balance) { }

        // Updates how much stock an ingredient has
        public bool UpdateIngredientStock(int ingredientId, decimal newQuantity)
        {
            string query = "UPDATE Ingredients SET QuantityInStock = @Quantity WHERE IngredientId = @IngredientId";
            var parameters = new[]
            {
            new SqlParameter("@Quantity", newQuantity),
            new SqlParameter("@IngredientId", ingredientId)
        };

            int rows = DatabaseHelper.ExecuteNonQuery(query, parameters);
            return rows > 0;
        }

        // Gets all ingredients, for displaying in a table to manage
        public static System.Data.DataTable GetAllIngredients()
        {
            string query = "SELECT * FROM Ingredients";
            return DatabaseHelper.ExecuteQuery(query);
        }

        // Edits a menu item's details and pricing
        public bool EditMenuItem(int menuItemId, string itemName, string category, decimal price, bool isAvailable)
        {
            string query = "UPDATE MenuItems SET ItemName = @ItemName, Category = @Category, Price = @Price, IsAvailable = @IsAvailable WHERE MenuItemId = @MenuItemId";
            var parameters = new[]
            {
            new SqlParameter("@ItemName", itemName),
            new SqlParameter("@Category", category),
            new SqlParameter("@Price", price),
            new SqlParameter("@IsAvailable", isAvailable),
            new SqlParameter("@MenuItemId", menuItemId)
        };

            int rows = DatabaseHelper.ExecuteNonQuery(query, parameters);
            return rows > 0;
        }

        // Gets all menu items, for displaying in a table to manage
        public static System.Data.DataTable GetAllMenuItems()
        {
            string query = "SELECT * FROM MenuItems";
            return DatabaseHelper.ExecuteQuery(query);
        }

        // Gets a sales report, filtered by any combination of month/year, category, and chef
        public static System.Data.DataTable GetSalesReport(int? month, int? year, string category, int? chefId)
        {
            string query = @"SELECT o.OrderId, o.OrderDate, mi.ItemName, mi.Category, oi.Quantity, oi.UnitPrice,
                                 (oi.Quantity * oi.UnitPrice) AS Subtotal, u.FullName AS ChefName
                          FROM Orders o
                          JOIN OrderItems oi ON o.OrderId = oi.OrderId
                          JOIN MenuItems mi ON oi.MenuItemId = mi.MenuItemId
                          LEFT JOIN Users u ON o.ChefId = u.UserId
                          WHERE 1=1";

            var paramList = new System.Collections.Generic.List<SqlParameter>();

            if (month.HasValue)
            {
                query += " AND MONTH(o.OrderDate) = @Month";
                paramList.Add(new SqlParameter("@Month", month.Value));
            }
            if (year.HasValue)
            {
                query += " AND YEAR(o.OrderDate) = @Year";
                paramList.Add(new SqlParameter("@Year", year.Value));
            }
            if (!string.IsNullOrEmpty(category))
            {
                query += " AND mi.Category = @Category";
                paramList.Add(new SqlParameter("@Category", category));
            }
            if (chefId.HasValue)
            {
                query += " AND o.ChefId = @ChefId";
                paramList.Add(new SqlParameter("@ChefId", chefId.Value));
            }

            return DatabaseHelper.ExecuteQuery(query, paramList.ToArray());
        }
    }

    public class Cashier : User
    {
        public Cashier(int userId, string loginId, string password, string fullName, decimal balance)
            : base(userId, loginId, password, fullName, "Cashier", balance) { }

        // TODO: ProcessPayment(), ViewEWalletReport(filters), PrintReceipt(), etc.
    }

    public class Chef : User
    {
        public Chef(int userId, string loginId, string password, string fullName, decimal balance)
            : base(userId, loginId, password, fullName, "Chef", balance) { }

        // TODO: ViewOrders(), UpdateOrderStatus(), DeductIngredientStock(), etc.
    }

    public class Customer : User
    {
        public Customer(int userId, string loginId, string password, string fullName, decimal balance)
            : base(userId, loginId, password, fullName, "Customer", balance) { }

        // TODO: BrowseMenu(), PlaceOrder(), ViewOrderStatus(), CancelOrder(), TopUpWallet(), etc.
    }
}