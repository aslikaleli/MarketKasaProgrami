using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;
using System.IO;

namespace MarketKasaProgrami
{
    public class DatabaseHelper
    {
        private static string connectionString = $"Data Source={Path.Combine(Application.StartupPath, "MarketDb.db")};Version=3;";

        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(connectionString);
        }

        // ========== KULLANICI İŞLEMLERİ ==========
        public static DataRow ValidateUser(string username, string password)
        {
            try
            {
                using (SQLiteConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = "SELECT * FROM Users WHERE Username = @username AND Password = @password AND IsActive = 1";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password);

                        using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            if (dt.Rows.Count > 0)
                                return dt.Rows[0];
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return null;
        }

        // ========== ÜRÜN İŞLEMLERİ ==========

        // Tüm ürünleri getir
        public static DataTable GetAllProducts()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SQLiteConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT p.ProductID, p.ProductName, p.Barcode, 
                            c.CategoryName, p.Price, p.Stock, p.IsActive
                            FROM Products p
                            LEFT JOIN Categories c ON p.CategoryID = c.CategoryID
                            ORDER BY p.ProductName";

                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, conn))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ürün listesi yüklenirken hata: " + ex.Message);
            }
            return dt;
        }

        // Yeni ürün ekle
        public static bool AddProduct(string productName, string barcode, int categoryID, decimal price, int stock, int createdBy)
        {
            try
            {
                using (SQLiteConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = @"INSERT INTO Products (ProductName, Barcode, CategoryID, Price, Stock, CreatedBy) 
                                   VALUES (@name, @barcode, @category, @price, @stock, @createdBy)";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", productName);
                        cmd.Parameters.AddWithValue("@barcode", barcode);
                        cmd.Parameters.AddWithValue("@category", categoryID);
                        cmd.Parameters.AddWithValue("@price", price);
                        cmd.Parameters.AddWithValue("@stock", stock);
                        cmd.Parameters.AddWithValue("@createdBy", createdBy);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ürün eklenirken hata: " + ex.Message);
                return false;
            }
        }

        // Ürün ara (barkod veya isim)
        public static DataRow SearchProduct(string searchTerm)
        {
            try
            {
                using (SQLiteConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT p.*, c.CategoryName 
                                   FROM Products p
                                   LEFT JOIN Categories c ON p.CategoryID = c.CategoryID
                                   WHERE (p.Barcode = @search OR p.ProductName LIKE @searchLike) 
                                   AND p.IsActive = 1";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@search", searchTerm);
                        cmd.Parameters.AddWithValue("@searchLike", "%" + searchTerm + "%");

                        using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            if (dt.Rows.Count > 0)
                                return dt.Rows[0];
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ürün arama hatası: " + ex.Message);
            }
            return null;
        }

        // ========== KATEGORİ İŞLEMLERİ ==========

        public static DataTable GetAllCategories()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SQLiteConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = "SELECT * FROM Categories ORDER BY CategoryName";

                    using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, conn))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kategori listesi yüklenirken hata: " + ex.Message);
            }
            return dt;
        }

        // ========== SATIŞ İŞLEMLERİ ==========

        // Satış kaydet
        public static int CreateSale(int userID, decimal totalAmount, string paymentMethod)
        {
            try
            {
                using (SQLiteConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = "INSERT INTO Sales (UserID, TotalAmount, PaymentMethod) VALUES (@user, @total, @payment)";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@user", userID);
                        cmd.Parameters.AddWithValue("@total", totalAmount);
                        cmd.Parameters.AddWithValue("@payment", paymentMethod);

                        cmd.ExecuteNonQuery();

                        // Son eklenen SaleID'yi döndür
                        cmd.CommandText = "SELECT last_insert_rowid()";
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Satış kaydedilirken hata: " + ex.Message);
                return -1;
            }
        }

        // Satış detayı ekle
        public static bool AddSaleItem(int saleID, int productID, int quantity, decimal unitPrice, decimal totalPrice)
        {
            try
            {
                using (SQLiteConnection conn = GetConnection())
                {
                    conn.Open();

                    // Satış detayını ekle
                    string query = @"INSERT INTO SaleItems (SaleID, ProductID, Quantity, UnitPrice, TotalPrice) 
                                   VALUES (@sale, @product, @qty, @unit, @total)";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@sale", saleID);
                        cmd.Parameters.AddWithValue("@product", productID);
                        cmd.Parameters.AddWithValue("@qty", quantity);
                        cmd.Parameters.AddWithValue("@unit", unitPrice);
                        cmd.Parameters.AddWithValue("@total", totalPrice);

                        cmd.ExecuteNonQuery();
                    }

                    // Stok güncelle
                    string stockQuery = "UPDATE Products SET Stock = Stock - @qty WHERE ProductID = @product";
                    using (SQLiteCommand cmd = new SQLiteCommand(stockQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@qty", quantity);
                        cmd.Parameters.AddWithValue("@product", productID);
                        cmd.ExecuteNonQuery();
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Satış detayı eklenirken hata: " + ex.Message);
                return false;
            }
        }

        // Satış geçmişi
        public static DataTable GetSalesHistory(DateTime? startDate = null, DateTime? endDate = null)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SQLiteConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT s.SaleID, u.FullName as Kasiyer, s.TotalAmount, 
                                   s.PaymentMethod, s.SaleDate
                                   FROM Sales s
                                   INNER JOIN Users u ON s.UserID = u.UserID
                                   WHERE 1=1";

                    if (startDate.HasValue)
                        query += " AND DATE(s.SaleDate) >= DATE(@startDate)";
                    if (endDate.HasValue)
                        query += " AND DATE(s.SaleDate) <= DATE(@endDate)";

                    query += " ORDER BY s.SaleDate DESC";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        if (startDate.HasValue)
                            cmd.Parameters.AddWithValue("@startDate", startDate.Value.ToString("yyyy-MM-dd"));
                        if (endDate.HasValue)
                            cmd.Parameters.AddWithValue("@endDate", endDate.Value.ToString("yyyy-MM-dd"));

                        using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Satış geçmişi yüklenirken hata: " + ex.Message);
            }
            return dt;
        }
    }
}