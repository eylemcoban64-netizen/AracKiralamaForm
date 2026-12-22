using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace AracKiralamaForm
{
    public partial class Form1 : Form
    {
        private int seciliKiralamaId = 0;
        private string baglantiCumlesi = ConfigurationManager.ConnectionStrings["AracKiralamaConn"].ConnectionString;
            public Form1()
        {
            InitializeComponent();
            TemaUygula(); // <-- Bunu ekle
        }

        private void TemaUygula()
        {
            this.BackColor = Color.FromArgb(244, 246, 249);
            this.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            this.MinimumSize = new Size(860, 560);

            foreach (Control c in this.Controls)
            {
                if (c is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.Height = 36;
                    btn.ForeColor = Color.White;
                    btn.BackColor = btn.Text.Contains("Sil")
                        ? Color.FromArgb(190, 55, 55)
                        : btn.Text.Contains("Ekle")
                            ? Color.FromArgb(37, 99, 235)
                            : Color.FromArgb(51, 65, 85);
                    btn.Cursor = Cursors.Hand;
                }
                else if (c is TextBox tb)
                {
                    tb.BorderStyle = BorderStyle.FixedSingle;
                    tb.BackColor = Color.White;
                    tb.ForeColor = Color.FromArgb(15, 23, 42);
                }
                else if (c is Label lbl)
                {
                    lbl.ForeColor = Color.FromArgb(30, 41, 59);
                }
                else if (c is DataGridView dgv)
                {
                    dgv.BackgroundColor = Color.White;
                    dgv.BorderStyle = BorderStyle.None;
                    dgv.EnableHeadersVisualStyles = false;
                    dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
                    dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                    dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
                    dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
                    dgv.RowTemplate.Height = 28;
                    dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
        }
        

        private string BaglantiCumlesi()
        {
            return ConfigurationManager.ConnectionStrings["AracKiralamaConn"].ConnectionString;
        }

        private void VerileriYukle(string sqlVeyaSp, CommandType komutTipi = CommandType.Text)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(BaglantiCumlesi()))
                using (SqlCommand cmd = new SqlCommand(sqlVeyaSp, conn))
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    cmd.CommandType = komutTipi;
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bağlantı veya sorgu hatası: " + ex.Message);
            }
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            string sql = @"
        SELECT
            v.plate_no       AS [Plaka],
            s.station_name   AS [İstasyon],
            v.brand          AS [Marka],
            v.model          AS [Model],
            v.daily_price    AS [Günlük Ücret],
            v.status         AS [Durum]
        FROM Table_Vehicles v
        LEFT JOIN Table_Stations s ON v.station_id = s.station_id";

            VerileriYukle(sql);
        }

        private void btnKiralamalar_Click(object sender, EventArgs e)
        {
            string sql = @"
        SELECT
            r.rental_id                 AS [Kiralama No],
            c.full_name                 AS [Müşteri],
            v.plate_no                  AS [Plaka],
            v.brand + ' ' + v.model     AS [Araç],
            r.total_price               AS [Toplam Tutar]
        FROM Table_Rentals r
        LEFT JOIN Table_Customers c ON r.customer_id = c.customer_id
        LEFT JOIN Table_Vehicles v  ON r.vehicle_id  = v.vehicle_id";

            VerileriYukle(sql);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            seciliKiralamaId = Convert.ToInt32(row.Cells[0].Value);

            if (row.Cells.Count > 4)
            {
                txtTutar.Text = row.Cells[4].Value?.ToString();
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMusteri.Text.Trim(), out int musteriId) ||
    !int.TryParse(txtPlaka.Text.Trim(), out int aracId) ||
    !decimal.TryParse(txtTutar.Text.Trim(), out decimal tutar))
            {
                MessageBox.Show("Müşteri, Araç (ID) ve Tutar alanlarına sayı gir.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Table_Rentals (customer_id, vehicle_id, total_price, start_date, end_date) VALUES (@cid, @vid, @price, @startDate, @endDate)", conn))
                {
                    DateTime baslangic = DateTime.Now;
                    cmd.Parameters.Add("@cid", SqlDbType.Int).Value = musteriId;
                    cmd.Parameters.Add("@vid", SqlDbType.Int).Value = aracId;
                    cmd.Parameters.Add("@price", SqlDbType.Decimal).Value = tutar;
                    cmd.Parameters.Add("@startDate", SqlDbType.DateTime).Value = baslangic;
                    cmd.Parameters.Add("@endDate", SqlDbType.DateTime).Value = baslangic.AddDays(1);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Eklendi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt eklenemedi: " + ex.Message);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliKiralamaId == 0) return;

            if (!int.TryParse(txtMusteri.Text.Trim(), out int musteriId) ||
                !int.TryParse(txtPlaka.Text.Trim(), out int aracId) ||
                !decimal.TryParse(txtTutar.Text.Trim(), out decimal tutar))
            {
                MessageBox.Show("Müşteri, Araç (ID) ve Tutar alanlarına sayı gir.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE Table_Rentals SET customer_id=@cid, vehicle_id=@vid, total_price=@price WHERE rental_id=@id", conn))
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = seciliKiralamaId;
                    cmd.Parameters.Add("@cid", SqlDbType.Int).Value = musteriId;
                    cmd.Parameters.Add("@vid", SqlDbType.Int).Value = aracId;
                    cmd.Parameters.Add("@price", SqlDbType.Decimal).Value = tutar;
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Güncellendi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncellenemedi: " + ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliKiralamaId == 0) return;

            using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
            using (SqlCommand cmd = new SqlCommand(
                "DELETE FROM Table_Rentals WHERE rental_id=@id", conn))
            {
                cmd.Parameters.AddWithValue("@id", seciliKiralamaId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        

        

            
        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
    }
    