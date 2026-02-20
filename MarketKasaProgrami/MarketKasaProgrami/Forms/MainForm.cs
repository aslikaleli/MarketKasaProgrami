using FormApplication;
using System;
using System.Data;
using System.Windows.Forms;

namespace MarketKasaProgrami.Forms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

            // Kullanıcı adını göster
            lblWelcome.Text = $"Hoş geldiniz, {Session.FullName}";

            // Menu butonlarını oluştur
            InitializeMenuButtons();

            // İlk açılışta ürün listesini göster
            LoadProductList();
        }

        // ========== BUTON OLU ŞTURMA ==========
        private void InitializeMenuButtons()
        {
            int yPos = 10;

            // ÜRÜNLER Başlığı
            AddLabel("ÜRÜNLER", yPos);
            yPos += 30;

            // Ürün Listesi Butonu
            AddButton("📦 Ürün Listesi", yPos, System.Drawing.Color.White, BtnProductList_Click);
            yPos += 45;

            // Yeni Ürün Butonu (Sadece Admin)
            if (Session.IsAdmin())
            {
                AddButton("➕ Yeni Ürün", yPos, System.Drawing.Color.LightGreen, BtnNewProduct_Click);
                yPos += 45;
            }

            // SATIŞLAR Başlığı
            yPos += 10;
            AddLabel("SATIŞLAR", yPos);
            yPos += 30;

            // Yeni Satış Butonu
            AddButton("🛒 Yeni Satış", yPos, System.Drawing.Color.LightBlue, BtnNewSale_Click);
            yPos += 45;

            // Satış Geçmişi Butonu
            AddButton("📊 Satış Geçmişi", yPos, System.Drawing.Color.White, BtnSalesHistory_Click);
            yPos += 45;

            // KATEGORİLER Başlığı (Sadece Admin)
            if (Session.IsAdmin())
            {
                yPos += 10;
                AddLabel("KATEGORİLER", yPos);
                yPos += 30;

                AddButton("📁 Kategori Yönetimi", yPos, System.Drawing.Color.White, BtnCategories_Click);
                yPos += 45;
            }

            // RAPORLAR Başlığı
            yPos += 10;
            AddLabel("RAPORLAR", yPos);
            yPos += 30;

            AddButton("📈 Günlük Rapor", yPos, System.Drawing.Color.White, BtnDailyReport_Click);
            yPos += 45;

            // Çıkış Butonu (En Alta)
            AddButton("🚪 Çıkış Yap", 700, System.Drawing.Color.LightCoral, BtnLogout_Click, true);
        }

        // Label oluşturma helper
        private void AddLabel(string text, int yPos)
        {
            Label lbl = new Label
            {
                Text = text,
                Location = new System.Drawing.Point(10, yPos),
                Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold),
                AutoSize = true
            };
            panel1.Controls.Add(lbl);
        }

        // Buton oluşturma helper
        private void AddButton(string text, int yPos, System.Drawing.Color color, EventHandler onClick, bool anchor = false)
        {
            Button btn = new Button
            {
                Text = text,
                Location = new System.Drawing.Point(10, yPos),
                Size = new System.Drawing.Size(230, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = color,
                Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Regular)
            };

            if (anchor)
                btn.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            btn.Click += onClick;
            panel1.Controls.Add(btn);
        }

        // ========== BUTON EVENTLERİ ==========

        // Ürün Listesi
        private void BtnProductList_Click(object sender, EventArgs e)
        {
            LoadProductList();
        }

        // Yeni Ürün
        private void BtnNewProduct_Click(object sender, EventArgs e)
        {
            AddProductForm addForm = new AddProductForm();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                // Ürün eklendiyse listeyi yenile
                LoadProductList();
            }
        }

        // Yeni Satış
        private void BtnNewSale_Click(object sender, EventArgs e)
        {
            SalesForm salesForm = new SalesForm();
            if (salesForm.ShowDialog() == DialogResult.OK)
            {
                // Satış tamamlandıysa, satış geçmişini yenile
                LoadSalesHistory();
                MessageBox.Show("Satış başarıyla kaydedildi!", "Başarılı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Satış Geçmişi
        private void BtnSalesHistory_Click(object sender, EventArgs e)
        {
            LoadSalesHistory();
        }

        // Kategoriler
        private void BtnCategories_Click(object sender, EventArgs e)
        {
            LoadCategories();
        }

        // Günlük Rapor
        private void BtnDailyReport_Click(object sender, EventArgs e)
        {
            LoadDailyReport();
        }

        // Çıkış Yap
        private void BtnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Çıkış yapmak istediğinize emin misiniz?",
                "Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Session.Clear();

                LoginForm loginForm = new LoginForm();
                loginForm.Show();
                this.Close();
            }
        }

        // ========== VERİ YÜKLEME FONKSİYONLARI ==========

        // Ürün Listesi
        private void LoadProductList()
        {
            try
            {
                DataTable dt = DatabaseHelper.GetAllProducts();

                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show("Veritabanında hiç ürün yok!", "Bilgi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgvData.DataSource = null;
                    return;
                }

                dgvData.DataSource = dt;

                // Index ile güvenli erişim
                try
                {
                    // Kolon 0: ProductID
                    dgvData.Columns[0].HeaderText = "ID";

                    // Kolon 1: ProductName
                    dgvData.Columns[1].HeaderText = "Ürün Adı";

                    // Kolon 2: Barcode
                    dgvData.Columns[2].HeaderText = "Barkod";

                    // Kolon 3: CategoryName
                    dgvData.Columns[3].HeaderText = "Kategori";

                    // Kolon 4: Price
                    dgvData.Columns[4].HeaderText = "Fiyat (₺)";
                    dgvData.Columns[4].DefaultCellStyle.Format = "C2";

                    // Kolon 5: Stock
                    dgvData.Columns[5].HeaderText = "Stok";

                    // Kolon 6: IsActive
                    dgvData.Columns[6].HeaderText = "Aktif";
                }
                catch (Exception ex)
                {
                    // Kolon ayarlama hatası önemli değil, devam et
                    System.Diagnostics.Debug.WriteLine("Kolon ayarlama hatası: " + ex.Message);
                }

                this.Text = $"Market Kasa Programı - Ürün Listesi ({dt.Rows.Count} ürün)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ürün listesi yüklenirken hata: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Satış Geçmişi
        private void LoadSalesHistory()
        {
            try
            {
                DataTable dt = DatabaseHelper.GetSalesHistory();

                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show("Henüz hiç satış yok!", "Bilgi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgvData.DataSource = null;
                    return;
                }

                dgvData.DataSource = dt;

                try
                {
                    dgvData.Columns[0].HeaderText = "Fiş No";
                    dgvData.Columns[0].Width = 80;
                    dgvData.Columns[1].HeaderText = "Kasiyer";
                    dgvData.Columns[2].HeaderText = "Toplam (₺)";
                    dgvData.Columns[2].DefaultCellStyle.Format = "C2";
                    dgvData.Columns[3].HeaderText = "Ödeme Yöntemi";
                    dgvData.Columns[4].HeaderText = "Tarih";
                }
                catch { }

                this.Text = $"Market Kasa Programı - Satış Geçmişi ({dt.Rows.Count} satış)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Satış geçmişi yüklenirken hata: " + ex.Message);
            }
        }

        // Kategoriler
        private void LoadCategories()
        {
            try
            {
                DataTable dt = DatabaseHelper.GetAllCategories();

                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show("Veritabanında hiç kategori yok!", "Bilgi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgvData.DataSource = null;
                    return;
                }

                dgvData.DataSource = dt;

                try
                {
                    dgvData.Columns[0].HeaderText = "ID";
                    dgvData.Columns[0].Width = 50;
                    dgvData.Columns[1].HeaderText = "Kategori Adı";
                    dgvData.Columns[2].HeaderText = "Oluşturma Tarihi";
                }
                catch { }

                this.Text = $"Market Kasa Programı - Kategoriler ({dt.Rows.Count} kategori)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kategori listesi yüklenirken hata: " + ex.Message);
            }
        }

        // Günlük Rapor
        private void LoadDailyReport()
        {
            try
            {
                DateTime today = DateTime.Today;
                DataTable dt = DatabaseHelper.GetSalesHistory(today, today);

                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show("Bugün henüz satış yok!", "Bilgi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgvData.DataSource = null;
                    this.Text = "Market Kasa Programı - Günlük Rapor (0 satış - Toplam: 0,00 ₺)";
                    return;
                }

                dgvData.DataSource = dt;

                try
                {
                    dgvData.Columns[0].HeaderText = "Fiş No";
                    dgvData.Columns[1].HeaderText = "Kasiyer";
                    dgvData.Columns[2].HeaderText = "Toplam (₺)";
                    dgvData.Columns[2].DefaultCellStyle.Format = "C2";
                    dgvData.Columns[3].HeaderText = "Ödeme Yöntemi";
                    dgvData.Columns[4].HeaderText = "Tarih";
                }
                catch { }

                // Günlük toplam hesapla
                decimal dailyTotal = 0;
                foreach (DataRow row in dt.Rows)
                {
                    dailyTotal += Convert.ToDecimal(row["TotalAmount"]);
                }

                this.Text = $"Market Kasa Programı - Günlük Rapor ({dt.Rows.Count} satış - Toplam: {dailyTotal:C2})";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Günlük rapor yüklenirken hata: " + ex.Message);
            }
        }
    }
}