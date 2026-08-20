using System;
using System.Data.SqlClient;

namespace FlavorCrave.Models
{
    // Base class - all 5 roles inherit from this.
    // This is the core of your OOP design: shared properties/methods live here,
    // role-specific behaviour lives in the subclasses below.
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
    // Each one will get its own methods (added as you build each role's features).
    // ============================================

    public class Admin : User
    {
        public Admin(int userId, string loginId, string password, string fullName, decimal balance)
            : base(userId, loginId, password, fullName, "Admin", balance) { }

        // TODO: AddUser(), RemoveUser(), UpdateAnyUserProfile(), AddMenuItem(), MapIngredientToMenu(), etc.
    }

    public class Manager : User
    {
        public Manager(int userId, string loginId, string password, string fullName, decimal balance)
            : base(userId, loginId, password, fullName, "Manager", balance) { }

        // TODO: ManageIngredientStock(), EditMenuPricing(), ViewSalesReport(filters), etc.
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