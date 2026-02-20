using FormApplication;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace MarketKasaProgrami.Forms
{
    public partial class SalesForm : Form
    {
        private DataTable cartTable;
        private decimal totalAmount = 0;

        public SalesForm()
        {
            InitializeComponent();
            InitializeCart();
            UpdateTotals();

            // Enter tuşu ile arama
            txtSearch.KeyDown += TxtSearch_KeyDown;

            // Nakit seçili olsun
            rbCash.Checked = true;
        }

        // Sepet DataTable'ını hazırla
        private void InitializeCart()
        {
            cartTable = new DataTable();
            cartTable.Columns.Add("ProductID", typeof(int));
            cartTable.Columns.Add("UrunAdi", typeof(string));
            cartTable.Columns.Add("Fiyat", typeof(decimal));
            cartTable.Columns.Add("Adet", typeof(int));
            cartTable.Columns.Add("Toplam", typeof(decimal));

            dgvCart.DataSource = cartTable;

            // Index ile kolonları ayarla (daha güvenli)
            try
            {
                dgvCart.Columns[0].Visible = false; // ProductID
                dgvCart.Columns[1].HeaderText = "Ürün Adı";
                dgvCart.Columns[2].HeaderText = "Fiyat (₺)";
                dgvCart.Columns[2].DefaultCellStyle.Format = "C2";
                dgvCart.Columns[3].HeaderText = "Adet";
                dgvCart.Columns[4].HeaderText = "Toplam (₺)";
                dgvCart.Columns[4].DefaultCellStyle.Format = "C2";
            }
            catch { }

            // Sil butonu ekle
            DataGridViewButtonColumn deleteButton = new DataGridViewButtonColumn();
            deleteButton.Name = "Delete";
            deleteButton.HeaderText = "Sil";
            deleteButton.Text = "❌";
            deleteButton.UseColumnTextForButtonValue = true;
            deleteButton.Width = 50;
            dgvCart.Columns.Add(deleteButton);

            // Buton click event
            dgvCart.CellContentClick += DgvCart_CellContentClick;
        }
        // Enter tuşu ile arama
        private void TxtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSearch_Click(sender, e);
                e.SuppressKeyPress = true;
            }
        }

        // Ara butonu
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                MessageBox.Show("Lütfen barkod veya ürün adı girin!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Ürünü ara
            DataRow product = DatabaseHelper.SearchProduct(txtSearch.Text.Trim());

            if (product != null)
            {
                AddToCart(product);
                txtSearch.Clear();
                txtSearch.Focus();
            }
            else
            {
                MessageBox.Show("Ürün bulunamadı!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSearch.SelectAll();
            }
        }

        // Sepete ürün ekle
        private void AddToCart(DataRow product)
        {
            int productID = Convert.ToInt32(product["ProductID"]);
            string productName = product["ProductName"].ToString();
            decimal price = Convert.ToDecimal(product["Price"]);
            int currentStock = Convert.ToInt32(product["Stock"]);

            // Stok kontrolü
            if (currentStock <= 0)
            {
                MessageBox.Show("Bu ürün stokta yok!", "Stok Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Sepette zaten var mı kontrol et
            bool found = false;
            foreach (DataRow row in cartTable.Rows)
            {
                if (Convert.ToInt32(row["ProductID"]) == productID)
                {
                    int currentQty = Convert.ToInt32(row["Adet"]);

                    // Stok yeterli mi?
                    if (currentQty + 1 > currentStock)
                    {
                        MessageBox.Show($"Stokta sadece {currentStock} adet var!", "Stok Hatası",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    row["Adet"] = currentQty + 1;
                    row["Toplam"] = Convert.ToDecimal(row["Adet"]) * price;
                    found = true;
                    break;
                }
            }

            // Yeni ürün ekle
            if (!found)
            {
                DataRow newRow = cartTable.NewRow();
                newRow["ProductID"] = productID;
                newRow["UrunAdi"] = productName;  // ← BURADA DEĞİŞTİ
                newRow["Fiyat"] = price;
                newRow["Adet"] = 1;
                newRow["Toplam"] = price;
                cartTable.Rows.Add(newRow);
            }

            UpdateTotals();
        }

        // Sepetten sil butonu
        private void DgvCart_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvCart.Columns[e.ColumnIndex].Name == "Delete")
            {
                cartTable.Rows[e.RowIndex].Delete();
                UpdateTotals();
            }
        }

        // Toplamları güncelle
        private void UpdateTotals()
        {
            totalAmount = 0;

            foreach (DataRow row in cartTable.Rows)
            {
                totalAmount += Convert.ToDecimal(row["Toplam"]);
            }

            decimal kdv = totalAmount * 0.18m;
            decimal grandTotal = totalAmount + kdv;

            // Label'ları güncelle
            lblSubTotal.Text = $"Ara Toplam: {totalAmount:C2}";
            lblKDV.Text = $"KDV (%18): {kdv:C2}";
            lblGrandTotal.Text = $"GENEL TOPLAM: {grandTotal:C2}";
        }

        // Temizle butonu
        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            txtSearch.Focus();
        }

        // Satışı Tamamla
        private void btnComplete_Click(object sender, EventArgs e)
        {
            if (cartTable.Rows.Count == 0)
            {
                MessageBox.Show("Sepet boş!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Ödeme yöntemi seç
            string paymentMethod = "";
            if (rbCash.Checked) paymentMethod = "Nakit";
            else if (rbCard.Checked) paymentMethod = "Kredi Kartı";
            else if (rbTransfer.Checked) paymentMethod = "Havale";

            decimal kdv = totalAmount * 0.18m;
            decimal grandTotal = totalAmount + kdv;

            // Onay al
            DialogResult result = MessageBox.Show(
                $"Toplam Tutar: {grandTotal:C2}\nÖdeme: {paymentMethod}\n\nSatışı tamamlamak istiyor musunuz?",
                "Satış Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Satışı kaydet
                int saleID = DatabaseHelper.CreateSale(Session.UserID, grandTotal, paymentMethod);

                if (saleID > 0)
                {
                    // Her ürünü kaydet
                    foreach (DataRow row in cartTable.Rows)
                    {
                        int productID = Convert.ToInt32(row["ProductID"]);
                        int quantity = Convert.ToInt32(row["Adet"]);
                        decimal unitPrice = Convert.ToDecimal(row["Fiyat"]);
                        decimal itemTotal = Convert.ToDecimal(row["Toplam"]);

                        DatabaseHelper.AddSaleItem(saleID, productID, quantity, unitPrice, itemTotal);
                    }

                    MessageBox.Show($"Satış başarıyla tamamlandı!\nFiş No: {saleID}",
                        "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Satış kaydedilirken hata oluştu!", "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // İptal butonu
        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (cartTable.Rows.Count > 0)
            {
                DialogResult result = MessageBox.Show("Sepeti iptal etmek istediğinize emin misiniz?",
                    "İptal", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    this.Close();
                }
            }
            else
            {
                this.Close();
            }
        }
    }
}