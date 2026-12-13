
using System;
using System.Data;
using System.Security.Cryptography;
using Microsoft.Data.SqlClient;

namespace week6_secure
{
    public static class DatabaseHelper
    {
        private static readonly string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Week6DB;Integrated Security=True;";

        private static byte[] CreateHash(string password, byte[] salt)
        {
            return Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                600_000,
                HashAlgorithmName.SHA256,
                32
            );
        }

        public static void RegisterUser(string username, string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            byte[] hash = CreateHash(password, salt);

            using (SqlConnection connection =
                   new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"INSERT INTO Users
                    (Username, Salt, Hash)
                    VALUES (@Username, @Salt, @Hash)";

                using (SqlCommand command =
                       new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@Username",
                        SqlDbType.NVarChar, 50).Value = username;

                    command.Parameters.Add("@Salt",
                        SqlDbType.VarBinary, 16).Value = salt;

                    command.Parameters.Add("@Hash",
                        SqlDbType.VarBinary, 32).Value = hash;

                    command.ExecuteNonQuery();
                }
            }
        }

        public static bool VerifyUser(string username, string password)
        {
            using (SqlConnection connection =
                   new SqlConnection(connectionString))
            {
                connection.Open();

                string query =
                    "SELECT Salt, Hash FROM Users WHERE Username = @Username";

                using (SqlCommand command =
                       new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@Username",
                        SqlDbType.NVarChar, 50).Value = username;

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                            return false;

                        byte[] salt = (byte[])reader["Salt"];
                        byte[] storedHash = (byte[])reader["Hash"];

                        byte[] enteredHash = CreateHash(password, salt);

                        return CryptographicOperations.FixedTimeEquals(
                            enteredHash, storedHash);
                    }
                }
            }
        }
    }
}
