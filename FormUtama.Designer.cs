namespace AplikasiPerpustakaan
{
    partial class FormUtama
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            btnHapusBuku = new Button();
            btnEditBuku = new Button();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label2 = new Label();
            label3 = new Label();
            label1 = new Label();
            txtPenerbitBuku = new TextBox();
            txtIDBuku = new TextBox();
            dgvBuku = new DataGridView();
            btnPilihGambarBuku = new Button();
            btnResetBuku = new Button();
            btnTambahBuku = new Button();
            pbGambarBuku = new PictureBox();
            txtRingkasan = new TextBox();
            txtAuthor = new TextBox();
            numTahunTerbit = new NumericUpDown();
            txtJudulBuku = new TextBox();
            tabPage2 = new TabPage();
            btnEditPeminjam = new Button();
            btnHapusPeminjam = new Button();
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            btnResetPeminjam = new Button();
            label9 = new Label();
            label10 = new Label();
            label8 = new Label();
            dgvPeminjam = new DataGridView();
            pbFotoPeminjam = new PictureBox();
            btnPilihFotoPeminjam = new Button();
            btnTambahPeminjam = new Button();
            cmbStatusPeminjam = new ComboBox();
            txtAlamatPeminjam = new TextBox();
            txtEmailPeminjam = new TextBox();
            txtNoHpPeminjam = new TextBox();
            txtNamaPeminjam = new TextBox();
            txtIDPeminjam = new TextBox();
            tabPage3 = new TabPage();
            btnResetPeminjaman = new Button();
            label19 = new Label();
            label18 = new Label();
            label17 = new Label();
            label16 = new Label();
            label15 = new Label();
            label14 = new Label();
            btnEditPeminjaman = new Button();
            btnHapusPeminjaman = new Button();
            dgvPeminjaman = new DataGridView();
            btnSimpanPeminjaman = new Button();
            cmbStatusPeminjaman = new ComboBox();
            dtpTglKembali = new DateTimePicker();
            dtpTglPinjam = new DateTimePicker();
            txtJudulBukuTrans = new TextBox();
            txtNamaPeminjamTrans = new TextBox();
            txtIDPeminjaman = new TextBox();
            btnLogout = new Button();
            label7 = new Label();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBuku).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbGambarBuku).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numTahunTerbit).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPeminjam).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbFotoPeminjam).BeginInit();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPeminjaman).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Location = new Point(12, 57);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(750, 478);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.FromArgb(192, 255, 255);
            tabPage1.Controls.Add(btnHapusBuku);
            tabPage1.Controls.Add(btnEditBuku);
            tabPage1.Controls.Add(label6);
            tabPage1.Controls.Add(label5);
            tabPage1.Controls.Add(label4);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(label1);
            tabPage1.Controls.Add(txtPenerbitBuku);
            tabPage1.Controls.Add(txtIDBuku);
            tabPage1.Controls.Add(dgvBuku);
            tabPage1.Controls.Add(btnPilihGambarBuku);
            tabPage1.Controls.Add(btnResetBuku);
            tabPage1.Controls.Add(btnTambahBuku);
            tabPage1.Controls.Add(pbGambarBuku);
            tabPage1.Controls.Add(txtRingkasan);
            tabPage1.Controls.Add(txtAuthor);
            tabPage1.Controls.Add(numTahunTerbit);
            tabPage1.Controls.Add(txtJudulBuku);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(742, 445);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Data Buku";
            // 
            // btnHapusBuku
            // 
            btnHapusBuku.BackColor = Color.FromArgb(192, 57, 43);
            btnHapusBuku.FlatAppearance.BorderColor = Color.Black;
            btnHapusBuku.FlatAppearance.BorderSize = 2;
            btnHapusBuku.FlatStyle = FlatStyle.Flat;
            btnHapusBuku.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnHapusBuku.ForeColor = SystemColors.Control;
            btnHapusBuku.Location = new Point(593, 62);
            btnHapusBuku.Name = "btnHapusBuku";
            btnHapusBuku.Size = new Size(105, 33);
            btnHapusBuku.TabIndex = 12;
            btnHapusBuku.Text = "Hapus";
            btnHapusBuku.UseVisualStyleBackColor = false;
            // 
            // btnEditBuku
            // 
            btnEditBuku.BackColor = Color.Yellow;
            btnEditBuku.FlatAppearance.BorderColor = Color.Black;
            btnEditBuku.FlatAppearance.BorderSize = 2;
            btnEditBuku.FlatStyle = FlatStyle.Flat;
            btnEditBuku.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEditBuku.Location = new Point(593, 152);
            btnEditBuku.Name = "btnEditBuku";
            btnEditBuku.Size = new Size(105, 29);
            btnEditBuku.TabIndex = 11;
            btnEditBuku.Text = "Edit";
            btnEditBuku.UseVisualStyleBackColor = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(51, 65, 85);
            label6.Location = new Point(6, 174);
            label6.Name = "label6";
            label6.Size = new Size(89, 20);
            label6.TabIndex = 2;
            label6.Text = "Ringkasan :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(51, 65, 85);
            label5.Location = new Point(6, 141);
            label5.Name = "label5";
            label5.Size = new Size(76, 20);
            label5.TabIndex = 2;
            label5.Text = "Penerbit :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(51, 65, 85);
            label4.Location = new Point(6, 107);
            label4.Name = "label4";
            label4.Size = new Size(105, 20);
            label4.TabIndex = 3;
            label4.Text = "Tahun Terbit :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(51, 65, 85);
            label2.Location = new Point(6, 42);
            label2.Name = "label2";
            label2.Size = new Size(55, 20);
            label2.TabIndex = 2;
            label2.Text = "Judul :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(51, 65, 85);
            label3.Location = new Point(6, 75);
            label3.Name = "label3";
            label3.Size = new Size(67, 20);
            label3.TabIndex = 2;
            label3.Text = "Author :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(51, 65, 85);
            label1.Location = new Point(6, 9);
            label1.Name = "label1";
            label1.Size = new Size(73, 20);
            label1.TabIndex = 2;
            label1.Text = "ID Buku :";
            // 
            // txtPenerbitBuku
            // 
            txtPenerbitBuku.BackColor = Color.White;
            txtPenerbitBuku.BorderStyle = BorderStyle.FixedSingle;
            txtPenerbitBuku.Location = new Point(117, 138);
            txtPenerbitBuku.Name = "txtPenerbitBuku";
            txtPenerbitBuku.Size = new Size(265, 27);
            txtPenerbitBuku.TabIndex = 10;
            // 
            // txtIDBuku
            // 
            txtIDBuku.BackColor = Color.White;
            txtIDBuku.BorderStyle = BorderStyle.FixedSingle;
            txtIDBuku.Location = new Point(117, 6);
            txtIDBuku.Name = "txtIDBuku";
            txtIDBuku.Size = new Size(265, 27);
            txtIDBuku.TabIndex = 9;
            // 
            // dgvBuku
            // 
            dgvBuku.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBuku.BackgroundColor = Color.White;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(47, 84, 150);
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = Color.White;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvBuku.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvBuku.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBuku.Location = new Point(6, 254);
            dgvBuku.Name = "dgvBuku";
            dgvBuku.RowHeadersWidth = 51;
            dgvBuku.RowTemplate.Height = 50;
            dgvBuku.Size = new Size(730, 185);
            dgvBuku.TabIndex = 8;
            // 
            // btnPilihGambarBuku
            // 
            btnPilihGambarBuku.BackColor = Color.Black;
            btnPilihGambarBuku.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPilihGambarBuku.ForeColor = Color.White;
            btnPilihGambarBuku.Location = new Point(433, 187);
            btnPilihGambarBuku.Name = "btnPilihGambarBuku";
            btnPilihGambarBuku.Size = new Size(120, 29);
            btnPilihGambarBuku.TabIndex = 7;
            btnPilihGambarBuku.Text = "Pilih Gambar";
            btnPilihGambarBuku.UseVisualStyleBackColor = false;
            // 
            // btnResetBuku
            // 
            btnResetBuku.BackColor = Color.FromArgb(47, 84, 150);
            btnResetBuku.FlatAppearance.BorderColor = Color.Black;
            btnResetBuku.FlatAppearance.BorderSize = 2;
            btnResetBuku.FlatStyle = FlatStyle.Flat;
            btnResetBuku.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnResetBuku.ForeColor = Color.White;
            btnResetBuku.Location = new Point(593, 107);
            btnResetBuku.Name = "btnResetBuku";
            btnResetBuku.Size = new Size(105, 31);
            btnResetBuku.TabIndex = 6;
            btnResetBuku.Text = "Reset";
            btnResetBuku.UseVisualStyleBackColor = false;
            // 
            // btnTambahBuku
            // 
            btnTambahBuku.BackColor = Color.Lime;
            btnTambahBuku.FlatAppearance.BorderColor = Color.Black;
            btnTambahBuku.FlatAppearance.BorderSize = 2;
            btnTambahBuku.FlatStyle = FlatStyle.Flat;
            btnTambahBuku.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTambahBuku.ForeColor = Color.Black;
            btnTambahBuku.Location = new Point(593, 21);
            btnTambahBuku.Name = "btnTambahBuku";
            btnTambahBuku.Size = new Size(105, 29);
            btnTambahBuku.TabIndex = 5;
            btnTambahBuku.Text = "Tambah";
            btnTambahBuku.UseVisualStyleBackColor = false;
            // 
            // pbGambarBuku
            // 
            pbGambarBuku.BackColor = Color.White;
            pbGambarBuku.BorderStyle = BorderStyle.FixedSingle;
            pbGambarBuku.Location = new Point(433, 21);
            pbGambarBuku.Name = "pbGambarBuku";
            pbGambarBuku.Size = new Size(120, 160);
            pbGambarBuku.SizeMode = PictureBoxSizeMode.Zoom;
            pbGambarBuku.TabIndex = 4;
            pbGambarBuku.TabStop = false;
            // 
            // txtRingkasan
            // 
            txtRingkasan.BackColor = Color.White;
            txtRingkasan.BorderStyle = BorderStyle.FixedSingle;
            txtRingkasan.Location = new Point(117, 171);
            txtRingkasan.Multiline = true;
            txtRingkasan.Name = "txtRingkasan";
            txtRingkasan.Size = new Size(265, 34);
            txtRingkasan.TabIndex = 3;
            // 
            // txtAuthor
            // 
            txtAuthor.BackColor = Color.White;
            txtAuthor.BorderStyle = BorderStyle.FixedSingle;
            txtAuthor.Location = new Point(117, 72);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(265, 27);
            txtAuthor.TabIndex = 2;
            // 
            // numTahunTerbit
            // 
            numTahunTerbit.BackColor = Color.White;
            numTahunTerbit.BorderStyle = BorderStyle.FixedSingle;
            numTahunTerbit.Location = new Point(117, 105);
            numTahunTerbit.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            numTahunTerbit.Minimum = new decimal(new int[] { 1900, 0, 0, 0 });
            numTahunTerbit.Name = "numTahunTerbit";
            numTahunTerbit.Size = new Size(150, 27);
            numTahunTerbit.TabIndex = 1;
            numTahunTerbit.Value = new decimal(new int[] { 2026, 0, 0, 0 });
            // 
            // txtJudulBuku
            // 
            txtJudulBuku.BackColor = Color.White;
            txtJudulBuku.BorderStyle = BorderStyle.FixedSingle;
            txtJudulBuku.Location = new Point(117, 39);
            txtJudulBuku.Name = "txtJudulBuku";
            txtJudulBuku.Size = new Size(265, 27);
            txtJudulBuku.TabIndex = 0;
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.FromArgb(192, 255, 255);
            tabPage2.Controls.Add(btnEditPeminjam);
            tabPage2.Controls.Add(btnHapusPeminjam);
            tabPage2.Controls.Add(label11);
            tabPage2.Controls.Add(label12);
            tabPage2.Controls.Add(label13);
            tabPage2.Controls.Add(btnResetPeminjam);
            tabPage2.Controls.Add(label9);
            tabPage2.Controls.Add(label10);
            tabPage2.Controls.Add(label8);
            tabPage2.Controls.Add(dgvPeminjam);
            tabPage2.Controls.Add(pbFotoPeminjam);
            tabPage2.Controls.Add(btnPilihFotoPeminjam);
            tabPage2.Controls.Add(btnTambahPeminjam);
            tabPage2.Controls.Add(cmbStatusPeminjam);
            tabPage2.Controls.Add(txtAlamatPeminjam);
            tabPage2.Controls.Add(txtEmailPeminjam);
            tabPage2.Controls.Add(txtNoHpPeminjam);
            tabPage2.Controls.Add(txtNamaPeminjam);
            tabPage2.Controls.Add(txtIDPeminjam);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(742, 445);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Data Peminjam";
            // 
            // btnEditPeminjam
            // 
            btnEditPeminjam.BackColor = Color.Yellow;
            btnEditPeminjam.FlatAppearance.BorderColor = Color.Black;
            btnEditPeminjam.FlatAppearance.BorderSize = 2;
            btnEditPeminjam.FlatStyle = FlatStyle.Flat;
            btnEditPeminjam.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEditPeminjam.Location = new Point(607, 152);
            btnEditPeminjam.Name = "btnEditPeminjam";
            btnEditPeminjam.Size = new Size(94, 29);
            btnEditPeminjam.TabIndex = 20;
            btnEditPeminjam.Text = "Edit";
            btnEditPeminjam.UseVisualStyleBackColor = false;
            // 
            // btnHapusPeminjam
            // 
            btnHapusPeminjam.BackColor = Color.FromArgb(192, 57, 43);
            btnHapusPeminjam.FlatAppearance.BorderColor = Color.Black;
            btnHapusPeminjam.FlatAppearance.BorderSize = 2;
            btnHapusPeminjam.FlatStyle = FlatStyle.Flat;
            btnHapusPeminjam.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnHapusPeminjam.ForeColor = Color.White;
            btnHapusPeminjam.Location = new Point(607, 62);
            btnHapusPeminjam.Name = "btnHapusPeminjam";
            btnHapusPeminjam.Size = new Size(94, 33);
            btnHapusPeminjam.TabIndex = 19;
            btnHapusPeminjam.Text = "Hapus";
            btnHapusPeminjam.UseVisualStyleBackColor = false;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label11.Location = new Point(6, 141);
            label11.Name = "label11";
            label11.Size = new Size(61, 20);
            label11.TabIndex = 17;
            label11.Text = "Status :";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label12.Location = new Point(6, 108);
            label12.Name = "label12";
            label12.Size = new Size(55, 20);
            label12.TabIndex = 18;
            label12.Text = "Email :";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label13.Location = new Point(6, 175);
            label13.Name = "label13";
            label13.Size = new Size(68, 20);
            label13.TabIndex = 11;
            label13.Text = "Alamat :";
            // 
            // btnResetPeminjam
            // 
            btnResetPeminjam.BackColor = Color.FromArgb(47, 84, 150);
            btnResetPeminjam.FlatAppearance.BorderColor = Color.Black;
            btnResetPeminjam.FlatAppearance.BorderSize = 2;
            btnResetPeminjam.FlatStyle = FlatStyle.Flat;
            btnResetPeminjam.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnResetPeminjam.ForeColor = Color.White;
            btnResetPeminjam.Location = new Point(607, 108);
            btnResetPeminjam.Name = "btnResetPeminjam";
            btnResetPeminjam.Size = new Size(94, 29);
            btnResetPeminjam.TabIndex = 10;
            btnResetPeminjam.Text = "Reset";
            btnResetPeminjam.UseVisualStyleBackColor = false;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label9.Location = new Point(6, 75);
            label9.Name = "label9";
            label9.Size = new Size(62, 20);
            label9.TabIndex = 15;
            label9.Text = "No HP :";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label10.ForeColor = Color.FromArgb(53, 79, 82);
            label10.Location = new Point(6, 9);
            label10.Name = "label10";
            label10.Size = new Size(107, 20);
            label10.TabIndex = 16;
            label10.Text = "ID Peminjam :";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label8.Location = new Point(6, 42);
            label8.Name = "label8";
            label8.Size = new Size(59, 20);
            label8.TabIndex = 14;
            label8.Text = "Nama :";
            // 
            // dgvPeminjam
            // 
            dgvPeminjam.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPeminjam.BackgroundColor = Color.White;
            dgvPeminjam.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPeminjam.Location = new Point(6, 254);
            dgvPeminjam.Name = "dgvPeminjam";
            dgvPeminjam.RowHeadersWidth = 51;
            dgvPeminjam.RowTemplate.Height = 50;
            dgvPeminjam.Size = new Size(730, 185);
            dgvPeminjam.TabIndex = 9;
            // 
            // pbFotoPeminjam
            // 
            pbFotoPeminjam.BackColor = Color.White;
            pbFotoPeminjam.BorderStyle = BorderStyle.FixedSingle;
            pbFotoPeminjam.Location = new Point(443, 21);
            pbFotoPeminjam.Name = "pbFotoPeminjam";
            pbFotoPeminjam.Size = new Size(120, 160);
            pbFotoPeminjam.SizeMode = PictureBoxSizeMode.Zoom;
            pbFotoPeminjam.TabIndex = 8;
            pbFotoPeminjam.TabStop = false;
            // 
            // btnPilihFotoPeminjam
            // 
            btnPilihFotoPeminjam.BackColor = Color.Black;
            btnPilihFotoPeminjam.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPilihFotoPeminjam.ForeColor = Color.White;
            btnPilihFotoPeminjam.Location = new Point(443, 187);
            btnPilihFotoPeminjam.Name = "btnPilihFotoPeminjam";
            btnPilihFotoPeminjam.Size = new Size(120, 29);
            btnPilihFotoPeminjam.TabIndex = 7;
            btnPilihFotoPeminjam.Text = "Pilih Foto";
            btnPilihFotoPeminjam.UseVisualStyleBackColor = false;
            // 
            // btnTambahPeminjam
            // 
            btnTambahPeminjam.BackColor = Color.Lime;
            btnTambahPeminjam.FlatAppearance.BorderColor = Color.Black;
            btnTambahPeminjam.FlatAppearance.BorderSize = 2;
            btnTambahPeminjam.FlatStyle = FlatStyle.Flat;
            btnTambahPeminjam.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTambahPeminjam.Location = new Point(607, 21);
            btnTambahPeminjam.Name = "btnTambahPeminjam";
            btnTambahPeminjam.Size = new Size(94, 29);
            btnTambahPeminjam.TabIndex = 6;
            btnTambahPeminjam.Text = "Tambah";
            btnTambahPeminjam.UseVisualStyleBackColor = false;
            // 
            // cmbStatusPeminjam
            // 
            cmbStatusPeminjam.BackColor = Color.White;
            cmbStatusPeminjam.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatusPeminjam.FormattingEnabled = true;
            cmbStatusPeminjam.Items.AddRange(new object[] { "Aktif", "Nonaktif" });
            cmbStatusPeminjam.Location = new Point(119, 138);
            cmbStatusPeminjam.Name = "cmbStatusPeminjam";
            cmbStatusPeminjam.Size = new Size(150, 28);
            cmbStatusPeminjam.TabIndex = 5;
            // 
            // txtAlamatPeminjam
            // 
            txtAlamatPeminjam.BorderStyle = BorderStyle.FixedSingle;
            txtAlamatPeminjam.Location = new Point(119, 172);
            txtAlamatPeminjam.Multiline = true;
            txtAlamatPeminjam.Name = "txtAlamatPeminjam";
            txtAlamatPeminjam.Size = new Size(265, 34);
            txtAlamatPeminjam.TabIndex = 4;
            // 
            // txtEmailPeminjam
            // 
            txtEmailPeminjam.BackColor = Color.White;
            txtEmailPeminjam.BorderStyle = BorderStyle.FixedSingle;
            txtEmailPeminjam.Location = new Point(119, 105);
            txtEmailPeminjam.Name = "txtEmailPeminjam";
            txtEmailPeminjam.Size = new Size(265, 27);
            txtEmailPeminjam.TabIndex = 3;
            // 
            // txtNoHpPeminjam
            // 
            txtNoHpPeminjam.BackColor = Color.White;
            txtNoHpPeminjam.BorderStyle = BorderStyle.FixedSingle;
            txtNoHpPeminjam.Location = new Point(119, 72);
            txtNoHpPeminjam.Name = "txtNoHpPeminjam";
            txtNoHpPeminjam.Size = new Size(265, 27);
            txtNoHpPeminjam.TabIndex = 2;
            // 
            // txtNamaPeminjam
            // 
            txtNamaPeminjam.BackColor = Color.White;
            txtNamaPeminjam.BorderStyle = BorderStyle.FixedSingle;
            txtNamaPeminjam.Location = new Point(119, 39);
            txtNamaPeminjam.Name = "txtNamaPeminjam";
            txtNamaPeminjam.Size = new Size(265, 27);
            txtNamaPeminjam.TabIndex = 1;
            // 
            // txtIDPeminjam
            // 
            txtIDPeminjam.BackColor = Color.White;
            txtIDPeminjam.BorderStyle = BorderStyle.FixedSingle;
            txtIDPeminjam.ForeColor = Color.FromArgb(53, 79, 82);
            txtIDPeminjam.Location = new Point(119, 6);
            txtIDPeminjam.Name = "txtIDPeminjam";
            txtIDPeminjam.Size = new Size(265, 27);
            txtIDPeminjam.TabIndex = 0;
            // 
            // tabPage3
            // 
            tabPage3.BackColor = Color.FromArgb(192, 255, 255);
            tabPage3.Controls.Add(btnResetPeminjaman);
            tabPage3.Controls.Add(label19);
            tabPage3.Controls.Add(label18);
            tabPage3.Controls.Add(label17);
            tabPage3.Controls.Add(label16);
            tabPage3.Controls.Add(label15);
            tabPage3.Controls.Add(label14);
            tabPage3.Controls.Add(btnEditPeminjaman);
            tabPage3.Controls.Add(btnHapusPeminjaman);
            tabPage3.Controls.Add(dgvPeminjaman);
            tabPage3.Controls.Add(btnSimpanPeminjaman);
            tabPage3.Controls.Add(cmbStatusPeminjaman);
            tabPage3.Controls.Add(dtpTglKembali);
            tabPage3.Controls.Add(dtpTglPinjam);
            tabPage3.Controls.Add(txtJudulBukuTrans);
            tabPage3.Controls.Add(txtNamaPeminjamTrans);
            tabPage3.Controls.Add(txtIDPeminjaman);
            tabPage3.Location = new Point(4, 29);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(742, 445);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Data Peminjaman";
            // 
            // btnResetPeminjaman
            // 
            btnResetPeminjaman.BackColor = Color.FromArgb(47, 84, 150);
            btnResetPeminjaman.FlatAppearance.BorderColor = Color.Black;
            btnResetPeminjaman.FlatAppearance.BorderSize = 2;
            btnResetPeminjaman.FlatStyle = FlatStyle.Flat;
            btnResetPeminjaman.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnResetPeminjaman.ForeColor = Color.White;
            btnResetPeminjaman.Location = new Point(535, 134);
            btnResetPeminjaman.Name = "btnResetPeminjaman";
            btnResetPeminjaman.Size = new Size(100, 29);
            btnResetPeminjaman.TabIndex = 16;
            btnResetPeminjaman.Text = "Reset";
            btnResetPeminjaman.UseVisualStyleBackColor = false;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label19.Location = new Point(6, 174);
            label19.Name = "label19";
            label19.Size = new Size(61, 20);
            label19.TabIndex = 15;
            label19.Text = "Status :";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label18.Location = new Point(6, 143);
            label18.Name = "label18";
            label18.Size = new Size(99, 20);
            label18.TabIndex = 14;
            label18.Text = "Tgl Kembali :";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label17.Location = new Point(6, 110);
            label17.Name = "label17";
            label17.Size = new Size(90, 20);
            label17.TabIndex = 13;
            label17.Text = "Tgl Pinjam :";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label16.Location = new Point(6, 75);
            label16.Name = "label16";
            label16.Size = new Size(95, 20);
            label16.TabIndex = 12;
            label16.Text = "Judul Buku :";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label15.Location = new Point(6, 42);
            label15.Name = "label15";
            label15.Size = new Size(133, 20);
            label15.TabIndex = 11;
            label15.Text = "Nama Peminjam :";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label14.Location = new Point(6, 9);
            label14.Name = "label14";
            label14.Size = new Size(124, 20);
            label14.TabIndex = 10;
            label14.Text = "ID Peminjaman :";
            // 
            // btnEditPeminjaman
            // 
            btnEditPeminjaman.BackColor = Color.Yellow;
            btnEditPeminjaman.FlatAppearance.BorderColor = Color.Black;
            btnEditPeminjaman.FlatAppearance.BorderSize = 2;
            btnEditPeminjaman.FlatStyle = FlatStyle.Flat;
            btnEditPeminjaman.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEditPeminjaman.Location = new Point(535, 183);
            btnEditPeminjaman.Name = "btnEditPeminjaman";
            btnEditPeminjaman.Size = new Size(100, 29);
            btnEditPeminjaman.TabIndex = 9;
            btnEditPeminjaman.Text = "Edit";
            btnEditPeminjaman.UseVisualStyleBackColor = false;
            // 
            // btnHapusPeminjaman
            // 
            btnHapusPeminjaman.BackColor = Color.FromArgb(192, 57, 43);
            btnHapusPeminjaman.FlatAppearance.BorderColor = Color.Black;
            btnHapusPeminjaman.FlatAppearance.BorderSize = 2;
            btnHapusPeminjaman.FlatStyle = FlatStyle.Flat;
            btnHapusPeminjaman.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnHapusPeminjaman.ForeColor = Color.White;
            btnHapusPeminjaman.Location = new Point(535, 87);
            btnHapusPeminjaman.Name = "btnHapusPeminjaman";
            btnHapusPeminjaman.Size = new Size(100, 30);
            btnHapusPeminjaman.TabIndex = 8;
            btnHapusPeminjaman.Text = "Hapus";
            btnHapusPeminjaman.UseVisualStyleBackColor = false;
            // 
            // dgvPeminjaman
            // 
            dgvPeminjaman.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPeminjaman.BackgroundColor = Color.White;
            dgvPeminjaman.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPeminjaman.Location = new Point(6, 254);
            dgvPeminjaman.Name = "dgvPeminjaman";
            dgvPeminjaman.RowHeadersWidth = 51;
            dgvPeminjaman.RowTemplate.Height = 32;
            dgvPeminjaman.Size = new Size(730, 185);
            dgvPeminjaman.TabIndex = 7;
            // 
            // btnSimpanPeminjaman
            // 
            btnSimpanPeminjaman.BackColor = Color.Lime;
            btnSimpanPeminjaman.FlatAppearance.BorderColor = Color.Black;
            btnSimpanPeminjaman.FlatAppearance.BorderSize = 2;
            btnSimpanPeminjaman.FlatStyle = FlatStyle.Flat;
            btnSimpanPeminjaman.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSimpanPeminjaman.ForeColor = Color.Black;
            btnSimpanPeminjaman.Location = new Point(535, 39);
            btnSimpanPeminjaman.Name = "btnSimpanPeminjaman";
            btnSimpanPeminjaman.Size = new Size(100, 31);
            btnSimpanPeminjaman.TabIndex = 6;
            btnSimpanPeminjaman.Text = "Simpan";
            btnSimpanPeminjaman.UseVisualStyleBackColor = false;
            // 
            // cmbStatusPeminjaman
            // 
            cmbStatusPeminjaman.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatusPeminjaman.FormattingEnabled = true;
            cmbStatusPeminjaman.Items.AddRange(new object[] { "Dipinjam", "Dikembalikan", "Terlambat" });
            cmbStatusPeminjaman.Location = new Point(145, 171);
            cmbStatusPeminjaman.Name = "cmbStatusPeminjaman";
            cmbStatusPeminjaman.Size = new Size(157, 28);
            cmbStatusPeminjaman.TabIndex = 5;
            // 
            // dtpTglKembali
            // 
            dtpTglKembali.Format = DateTimePickerFormat.Short;
            dtpTglKembali.Location = new Point(145, 138);
            dtpTglKembali.Name = "dtpTglKembali";
            dtpTglKembali.Size = new Size(157, 27);
            dtpTglKembali.TabIndex = 4;
            // 
            // dtpTglPinjam
            // 
            dtpTglPinjam.Format = DateTimePickerFormat.Short;
            dtpTglPinjam.Location = new Point(145, 105);
            dtpTglPinjam.Name = "dtpTglPinjam";
            dtpTglPinjam.Size = new Size(157, 27);
            dtpTglPinjam.TabIndex = 3;
            // 
            // txtJudulBukuTrans
            // 
            txtJudulBukuTrans.BorderStyle = BorderStyle.FixedSingle;
            txtJudulBukuTrans.Location = new Point(145, 72);
            txtJudulBukuTrans.Name = "txtJudulBukuTrans";
            txtJudulBukuTrans.Size = new Size(265, 27);
            txtJudulBukuTrans.TabIndex = 2;
            // 
            // txtNamaPeminjamTrans
            // 
            txtNamaPeminjamTrans.BorderStyle = BorderStyle.FixedSingle;
            txtNamaPeminjamTrans.Location = new Point(145, 39);
            txtNamaPeminjamTrans.Name = "txtNamaPeminjamTrans";
            txtNamaPeminjamTrans.Size = new Size(265, 27);
            txtNamaPeminjamTrans.TabIndex = 1;
            // 
            // txtIDPeminjaman
            // 
            txtIDPeminjaman.BorderStyle = BorderStyle.FixedSingle;
            txtIDPeminjaman.Location = new Point(145, 6);
            txtIDPeminjaman.Name = "txtIDPeminjaman";
            txtIDPeminjaman.Size = new Size(265, 27);
            txtIDPeminjaman.TabIndex = 0;
            // 
            // btnLogout
            // 
            btnLogout.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLogout.Location = new Point(682, 57);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(76, 32);
            btnLogout.TabIndex = 1;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            label7.BackColor = Color.FromArgb(30, 41, 59);
            label7.Dock = DockStyle.Top;
            label7.Font = new Font("Segoe UI Black", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.Control;
            label7.Location = new Point(0, 0);
            label7.Name = "label7";
            label7.Size = new Size(772, 45);
            label7.TabIndex = 13;
            label7.Text = "APLIKASI MANAJEMEN PERPUSTAKAAN";
            label7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FormUtama
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(772, 547);
            Controls.Add(label7);
            Controls.Add(btnLogout);
            Controls.Add(tabControl1);
            Name = "FormUtama";
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBuku).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbGambarBuku).EndInit();
            ((System.ComponentModel.ISupportInitialize)numTahunTerbit).EndInit();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPeminjam).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbFotoPeminjam).EndInit();
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPeminjaman).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private TextBox txtJudulBuku;
        private TextBox txtRingkasan;
        private TextBox txtAuthor;
        private NumericUpDown numTahunTerbit;
        private Button btnTambahBuku;
        private PictureBox pbGambarBuku;
        private Button btnPilihGambarBuku;
        private Button btnResetBuku;
        private DataGridView dgvBuku;
        private Button btnLogout;
        private TextBox txtNamaPeminjam;
        private TextBox txtIDPeminjam;
        private TextBox txtAlamatPeminjam;
        private TextBox txtEmailPeminjam;
        private TextBox txtNoHpPeminjam;
        private ComboBox cmbStatusPeminjam;
        private Button btnPilihFotoPeminjam;
        private Button btnTambahPeminjam;
        private PictureBox pbFotoPeminjam;
        private TextBox txtPenerbitBuku;
        private TextBox txtIDBuku;
        private DataGridView dgvPeminjam;
        private Button btnResetPeminjam;
        private ComboBox cmbStatusPeminjaman;
        private DateTimePicker dtpTglKembali;
        private DateTimePicker dtpTglPinjam;
        private TextBox txtJudulBukuTrans;
        private TextBox txtNamaPeminjamTrans;
        private TextBox txtIDPeminjaman;
        private Button btnSimpanPeminjaman;
        private DataGridView dgvPeminjaman;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button btnHapusBuku;
        private Button btnEditBuku;
        private Label label7;
        private Label label13;
        private Label label10;
        private Label label8;
        private Label label9;
        private Label label11;
        private Label label12;
        private Button btnEditPeminjam;
        private Button btnHapusPeminjam;
        private Button btnEditPeminjaman;
        private Button btnHapusPeminjaman;
        private Label label14;
        private Label label15;
        private Label label19;
        private Label label18;
        private Label label17;
        private Label label16;
        private Button btnResetPeminjaman;
    }
}
