using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AplikasiPerpustakaan
{
    public partial class FormUtama : Form
    {
        // ================= DATA & VARIABEL UTAMA =================
        private readonly BindingList<Buku> _daftarBuku = new BindingList<Buku>();
        private readonly BindingList<Peminjam> _daftarPeminjam = new BindingList<Peminjam>();
        private readonly BindingList<PeminjamanBuku> _daftarPeminjaman = new BindingList<PeminjamanBuku>();

        private Image? _gambarTerpilih;
        private Image? _fotoTerpilih;
        private FormLogin? _formLogin;

        public FormUtama()
        {
            InitializeComponent();
            InisialisasiDataAwal();
            HubungkanEvent();
        }

        public FormUtama(string namaUser) : this()
        {
        }

        public FormUtama(FormLogin formLogin) : this()
        {
            _formLogin = formLogin;
        }

        // ================= INISIALISASI & EVENT =================
        private void InisialisasiDataAwal()
        {
            cmbStatusPeminjam.Items.Clear();
            cmbStatusPeminjam.Items.AddRange(new object[] { "Aktif", "Nonaktif" });
            if (cmbStatusPeminjam.Items.Count > 0)
                cmbStatusPeminjam.SelectedIndex = 0;

            cmbStatusPeminjaman.Items.Clear();
            cmbStatusPeminjaman.Items.AddRange(new object[] { "Dipinjam", "Dikembalikan", "Terlambat" });
            if (cmbStatusPeminjaman.Items.Count > 0)
                cmbStatusPeminjaman.SelectedIndex = 0;

            pbGambarBuku.SizeMode = PictureBoxSizeMode.Zoom;
            pbGambarBuku.BorderStyle = BorderStyle.FixedSingle;

            pbFotoPeminjam.SizeMode = PictureBoxSizeMode.Zoom;
            pbFotoPeminjam.BorderStyle = BorderStyle.FixedSingle;

            dgvBuku.DataSource = _daftarBuku;
            dgvPeminjam.DataSource = _daftarPeminjam;
            dgvPeminjaman.DataSource = _daftarPeminjaman;

            AturTampilanGrid(dgvBuku, punyaGambar: true);
            AturTampilanGrid(dgvPeminjam, punyaGambar: true);
            AturTampilanGrid(dgvPeminjaman, punyaGambar: false);

            ResetFormBuku();
            ResetFormPeminjam();
            ResetFormPeminjaman();
        }

        private void AturTampilanGrid(DataGridView dgv, bool punyaGambar)
        {
            if (dgv == null) return;

            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.ScrollBars = ScrollBars.Vertical;
            dgv.RowTemplate.Height = punyaGambar ? 70 : 30;

            foreach (DataGridViewColumn col in dgv.Columns)
            {
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                col.MinimumWidth = 60;
                col.FillWeight = 100;
                if (col is DataGridViewImageColumn imgCol)
                {
                    imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                    imgCol.FillWeight = 130;
                }
            }
        }

        private void HubungkanEvent()
        {
            // Tab Data Buku
            btnPilihGambarBuku.Click += BtnPilihGambarBuku_Click;
            btnTambahBuku.Click += BtnTambahBuku_Click;
            btnEditBuku.Click += BtnEditBuku_Click;
            btnHapusBuku.Click += BtnHapusBuku_Click;
            btnResetBuku.Click += (s, e) => ResetFormBuku();
            dgvBuku.CellClick += DgvBuku_CellClick;

            // Tab Data Peminjam
            btnPilihFotoPeminjam.Click += BtnPilihFotoPeminjam_Click;
            btnTambahPeminjam.Click += BtnTambahPeminjam_Click;
            btnEditPeminjam.Click += BtnEditPeminjam_Click;
            btnHapusPeminjam.Click += BtnHapusPeminjam_Click;
            btnResetPeminjam.Click += (s, e) => ResetFormPeminjam();
            dgvPeminjam.CellClick += DgvPeminjam_CellClick;

            // Tab Data Peminjaman
            btnSimpanPeminjaman.Click += BtnSimpanPeminjaman_Click;
            btnEditPeminjaman.Click += BtnEditPeminjaman_Click;
            btnHapusPeminjaman.Click += BtnHapusPeminjaman_Click;
            btnResetPeminjaman.Click += (s, e) => ResetFormPeminjaman();
            dgvPeminjaman.CellClick += DgvPeminjaman_CellClick;

            // Tombol Logout di luar TabControl
            btnLogout.Click += BtnLogout_Click;
        }

        // ================= HELPER GAMBAR =================
        private Image? PilihFileGambar(string judulDialog, string subFolder)
        {
            using OpenFileDialog ofd = new OpenFileDialog
            {
                Title = judulDialog,
                Filter = "File Gambar (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp",
                Multiselect = false
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                // Buat folder penyimpanan di dalam folder aplikasi agar file benar-benar tersalin
                string folderSimpan = Path.Combine(Application.StartupPath, "FolderGambar", subFolder);
                Directory.CreateDirectory(folderSimpan);

                string ekstensi = Path.GetExtension(ofd.FileName);
                string namaFile = $"{DateTime.Now:yyyyMMdd_HHmmssfff}{ekstensi}";
                string pathTujuan = Path.Combine(folderSimpan, namaFile);

                File.Copy(ofd.FileName, pathTujuan, overwrite: true);

                // Muat lewat MemoryStream supaya file di disk tidak terkunci PictureBox
                byte[] bytes = File.ReadAllBytes(pathTujuan);
                using MemoryStream ms = new MemoryStream(bytes);
                return Image.FromStream(ms);
            }

            return null;
        }

        // ================= TAB DATA BUKU =================
        private void BtnPilihGambarBuku_Click(object? sender, EventArgs e)
        {
            Image? gambar = PilihFileGambar("Pilih Cover Buku", "Buku");
            if (gambar != null)
            {
                _gambarTerpilih = gambar;
                pbGambarBuku.Image = _gambarTerpilih;
            }
        }

        private void BtnTambahBuku_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtIDBuku.Text) || string.IsNullOrWhiteSpace(txtJudulBuku.Text))
            {
                MessageBox.Show("ID Buku dan Judul Buku wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Buku bukuBaru = new Buku
            {
                ID = txtIDBuku.Text.Trim(),
                Judul = txtJudulBuku.Text.Trim(),
                TahunTerbit = (int)numTahunTerbit.Value,
                Author = txtAuthor.Text.Trim(),
                Penerbit = txtPenerbitBuku.Text.Trim(),
                Ringkasan = txtRingkasan.Text.Trim(),
                Gambar = _gambarTerpilih
            };

            _daftarBuku.Add(bukuBaru);
            ResetFormBuku();
            MessageBox.Show("Data buku berhasil ditambahkan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void DgvBuku_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _daftarBuku.Count) return;

            Buku buku = _daftarBuku[e.RowIndex];
            txtIDBuku.Text = buku.ID;
            txtJudulBuku.Text = buku.Judul;
            numTahunTerbit.Value = Math.Clamp(buku.TahunTerbit, (int)numTahunTerbit.Minimum, (int)numTahunTerbit.Maximum);
            txtAuthor.Text = buku.Author;
            txtPenerbitBuku.Text = buku.Penerbit;
            txtRingkasan.Text = buku.Ringkasan;
            _gambarTerpilih = buku.Gambar;
            pbGambarBuku.Image = _gambarTerpilih;
        }

        private void BtnEditBuku_Click(object? sender, EventArgs e)
        {
            if (dgvBuku.CurrentRow == null || dgvBuku.CurrentRow.Index < 0 || dgvBuku.CurrentRow.Index >= _daftarBuku.Count)
            {
                MessageBox.Show("Pilih data buku yang ingin diedit terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtIDBuku.Text) || string.IsNullOrWhiteSpace(txtJudulBuku.Text))
            {
                MessageBox.Show("ID Buku dan Judul Buku wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Buku buku = _daftarBuku[dgvBuku.CurrentRow.Index];
            buku.ID = txtIDBuku.Text.Trim();
            buku.Judul = txtJudulBuku.Text.Trim();
            buku.TahunTerbit = (int)numTahunTerbit.Value;
            buku.Author = txtAuthor.Text.Trim();
            buku.Penerbit = txtPenerbitBuku.Text.Trim();
            buku.Ringkasan = txtRingkasan.Text.Trim();
            buku.Gambar = _gambarTerpilih;

            dgvBuku.Refresh();
            ResetFormBuku();
            MessageBox.Show("Data buku berhasil diperbarui.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnHapusBuku_Click(object? sender, EventArgs e)
        {
            if (dgvBuku.CurrentRow == null || dgvBuku.CurrentRow.Index < 0 || dgvBuku.CurrentRow.Index >= _daftarBuku.Count)
            {
                MessageBox.Show("Pilih data buku yang ingin dihapus terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult konfirmasi = MessageBox.Show(
                "Apakah Anda yakin ingin menghapus data buku ini?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (konfirmasi == DialogResult.Yes)
            {
                _daftarBuku.RemoveAt(dgvBuku.CurrentRow.Index);
                ResetFormBuku();
                MessageBox.Show("Data buku berhasil dihapus.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ResetFormBuku()
        {
            txtIDBuku.Clear();
            txtJudulBuku.Clear();
            numTahunTerbit.Value = DateTime.Now.Year;
            txtAuthor.Clear();
            txtPenerbitBuku.Clear();
            txtRingkasan.Clear();
            _gambarTerpilih = null;
            pbGambarBuku.Image = null;
            txtIDBuku.Focus();
        }

        // ================= TAB DATA PEMINJAM =================
        private void BtnPilihFotoPeminjam_Click(object? sender, EventArgs e)
        {
            Image? foto = PilihFileGambar("Pilih Foto Peminjam", "Peminjam");
            if (foto != null)
            {
                _fotoTerpilih = foto;
                pbFotoPeminjam.Image = _fotoTerpilih;
            }
        }

        private void BtnTambahPeminjam_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtIDPeminjam.Text) || string.IsNullOrWhiteSpace(txtNamaPeminjam.Text))
            {
                MessageBox.Show("ID Peminjam dan Nama Peminjam wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Peminjam peminjamBaru = new Peminjam
            {
                ID = txtIDPeminjam.Text.Trim(),
                Nama = txtNamaPeminjam.Text.Trim(),
                NoHp = txtNoHpPeminjam.Text.Trim(),
                Email = txtEmailPeminjam.Text.Trim(),
                Status = cmbStatusPeminjam.SelectedItem?.ToString() ?? "Aktif",
                Alamat = txtAlamatPeminjam.Text.Trim(),
                Foto = _fotoTerpilih
            };

            _daftarPeminjam.Add(peminjamBaru);
            ResetFormPeminjam();
            MessageBox.Show("Data peminjam berhasil ditambahkan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void DgvPeminjam_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _daftarPeminjam.Count) return;

            Peminjam peminjam = _daftarPeminjam[e.RowIndex];
            txtIDPeminjam.Text = peminjam.ID;
            txtNamaPeminjam.Text = peminjam.Nama;
            txtNoHpPeminjam.Text = peminjam.NoHp;
            txtEmailPeminjam.Text = peminjam.Email;
            cmbStatusPeminjam.SelectedItem = peminjam.Status;
            txtAlamatPeminjam.Text = peminjam.Alamat;
            _fotoTerpilih = peminjam.Foto;
            pbFotoPeminjam.Image = _fotoTerpilih;
        }

        private void BtnEditPeminjam_Click(object? sender, EventArgs e)
        {
            if (dgvPeminjam.CurrentRow == null || dgvPeminjam.CurrentRow.Index < 0 || dgvPeminjam.CurrentRow.Index >= _daftarPeminjam.Count)
            {
                MessageBox.Show("Pilih data peminjam yang ingin diedit terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtIDPeminjam.Text) || string.IsNullOrWhiteSpace(txtNamaPeminjam.Text))
            {
                MessageBox.Show("ID Peminjam dan Nama Peminjam wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Peminjam peminjam = _daftarPeminjam[dgvPeminjam.CurrentRow.Index];
            peminjam.ID = txtIDPeminjam.Text.Trim();
            peminjam.Nama = txtNamaPeminjam.Text.Trim();
            peminjam.NoHp = txtNoHpPeminjam.Text.Trim();
            peminjam.Email = txtEmailPeminjam.Text.Trim();
            peminjam.Status = cmbStatusPeminjam.SelectedItem?.ToString() ?? "Aktif";
            peminjam.Alamat = txtAlamatPeminjam.Text.Trim();
            peminjam.Foto = _fotoTerpilih;

            dgvPeminjam.Refresh();
            ResetFormPeminjam();
            MessageBox.Show("Data peminjam berhasil diperbarui.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnHapusPeminjam_Click(object? sender, EventArgs e)
        {
            if (dgvPeminjam.CurrentRow == null || dgvPeminjam.CurrentRow.Index < 0 || dgvPeminjam.CurrentRow.Index >= _daftarPeminjam.Count)
            {
                MessageBox.Show("Pilih data peminjam yang ingin dihapus terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult konfirmasi = MessageBox.Show(
                "Apakah Anda yakin ingin menghapus data peminjam ini?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (konfirmasi == DialogResult.Yes)
            {
                _daftarPeminjam.RemoveAt(dgvPeminjam.CurrentRow.Index);
                ResetFormPeminjam();
                MessageBox.Show("Data peminjam berhasil dihapus.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ResetFormPeminjam()
        {
            txtIDPeminjam.Clear();
            txtNamaPeminjam.Clear();
            txtNoHpPeminjam.Clear();
            txtEmailPeminjam.Clear();
            if (cmbStatusPeminjam.Items.Count > 0)
                cmbStatusPeminjam.SelectedIndex = 0;
            txtAlamatPeminjam.Clear();
            _fotoTerpilih = null;
            pbFotoPeminjam.Image = null;
            txtIDPeminjam.Focus();
        }

        // ================= TAB DATA PEMINJAMAN =================
        private void BtnSimpanPeminjaman_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtIDPeminjaman.Text) ||
                string.IsNullOrWhiteSpace(txtNamaPeminjamTrans.Text) ||
                string.IsNullOrWhiteSpace(txtJudulBukuTrans.Text))
            {
                MessageBox.Show("ID Peminjaman, Nama Peminjam, dan Judul Buku wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtpTglKembali.Value.Date < dtpTglPinjam.Value.Date)
            {
                MessageBox.Show("Tanggal Kembali tidak boleh lebih awal dari Tanggal Pinjam.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PeminjamanBuku transaksiBaru = new PeminjamanBuku
            {
                ID = txtIDPeminjaman.Text.Trim(),
                NamaPeminjam = txtNamaPeminjamTrans.Text.Trim(),
                JudulBuku = txtJudulBukuTrans.Text.Trim(),
                TglPinjam = dtpTglPinjam.Value.Date,
                TglKembali = dtpTglKembali.Value.Date,
                Status = cmbStatusPeminjaman.SelectedItem?.ToString() ?? "Dipinjam"
            };

            _daftarPeminjaman.Add(transaksiBaru);
            ResetFormPeminjaman();
            MessageBox.Show("Data peminjaman berhasil disimpan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void DgvPeminjaman_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _daftarPeminjaman.Count) return;

            PeminjamanBuku transaksi = _daftarPeminjaman[e.RowIndex];
            txtIDPeminjaman.Text = transaksi.ID;
            txtNamaPeminjamTrans.Text = transaksi.NamaPeminjam;
            txtJudulBukuTrans.Text = transaksi.JudulBuku;
            dtpTglPinjam.Value = transaksi.TglPinjam;
            dtpTglKembali.Value = transaksi.TglKembali;
            cmbStatusPeminjaman.SelectedItem = transaksi.Status;
        }

        private void BtnEditPeminjaman_Click(object? sender, EventArgs e)
        {
            if (dgvPeminjaman.CurrentRow == null || dgvPeminjaman.CurrentRow.Index < 0 || dgvPeminjaman.CurrentRow.Index >= _daftarPeminjaman.Count)
            {
                MessageBox.Show("Pilih data peminjaman yang ingin diedit terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtIDPeminjaman.Text) ||
                string.IsNullOrWhiteSpace(txtNamaPeminjamTrans.Text) ||
                string.IsNullOrWhiteSpace(txtJudulBukuTrans.Text))
            {
                MessageBox.Show("ID Peminjaman, Nama Peminjam, dan Judul Buku wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtpTglKembali.Value.Date < dtpTglPinjam.Value.Date)
            {
                MessageBox.Show("Tanggal Kembali tidak boleh lebih awal dari Tanggal Pinjam.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PeminjamanBuku transaksi = _daftarPeminjaman[dgvPeminjaman.CurrentRow.Index];
            transaksi.ID = txtIDPeminjaman.Text.Trim();
            transaksi.NamaPeminjam = txtNamaPeminjamTrans.Text.Trim();
            transaksi.JudulBuku = txtJudulBukuTrans.Text.Trim();
            transaksi.TglPinjam = dtpTglPinjam.Value.Date;
            transaksi.TglKembali = dtpTglKembali.Value.Date;
            transaksi.Status = cmbStatusPeminjaman.SelectedItem?.ToString() ?? "Dipinjam";

            dgvPeminjaman.Refresh();
            ResetFormPeminjaman();
            MessageBox.Show("Data peminjaman berhasil diperbarui.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnHapusPeminjaman_Click(object? sender, EventArgs e)
        {
            if (dgvPeminjaman.CurrentRow == null || dgvPeminjaman.CurrentRow.Index < 0 || dgvPeminjaman.CurrentRow.Index >= _daftarPeminjaman.Count)
            {
                MessageBox.Show("Pilih data peminjaman yang ingin dihapus terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult konfirmasi = MessageBox.Show(
                "Apakah Anda yakin ingin menghapus data peminjaman ini?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (konfirmasi == DialogResult.Yes)
            {
                _daftarPeminjaman.RemoveAt(dgvPeminjaman.CurrentRow.Index);
                ResetFormPeminjaman();
                MessageBox.Show("Data peminjaman berhasil dihapus.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ResetFormPeminjaman()
        {
            txtIDPeminjaman.Clear();
            txtNamaPeminjamTrans.Clear();
            txtJudulBukuTrans.Clear();
            dtpTglPinjam.Value = DateTime.Today;
            dtpTglKembali.Value = DateTime.Today.AddDays(7);
            if (cmbStatusPeminjaman.Items.Count > 0)
                cmbStatusPeminjaman.SelectedIndex = 0;
            txtIDPeminjaman.Focus();
        }

        // ================= LOGOUT =================
        private void BtnLogout_Click(object? sender, EventArgs e)
        {
            DialogResult konfirmasi = MessageBox.Show(
                "Apakah Anda yakin ingin logout?",
                "Konfirmasi Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (konfirmasi == DialogResult.Yes)
            {
                if (_formLogin != null && !_formLogin.IsDisposed)
                {
                    _formLogin.Show();
                    _formLogin.ResetFormLogin();
                    _formLogin.BringToFront();
                }
                Form? formInduk = this.FindForm() ?? this.ParentForm;
                if (formInduk != null && !formInduk.IsDisposed)
                {
                    formInduk.Hide();
                    formInduk.Close();
                }
            }
        }
    }
}