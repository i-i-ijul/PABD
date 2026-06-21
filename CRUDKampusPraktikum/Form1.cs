using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CRUDKampusPraktikum
{
    public partial class Form1 : Form
    {
        private BindingSource bindingSource = new BindingSource();
        private DataTable dtMahasiswa = new DataTable();

        private readonly SqlConnection conn;
        private readonly String connectionString =
            "Data Source = IJULLL\\IJULGANTENG;Initial Catalog = DBAkademikADO; Integrated Security = True";

        private void ConnectDatabase()
        {
            try
            {
                if (conn.State == System.Data.ConnectionState.Closed)
                {
                    conn.Open();
                }

                MessageBox.Show("Koneksi berhasil");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Koneksi gagal: " + ex.Message);
            }
        }

        public Form1()
        {
            InitializeComponent();
            conn = new SqlConnection(connectionString);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void cmbJK_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnLoad_Click_1(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnConnect_Click_1(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    MessageBox.Show("Koneksi berhasil");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Koneksi gagal: " + ex.Message);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbJK.Items.Clear();
            cmbJK.Items.Add("L");
            cmbJK.Items.Add("P");

            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.CellClick += dataGridView1_CellContentClick;
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            SqlConnection conn =
                new SqlConnection(connectionString);

            conn.Open();

            SqlTransaction trans =
                conn.BeginTransaction();

            try
            {
                SqlCommand cmd =
                    new SqlCommand(
                        "sp_INSERTMAHASISWA",
                        conn,
                        trans);

                cmd.CommandType =
                    CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue(
                    "@NIM",
                    txtNIM.Text);

                cmd.Parameters.AddWithValue(
                    "@NAMA",
                    txtNama.Text);

                cmd.Parameters.AddWithValue(
                    "@JENISKELAMIN",
                    cmbJK.Text);

                cmd.Parameters.AddWithValue(
                    "@TANGGALLAHIR",
                    dtpTanggalLahir.Value.Date);

                cmd.Parameters.AddWithValue(
                    "@ALAMAT",
                    txtAlamat.Text);

                cmd.Parameters.AddWithValue(
                    "@KODEPRODI",
                    txtKodeProdi.Text);

                cmd.Parameters.AddWithValue(
                    "@TANGGALDAFTAR",
                    DateTime.Now);

                cmd.ExecuteNonQuery();

                SqlCommand cmdLog =
                    new SqlCommand(
                        @"INSERT INTO LOGAKTIVITASSALAH
            (AKTIVITAS, WAKTU)
            VALUES
            (@AKTIVITAS, GETDATE())",
                        conn,
                        trans);
                cmdLog.Parameters.AddWithValue(
                    "@AKTIVITAS",
                    "INSERT MAHASISWA : " +
                    txtNIM.Text);

                cmdLog.ExecuteNonQuery();

                trans.Commit();

                MessageBox.Show(
                    "Yeay, Data Berhasil Ditambahin!");

                LoadData();
            }

            catch (SqlException ex)
            {
                trans.Rollback();

                SimpanLog(
                    "ROLLBACK INSERT : " +
                    ex.Message);

                MessageBox.Show(
                    ex.Message);
            }
            catch (Exception ex)
            {
                trans.Rollback();

                SimpanLog(
                    "GENERAL ERROR : " +
                    ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (SqlConnection ijul = new SqlConnection(connectionString))
            {
                using (SqlCommand luji = new SqlCommand("sp_UPDATEMAHASISWA", ijul))
                {
                    luji.CommandType = CommandType.StoredProcedure;

                    luji.Parameters.AddWithValue("@NIM", txtNIM.Text);
                    luji.Parameters.AddWithValue("@NAMA", txtNama.Text);
                    luji.Parameters.AddWithValue("@JENISKELAMIN", cmbJK.Text);
                    luji.Parameters.AddWithValue("@TANGGALLAHIR", dtpTanggalLahir.Value.Date);
                    luji.Parameters.AddWithValue("@ALAMAT", txtAlamat.Text);
                    luji.Parameters.AddWithValue("@KODEPRODI", txtKodeProdi.Text);


                    ijul.Open();
                    luji.ExecuteNonQuery();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            using (SqlConnection ijul = new SqlConnection(connectionString))
            {
                using (SqlCommand luji = new SqlCommand("sp_DELETEMAHASISWA", ijul))
                {
                    luji.CommandType = CommandType.StoredProcedure;

                    luji.Parameters.Add("@NIM", SqlDbType.Char, 11).Value = txtNIM.Text;

                    ijul.Open();
                    int rowsAffected = luji.ExecuteNonQuery();

                    if (rowsAffected < 0)
                        MessageBox.Show("Data Berhasil Dihapus");
                    else
                        MessageBox.Show("Data tidak ditemukan");
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtNIM.Text = row.Cells["NIM"].Value.ToString();
                txtNama.Text = row.Cells["Nama"].Value.ToString();
                cmbJK.Text = row.Cells["JenisKelamin"].Value.ToString();
                txtAlamat.Text = row.Cells["Alamat"].Value.ToString();
                txtKodeProdi.Text = row.Cells["KodeProdi"].Value.ToString();
            }
        }

        private void ClearForm()
        {
            txtNIM.Clear();
            txtNama.Clear();
            cmbJK.SelectedIndex = -1;
            txtAlamat.Clear();
            txtKodeProdi.Clear();
            dtpTanggalLahir.Value = DateTime.Now;
            txtNIM.Focus();
        }

        private void FormMahasiswa_Load(object sender, EventArgs e)
        {
            cmbJK.DataSource = new string[] { "L", "P" };

            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            bindingNavigator1.BindingSource = bindingSource;

            LoadData();
        }

        private void LoadData()
        {
            using (SqlConnection ijul = new SqlConnection(connectionString))
            {
                using (SqlCommand luji = new SqlCommand("sp_GetMahasiswa", ijul))
                {
                    luji.CommandType = CommandType.StoredProcedure;

                    using (SqlDataAdapter da = new SqlDataAdapter(luji))
                    {
                        dtMahasiswa = new DataTable();
                        da.Fill(dtMahasiswa);

                        bindingSource.DataSource = dtMahasiswa;
                        dataGridView1.DataSource = bindingSource;

                        BindControls();
                    }
                }
            }

            HitungTotal();
        }


        private void BindControls()
        {
            txtNIM.DataBindings.Clear();
            txtNama.DataBindings.Clear();
            cmbJK.DataBindings.Clear();
            dtpTanggalLahir.DataBindings.Clear();
            txtAlamat.DataBindings.Clear();
            txtKodeProdi.DataBindings.Clear();


            txtNIM.DataBindings.Add("Text", bindingSource, "NIM");
            txtNama.DataBindings.Add("Text", bindingSource, "Nama");
            cmbJK.DataBindings.Add("Text", bindingSource, "JenisKelamin");
            dtpTanggalLahir.DataBindings.Add("Value", bindingSource, "TanggalLahir");
            txtAlamat.DataBindings.Add("Text", bindingSource, "Alamat");
            txtKodeProdi.DataBindings.Add("Text", bindingSource, "KodeProdi");
        }

        private void btnResetData_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection ijul = new SqlConnection(connectionString))
                {
                    ijul.Open();

                    string query = @"
                        IF OBJECT_ID('dbo.MAHASISWA_BACKUP') IS NOT NULL
                        BEGIN
                            DELETE FROM dbo.MAHASISWA;
                            INSERT INTO dbo.MAHASISWA
                            SELECT * FROM dbo.MAHASISWA_BACKUP;
                        END";

                    using (SqlCommand cmd = new SqlCommand(query, ijul))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Data berhasil direset");
                LoadData();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnTestInjection_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    using (SqlConnection conn =
                    new SqlConnection(connectionString))
                    {
                        string query =
                        "UPDATE MAHASISWA SET NAMA ='" +
                        txtNama.Text +
                        "' WHERE NIM='" +
                        txtNIM.Text + "'";

                        SqlCommand cmd =
                        new SqlCommand(query, conn);

                        conn.Open();

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Update Berhasil");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void HitungTotal()
        {
            try
            {
                using (SqlConnection ijul = new SqlConnection(connectionString))
                {
                    using (SqlCommand luji = new SqlCommand("sp_COUNTMAHASISWA", ijul))
                    {
                        luji.CommandType = CommandType.StoredProcedure;

                        SqlParameter outputParam = new SqlParameter("@Total", SqlDbType.Int);
                        outputParam.Direction = ParameterDirection.Output;
                        luji.Parameters.Add(outputParam);

                        ijul.Open();
                        luji.ExecuteNonQuery();

                        lblTotal.Text = "Total Mahasiswa: " + outputParam.Value.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal Totalin Mahasiswa: " + ex.Message);
            }
        }

        private void SimpanLog(string pesan)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO LogError
                   VALUES(GETDATE(), @PESAN)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PESAN", pesan);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
