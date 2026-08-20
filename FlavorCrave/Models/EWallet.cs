using System.Data.SqlClient;

namespace FlavorCrave.Models
{
    public class EWallet
    {
        // Adds money to a user's wallet (top-up) and logs the transaction
        public static void TopUp(int userId, decimal amount, int cashierId)
        {
            string updateBalance = "UPDATE Users SET EWalletBalance = EWalletBalance + @Amount WHERE UserId = @UserId";
            var p1 = new[]
            {
                new SqlParameter("@Amount", amount),
                new SqlParameter("@UserId", userId)
            };
            DatabaseHelper.ExecuteNonQuery(updateBalance, p1);

            string logTransaction = @"INSERT INTO EWalletTransactions (UserId, TransactionType, Amount, ProcessedByCashierId) 
                                       VALUES (@UserId, 'TopUp', @Amount, @CashierId)";
            var p2 = new[]
            {
                new SqlParameter("@UserId", userId),
                new SqlParameter("@Amount", amount),
                new SqlParameter("@CashierId", cashierId)
            };
            DatabaseHelper.ExecuteNonQuery(logTransaction, p2);
        }

        // Deducts money when an order is paid for
        public static void Deduct(int userId, decimal amount)
        {
            string updateBalance = "UPDATE Users SET EWalletBalance = EWalletBalance - @Amount WHERE UserId = @UserId";
            var parameters = new[]
            {
                new SqlParameter("@Amount", amount),
                new SqlParameter("@UserId", userId)
            };
            DatabaseHelper.ExecuteNonQuery(updateBalance, parameters);

            string logTransaction = @"INSERT INTO EWalletTransactions (UserId, TransactionType, Amount) 
                                       VALUES (@UserId, 'Payment', @Amount)";
            var p2 = new[]
            {
                new SqlParameter("@UserId", userId),
                new SqlParameter("@Amount", amount)
            };
            DatabaseHelper.ExecuteNonQuery(logTransaction, p2);
        }

        // Refunds money when an order is cancelled
        public static void Refund(int userId, decimal amount)
        {
            string updateBalance = "UPDATE Users SET EWalletBalance = EWalletBalance + @Amount WHERE UserId = @UserId";
            var parameters = new[]
            {
                new SqlParameter("@Amount", amount),
                new SqlParameter("@UserId", userId)
            };
            DatabaseHelper.ExecuteNonQuery(updateBalance, parameters);

            string logTransaction = @"INSERT INTO EWalletTransactions (UserId, TransactionType, Amount) 
                                       VALUES (@UserId, 'Refund', @Amount)";
            var p2 = new[]
            {
                new SqlParameter("@UserId", userId),
                new SqlParameter("@Amount", amount)
            };
            DatabaseHelper.ExecuteNonQuery(logTransaction, p2);
        }
    }
}