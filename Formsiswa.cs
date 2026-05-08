using Microsoft.Data.SqlClient;
using System.Data;
using System.Windows.Forms;

namespace dbl_siswa
{
    public partial class Formsiswa : Form
    {
        public Formsiswa()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Formsiswa_Load(object sender, EventArgs e)
        {
            TampilData();
        }
        private void TampilData()
        {
            using (SqlConnection conn = Koneksi.GetConnection())
            {

                try
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM siswa", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    datasiswa.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }

            }
        }

        private void btnsmpn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tbnisn.Text))
            {
                MessageBox.Show("NISN tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = Koneksi.GetConnection())
            {
                try
                {
                    conn.Open();

                    //validasi nisn 
                    string queryCek = "SELECT COUNT(*) FROM siswa WHERE nisn = @nisn";
                    SqlCommand cmdCek = new SqlCommand(queryCek, conn);
                    cmdCek.Parameters.AddWithValue("@nisn", tbnisn.Text.Trim());

                    int jumlasiswa = (int)cmdCek.ExecuteScalar();

                    if (jumlasiswa > 0)
                    {
                        MessageBox.Show("Maaf, NISN " + tbnisn.Text + " sudah terdaftar disistem!",
                            "Data Duplikat", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        tbnisn.Focus();
                        return;
                    }

                    //proses simpan
                    string jk = jkl.Checked ? "Laki laki" : "Perempuan";
                    List<string> daftarhobi = new List<string>();
                    if (cbhobinulis.Checked) daftarhobi.Add("Membaca");
                    if (cbhobibaca.Checked) daftarhobi.Add("Menulis");
                    string hobiterpilih = string.Join(", ", daftarhobi);

                    string querysimpan = "INSERT INTO siswa VALUES (@nisn, @nama, @jenis_kelamin, @tanggal_lahir, @alamat, @jurusan, @hobi)";
                    SqlCommand cmdsimpan = new SqlCommand(querysimpan, conn);
                    cmdsimpan.Parameters.AddWithValue("@nisn", tbnisn.Text);
                    cmdsimpan.Parameters.AddWithValue("@nama", tbnama.Text);
                    cmdsimpan.Parameters.AddWithValue("@jenis_kelamin", jk);
                    cmdsimpan.Parameters.AddWithValue("@tanggal_lahir", dtpttl.Value);
                    cmdsimpan.Parameters.AddWithValue("@alamat", tbbalamat.Text);
                    cmdsimpan.Parameters.AddWithValue("@jurusan", cbjurusan.Text);
                    cmdsimpan.Parameters.AddWithValue("@hobi", hobiterpilih);

                    cmdsimpan.ExecuteNonQuery();
                    MessageBox.Show("Data Berhasil Disimpan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    TampilData();
                    Bersihkan();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Terjadi kesalahan sistem: " + ex.Message, "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void Bersihkan()
        {
            tbnisn.Clear();
            tbnama.Clear();
            jkl.Checked = false;
            jkp.Checked = false;
            dtpttl.Value = DateTime.Now;
            tbbalamat.Clear();
            cbjurusan.SelectedIndex = -1;
            cbhobinulis.Checked = false;
            cbhobibaca.Checked = false;
        }

        private void datasiswa_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = datasiswa.Rows[e.RowIndex];
                tbnisn.Text = row.Cells["nisn"].Value.ToString();
                tbnisn.Enabled = false;
                tbnisn.Text = row.Cells["nisn"].Value.ToString();
                tbnama.Text = row.Cells["nama"].Value.ToString();
                tbbalamat.Text = row.Cells["alamat"].Value.ToString();
                cbjurusan.Text = row.Cells["jurusan"].Value.ToString();
                dtpttl.Value = Convert.ToDateTime(row.Cells["tanggal_lahir"].Value);

                string jk = row.Cells["jenis_kelamin"].Value.ToString();
                if (jk == "Laki laki") jkl.Checked = true;
                else jkp.Checked = true;

                string hobi = row.Cells["hobi"].Value.ToString();
                cbhobinulis.Checked = hobi.Contains("Menulis");
                cbhobibaca.Checked = hobi.Contains("Membaca");
            }
        }

        private void btnhps_Click(object sender, EventArgs e)
        {
            if (datasiswa.CurrentRow == null || datasiswa.CurrentRow.Index < 0)
            {
                MessageBox.Show("Silahkan pilih baris data ditabel yang ingin dihapus!",
                    "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string nisnterpilih = datasiswa.CurrentRow.Cells["nisn"].Value.ToString().Trim();
            string namaterpilih = datasiswa.CurrentRow.Cells["nama"].Value.ToString().Trim();

            DialogResult konfirmasi = MessageBox.Show($"Apakah yakin anda ingin menghapus siswa:\n\nNISN: {nisnterpilih}\nNama: {namaterpilih}?",
                "konfirmasi hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (konfirmasi == DialogResult.Yes)
            {
                using (SqlConnection conn = Koneksi.GetConnection())
                {
                    try
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand("DELETE FROM siswa WHERE nisn = @nisn", conn);
                        cmd.Parameters.AddWithValue("@nisn", nisnterpilih);

                        int hasil = cmd.ExecuteNonQuery();
                        if (hasil > 0)
                        {
                            MessageBox.Show("Data berhasil dihapus dari database.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            TampilData();
                            Bersihkan();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Gagal menghapus data. \nDetail: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                }
            }
        }

        private void btnedit_Click(object sender, EventArgs e)
        {
            string jk = jkl.Checked ? "Laki laki" : "Perempuan";

            List<string> daftarhobi = new List<string>();
            if (cbhobibaca.Checked) daftarhobi.Add("Membaca");
            if (cbhobinulis.Checked) daftarhobi.Add("Menulis");

            string hobiterpilih = string.Join(",", daftarhobi);

            using (SqlConnection conn = Koneksi.GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = "UPDATE siswa SET nama=@nama, jenis_kelamin=@jk, " +
                                   "tanggal_lahir=@tgl, alamat=@alamat, jurusan=@jurusan, " +
                                   "hobi=@hobi WHERE nisn=@nisn";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@nisn", tbnisn.Text.Trim());
                    cmd.Parameters.AddWithValue("@nama", tbnama.Text.Trim());
                    cmd.Parameters.AddWithValue("@jk", jk);
                    cmd.Parameters.AddWithValue("@tgl", SqlDbType.Date).Value = dtpttl.Value.Date;
                    cmd.Parameters.AddWithValue("@alamat", tbbalamat.Text.Trim());
                    cmd.Parameters.AddWithValue("@jurusan", cbjurusan.Text);
                    cmd.Parameters.AddWithValue("@hobi", hobiterpilih);

                    int rowAffected = cmd.ExecuteNonQuery();

                    if (rowAffected > 0)
                    {
                        MessageBox.Show("Data siswa berhasil diperbarui ke sistem.",
                                "Update berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        TampilData();
                        Bersihkan();
                    }
                    else
                    {
                        MessageBox.Show("Data tidak ditemukan. Pastikan NISN benar.",
                                        "Data tidak ada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Terjadi kendala saat memperbarui data ke database. \nDetail: " + ex.Message,
                                    "Kesalahan Sistem", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        private void btnbtl_Click(object sender, EventArgs e)
        {
            Bersihkan();
        }

        private void btncari_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = Koneksi.GetConnection())
            {
                try
                {
                    conn.Open();
                    //mencari berdasarkaan nisn atau nama siswa
                    string query = "SELECT * FROM siswa WHERE nama LIKE @cari OR nisn LIKE @cari";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    da.SelectCommand.Parameters.AddWithValue("@cari", "%" + tbcari.Text + "%");

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    datasiswa.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal melakukan pencarian: " + ex.Message, "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }

        private void tbcari_TextChanged(object sender, EventArgs e)
        {
        }
    }

}
