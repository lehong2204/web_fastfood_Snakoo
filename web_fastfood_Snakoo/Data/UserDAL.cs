//using Microsoft.Data.SqlClient;
//using System.Data;
//using web_fastfood_Snakoo.Models;

//namespace web_fastfood_Snakoo.DAL
//{
//    public class UserDAL
//    {
//        private readonly string _connStr;

//        public UserDAL(IConfiguration configuration)
//        {
//            _connStr = configuration.GetConnectionString("FastFoodASM")!;
//        }

//        // ========== LOGIN ==========
//        public User? GetUserByEmail(string email)
//        {
//            using var conn = new SqlConnection(_connStr);
//            conn.Open();

//            string sql = @"SELECT * FROM Users 
//                           WHERE Email = @email AND IsActive = 1";

//            using var cmd = new SqlCommand(sql, conn);
//            cmd.Parameters.AddWithValue("@email", email);

//            using var reader = cmd.ExecuteReader();
//            if (reader.Read())
//            {
//                return new User
//                {
//                    UserId = reader.GetInt32("UserId"),
//                    FullName = reader.GetString("FullName"),
//                    Email = reader.GetString("Email"),
//                    PasswordHash = reader.GetString("PasswordHash"),
//                    Phone = reader.IsDBNull("Phone") ? null : reader.GetString("Phone"),
//                    Address = reader.IsDBNull("Address") ? null : reader.GetString("Address"),
//                    Avatar = reader.IsDBNull("Avatar") ? null : reader.GetString("Avatar"),
//                    RoleId = reader.GetInt32("RoleId"),
//                    IsActive = reader.GetBoolean("IsActive")
//                };
//            }
//            return null;
//        }

//        // ========== CHECK EMAIL ==========
//        public bool EmailExists(string email)
//        {
//            using var conn = new SqlConnection(_connStr);
//            conn.Open();

//            var cmd = new SqlCommand(
//                "SELECT COUNT(*) FROM Users WHERE Email = @email", conn);

//            cmd.Parameters.AddWithValue("@email", email);
//            return (int)cmd.ExecuteScalar()! > 0;
//        }

//        // ========== REGISTER ==========
//        public void CreateUser(User user)
//        {
//            using var conn = new SqlConnection(_connStr);
//            conn.Open();

//            string sql = @"
//                INSERT INTO Users
//                (FullName, Email, PasswordHash, Phone, Address, RoleId, IsActive)
//                VALUES
//                (@FullName, @Email, @PasswordHash, @Phone, @Address, 2, 1)";

//            using var cmd = new SqlCommand(sql, conn);
//            cmd.Parameters.AddWithValue("@FullName", user.FullName);
//            cmd.Parameters.AddWithValue("@Email", user.Email);
//            cmd.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
//            cmd.Parameters.AddWithValue("@Phone", (object?)user.Phone ?? DBNull.Value);
//            cmd.Parameters.AddWithValue("@Address", (object?)user.Address ?? DBNull.Value);

//            cmd.ExecuteNonQuery();
//        }
//    }
//}
//using Microsoft.Data.SqlClient;
//using System.Data;
//using System.Security.Cryptography;
//using System.Text;
//using web_fastfood_Snakoo.Models;

//namespace web_fastfood_Snakoo.DAL
//{
//    public class UserDAL
//    {
//        private readonly string _connStr;

//        public UserDAL(IConfiguration configuration)
//        {
//            _connStr = configuration.GetConnectionString("FastFoodDB")!;
//        }

//        // ================= HASH PASSWORD =================
//        public static string HashPassword(string password)
//        {
//            using SHA256 sha = SHA256.Create();
//            byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
//            return Convert.ToHexString(bytes);
//        }

//        // ================= LOGIN =================
//        public User? GetUserLogin(string email, string password)
//        {
//            using var conn = new SqlConnection(_connStr);
//            conn.Open();

//            string sql = @"SELECT * FROM Users
//                           WHERE Email = @email
//                           AND PasswordHash = @pass
//                           AND IsActive = 1";

//            using var cmd = new SqlCommand(sql, conn);
//            cmd.Parameters.AddWithValue("@email", email);
//            cmd.Parameters.AddWithValue("@pass", HashPassword(password));

//            using var reader = cmd.ExecuteReader();
//            if (reader.Read())
//            {
//                return new User
//                {
//                    UserId = reader.GetInt32("UserId"),
//                    FullName = reader.GetString("FullName"),
//                    Email = reader.GetString("Email"),
//                    RoleId = reader.GetInt32("RoleId"),
//                    IsActive = reader.GetBoolean("IsActive")
//                };
//            }
//            return null;
//        }

//        // ================= CHECK EMAIL =================
//        public bool EmailExists(string email)
//        {
//            using var conn = new SqlConnection(_connStr);
//            conn.Open();

//            var cmd = new SqlCommand(
//                "SELECT COUNT(*) FROM Users WHERE Email = @email", conn);

//            cmd.Parameters.AddWithValue("@email", email);
//            return (int)cmd.ExecuteScalar()! > 0;
//        }

//        // ================= REGISTER (GUEST) =================
//        public void Register(User user)
//        {
//            using var conn = new SqlConnection(_connStr);
//            conn.Open();

//            string sql = @"
//                INSERT INTO Users
//                (FullName, Email, PasswordHash, Phone, Address, RoleId, CreatedAt, IsActive)
//                VALUES
//                (@FullName, @Email, @PasswordHash, @Phone, @Address, 2, GETDATE(), 1)";

//            using var cmd = new SqlCommand(sql, conn);
//            cmd.Parameters.AddWithValue("@FullName", user.FullName);
//            cmd.Parameters.AddWithValue("@Email", user.Email);
//            cmd.Parameters.AddWithValue("@PasswordHash", HashPassword(user.PasswordHash));
//            cmd.Parameters.AddWithValue("@Phone", (object?)user.Phone ?? DBNull.Value);
//            cmd.Parameters.AddWithValue("@Address", (object?)user.Address ?? DBNull.Value);

//            cmd.ExecuteNonQuery();
//        }
//    }
//}
//using Microsoft.Data.SqlClient;
//using System.Data;
//using System.Security.Cryptography;
//using System.Text;
//using web_fastfood_Snakoo.Models;

//namespace web_fastfood_Snakoo.DAL
//{
//    public class UserDAL
//    {
//        private readonly string _connStr;

//        public UserDAL(IConfiguration configuration)
//        {
//            _connStr = configuration.GetConnectionString("FastFoodDB")!;
//        }

//        // ================= HASH PASSWORD =================
//        private string HashPassword(string password)
//        {
//            using SHA256 sha = SHA256.Create();
//            byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
//            return Convert.ToHexString(bytes);
//        }

//        // ================= LOGIN (GIỐNG MẪU) =================
//        public User? GetUserByEmail(string email)
//        {
//            using var conn = new SqlConnection(_connStr);
//            conn.Open();

//            var cmd = new SqlCommand(
//                "SELECT * FROM Users WHERE Email = @email AND IsActive = 1",
//                conn);

//            cmd.Parameters.AddWithValue("@email", email);

//            using var reader = cmd.ExecuteReader();
//            if (reader.Read())
//            {
//                return new User
//                {
//                    UserId = reader.GetInt32("UserId"),
//                    FullName = reader.GetString("FullName"),
//                    Email = reader.GetString("Email"),
//                    PasswordHash = reader.GetString("PasswordHash"),
//                    Phone = reader.IsDBNull("Phone") ? null : reader.GetString("Phone"),
//                    Address = reader.IsDBNull("Address") ? null : reader.GetString("Address"),
//                    RoleId = reader.GetInt32("RoleId"),
//                    IsActive = reader.GetBoolean("IsActive")
//                };
//            }
//            return null;
//        }

//        // ================= CHECK EMAIL =================
//        public bool EmailExists(string email)
//        {
//            using var conn = new SqlConnection(_connStr);
//            conn.Open();

//            var cmd = new SqlCommand(
//                "SELECT COUNT(*) FROM Users WHERE Email = @email",
//                conn);

//            cmd.Parameters.AddWithValue("@email", email);
//            return (int)cmd.ExecuteScalar()! > 0;
//        }

//        // ================= REGISTER (GUEST) =================
//        // RoleId = 2 → Guest / Customer
//        public void CreateUser(User user)
//        {
//            using var conn = new SqlConnection(_connStr);
//            conn.Open();

//            var cmd = new SqlCommand(@"
//                INSERT INTO Users
//                (FullName, Email, PasswordHash, Phone, Address, RoleId, CreatedAt, IsActive)
//                VALUES
//                (@FullName, @Email, @PasswordHash, @Phone, @Address, 2, GETDATE(), 1)",
//                conn);

//            cmd.Parameters.AddWithValue("@FullName", user.FullName);
//            cmd.Parameters.AddWithValue("@Email", user.Email);
//            cmd.Parameters.AddWithValue("@PasswordHash", HashPassword(user.PasswordHash));
//            cmd.Parameters.AddWithValue("@Phone", (object?)user.Phone ?? DBNull.Value);
//            cmd.Parameters.AddWithValue("@Address", (object?)user.Address ?? DBNull.Value);

//            cmd.ExecuteNonQuery();
//        }
//    }
//}
using Microsoft.Data.SqlClient;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using web_fastfood_Snakoo.Models;

namespace web_fastfood_Snakoo.DAL
{
    public class UserDAL
    {
        private readonly string _connStr;

        public UserDAL(IConfiguration configuration)
        {
            _connStr = configuration.GetConnectionString("FastFoodDB")!;
        }

        // ================= HASH PASSWORD =================
        // PHẢI public static để Controller gọi được
        public static string HashPassword(string password)
        {
            using SHA256 sha = SHA256.Create();
            byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes);
        }

        // ================= LOGIN (GIỐNG MẪU) =================
        public User? GetUserByEmail(string email)
        {
            using var conn = new SqlConnection(_connStr);
            conn.Open();

            var cmd = new SqlCommand(
                "SELECT * FROM Users WHERE Email = @email AND IsActive = 1",
                conn);

            cmd.Parameters.AddWithValue("@email", email);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new User
                {
                    UserId = reader.GetInt32("UserId"),
                    FullName = reader.GetString("FullName"),
                    Email = reader.GetString("Email"),
                    PasswordHash = reader.GetString("PasswordHash"),
                    Phone = reader.IsDBNull("Phone") ? null : reader.GetString("Phone"),
                    Address = reader.IsDBNull("Address") ? null : reader.GetString("Address"),
                    RoleId = reader.GetInt32("RoleId"),
                    IsActive = reader.GetBoolean("IsActive")
                };
            }
            return null;
        }

        // ================= CHECK EMAIL =================
        public bool EmailExists(string email)
        {
            using var conn = new SqlConnection(_connStr);
            conn.Open();

            var cmd = new SqlCommand(
                "SELECT COUNT(*) FROM Users WHERE Email = @email",
                conn);

            cmd.Parameters.AddWithValue("@email", email);
            return (int)cmd.ExecuteScalar()! > 0;
        }

        // ================= REGISTER (GUEST) =================
        // RoleId = 2 → Guest / Customer
        public void CreateUser(User user)
        {
            using var conn = new SqlConnection(_connStr);
            conn.Open();

            var cmd = new SqlCommand(@"
                INSERT INTO Users
                (FullName, Email, PasswordHash, Phone, Address, RoleId, CreatedAt, IsActive)
                VALUES
                (@FullName, @Email, @PasswordHash, @Phone, @Address, 2, GETDATE(), 1)",
                conn);

            cmd.Parameters.AddWithValue("@FullName", user.FullName);
            cmd.Parameters.AddWithValue("@Email", user.Email);
            cmd.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
            cmd.Parameters.AddWithValue("@Phone", (object?)user.Phone ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Address", (object?)user.Address ?? DBNull.Value);

            cmd.ExecuteNonQuery();
        }
    }
}

