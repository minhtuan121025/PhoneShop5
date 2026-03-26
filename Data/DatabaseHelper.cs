using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.Configuration;
using PhoneShop.Models;

namespace PhoneShop.Data
{
    public class DatabaseHelper
    {
        private static string connectionString =
            WebConfigurationManager.ConnectionStrings["PhoneShopDB"].ConnectionString;

        // ──────────────────────────────────────────────────────────────
        // PRODUCT METHODS
        // ──────────────────────────────────────────────────────────────

        public static PagedResult<Product> GetProductsPaged(
            int pageNumber, int pageSize,
            string searchTerm = null, int? productType = null)
        {
            var result = new PagedResult<Product>
            {
                Items = new List<Product>(),
                PageNumber = pageNumber,
                PageSize = pageSize,
                SearchTerm = searchTerm,
                FilterType = productType
            };

            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand("sp_GetProductsPaged", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PageNumber", pageNumber);
                cmd.Parameters.AddWithValue("@PageSize", pageSize);
                cmd.Parameters.AddWithValue("@SearchTerm",
                    string.IsNullOrEmpty(searchTerm) ? (object)DBNull.Value : searchTerm);
                cmd.Parameters.AddWithValue("@ProductType",
                    productType.HasValue ? (object)productType.Value : DBNull.Value);

                var outParam = new SqlParameter("@TotalRecords", SqlDbType.Int)
                    { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(outParam);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                    while (reader.Read())
                        result.Items.Add(MapProduct(reader));

                result.TotalRecords = (int)outParam.Value;
            }
            return result;
        }

        public static Product GetProductByID(int id)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(
                @"SELECT p.*, pt.TypeName FROM Product p
                  LEFT JOIN ProductType pt ON p.ProductType = pt.ProductTypeID
                  WHERE p.ProductID = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                    if (reader.Read()) return MapProduct(reader);
            }
            return null;
        }

        public static int InsertProduct(Product p)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(
                @"INSERT INTO Product(ProductName,PathImage,ProductType,Quantity,Unit,Price,Description,CreateDate,UpdateDate)
                  OUTPUT INSERTED.ProductID
                  VALUES(@name,@img,@type,@qty,@unit,@price,@desc,@create,@update)", conn))
            {
                SetProductParams(cmd, p);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public static bool UpdateProduct(Product p)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(
                @"UPDATE Product SET ProductName=@name,PathImage=@img,ProductType=@type,
                  Quantity=@qty,Unit=@unit,Price=@price,Description=@desc,UpdateDate=@update
                  WHERE ProductID=@id", conn))
            {
                SetProductParams(cmd, p);
                cmd.Parameters.AddWithValue("@id", p.ProductID);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static bool DeleteProduct(int id)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand("DELETE FROM Product WHERE ProductID=@id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static bool DeleteMultipleProducts(List<int> ids)
        {
            if (ids == null || ids.Count == 0) return false;
            var inClause = string.Join(",", ids);
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(
                $"DELETE FROM Product WHERE ProductID IN ({inClause})", conn))
            {
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static int CopyProduct(int id)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(
                @"INSERT INTO Product(ProductName,PathImage,ProductType,Quantity,Unit,Price,Description,CreateDate,UpdateDate)
                  OUTPUT INSERTED.ProductID
                  SELECT ProductName+N' (Copy)',PathImage,ProductType,Quantity,Unit,Price,Description,GETDATE(),GETDATE()
                  FROM Product WHERE ProductID=@id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                var result = cmd.ExecuteScalar();
                return result != null ? (int)result : 0;
            }
        }

        // ──────────────────────────────────────────────────────────────
        // PRODUCT TYPE METHODS
        // ──────────────────────────────────────────────────────────────

        public static List<ProductType> GetAllProductTypes()
        {
            var list = new List<ProductType>();
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand("SELECT * FROM ProductType ORDER BY TypeName", conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                    while (reader.Read())
                        list.Add(new ProductType
                        {
                            ProductTypeID = (int)reader["ProductTypeID"],
                            TypeName      = reader["TypeName"].ToString(),
                            Description   = reader["Description"]?.ToString()
                        });
            }
            return list;
        }

        // ──────────────────────────────────────────────────────────────
        // USER / AUTH METHODS
        // ──────────────────────────────────────────────────────────────

        public static User GetUserByCredentials(string username, string passwordHash)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(
                "SELECT * FROM Users WHERE Username=@u AND Password=@p", conn))
            {
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", passwordHash);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                    if (reader.Read())
                        return new User
                        {
                            UserID   = (int)reader["UserID"],
                            Username = reader["Username"].ToString(),
                            FullName = reader["FullName"]?.ToString(),
                            Email    = reader["Email"]?.ToString(),
                            Phone    = reader["Phone"]?.ToString(),
                            Role     = reader["Role"].ToString()
                        };
            }
            return null;
        }

        public static bool UsernameExists(string username)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(
                "SELECT COUNT(*) FROM Users WHERE Username=@u", conn))
            {
                cmd.Parameters.AddWithValue("@u", username);
                conn.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public static bool RegisterUser(User u)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(
                @"INSERT INTO Users(Username,Password,FullName,Email,Phone,Role,CreateDate)
                  VALUES(@u,@p,@fn,@em,@ph,'User',GETDATE())", conn))
            {
                cmd.Parameters.AddWithValue("@u",  u.Username);
                cmd.Parameters.AddWithValue("@p",  u.Password);
                cmd.Parameters.AddWithValue("@fn", u.FullName ?? "");
                cmd.Parameters.AddWithValue("@em", u.Email ?? "");
                cmd.Parameters.AddWithValue("@ph", u.Phone ?? "");
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ──────────────────────────────────────────────────────────────
        // HELPERS
        // ──────────────────────────────────────────────────────────────

        private static Product MapProduct(IDataReader r) => new Product
        {
            ProductID   = (int)r["ProductID"],
            ProductName = r["ProductName"].ToString(),
            PathImage   = r["PathImage"]?.ToString(),
            ProductType = r["ProductType"] == DBNull.Value ? (int?)null : (int)r["ProductType"],
            TypeName    = r.HasColumn("TypeName") ? r["TypeName"]?.ToString() : null,
            Quantity    = (int)r["Quantity"],
            Unit        = r["Unit"]?.ToString(),
            Price       = (decimal)r["Price"],
            Description = r["Description"]?.ToString(),
            CreateDate  = (DateTime)r["CreateDate"],
            UpdateDate  = (DateTime)r["UpdateDate"]
        };

        private static void SetProductParams(SqlCommand cmd, Product p)
        {
            cmd.Parameters.AddWithValue("@name",   p.ProductName);
            cmd.Parameters.AddWithValue("@img",    string.IsNullOrEmpty(p.PathImage) ? (object)DBNull.Value : p.PathImage);
            cmd.Parameters.AddWithValue("@type",   p.ProductType.HasValue ? (object)p.ProductType.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@qty",    p.Quantity);
            cmd.Parameters.AddWithValue("@unit",   string.IsNullOrEmpty(p.Unit) ? (object)DBNull.Value : p.Unit);
            cmd.Parameters.AddWithValue("@price",  p.Price);
            cmd.Parameters.AddWithValue("@desc",   string.IsNullOrEmpty(p.Description) ? (object)DBNull.Value : p.Description);
            cmd.Parameters.AddWithValue("@create", p.CreateDate);
            cmd.Parameters.AddWithValue("@update", DateTime.Now);
        }
    }

    // Extension method để check column existence
    public static class DataReaderExtensions
    {
        public static bool HasColumn(this IDataReader reader, string columnName)
        {
            for (int i = 0; i < reader.FieldCount; i++)
                if (reader.GetName(i).Equals(columnName, StringComparison.OrdinalIgnoreCase))
                    return true;
            return false;
        }
    }
}
