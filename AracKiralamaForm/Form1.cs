using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AracKiralamaForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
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
    }
    }
    