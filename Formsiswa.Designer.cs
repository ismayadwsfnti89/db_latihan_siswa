namespace dbl_siswa
{
    partial class Formsiswa
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            tbcari = new TextBox();
            tbnama = new TextBox();
            tbbalamat = new TextBox();
            tbnisn = new TextBox();
            jkl = new RadioButton();
            jkp = new RadioButton();
            cbhobibaca = new CheckBox();
            cbhobinulis = new CheckBox();
            cbjurusan = new ComboBox();
            datasiswa = new DataGridView();
            dtpttl = new DateTimePicker();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            btnbtl = new Button();
            btnsmpn = new Button();
            btnedit = new Button();
            btnhps = new Button();
            btncari = new Button();
            ((System.ComponentModel.ISupportInitialize)datasiswa).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.Font = new Font("Modern No. 20", 15.75F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label1.Location = new Point(97, 22);
            label1.Name = "label1";
            label1.Size = new Size(555, 41);
            label1.TabIndex = 0;
            label1.Text = "DATA SISWA ";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(51, 124);
            label2.Name = "label2";
            label2.Size = new Size(34, 15);
            label2.TabIndex = 1;
            label2.Text = "NISN";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(51, 178);
            label3.Name = "label3";
            label3.Size = new Size(39, 15);
            label3.TabIndex = 2;
            label3.Text = "Nama";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(51, 225);
            label4.Name = "label4";
            label4.Size = new Size(77, 15);
            label4.TabIndex = 3;
            label4.Text = "Jenis kelamin";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(51, 278);
            label5.Name = "label5";
            label5.Size = new Size(74, 15);
            label5.TabIndex = 4;
            label5.Text = "Tanggal lahir";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(51, 328);
            label6.Name = "label6";
            label6.Size = new Size(45, 15);
            label6.TabIndex = 5;
            label6.Text = "Alamat";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(51, 431);
            label7.Name = "label7";
            label7.Size = new Size(47, 15);
            label7.TabIndex = 6;
            label7.Text = "Jurusan";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(51, 488);
            label8.Name = "label8";
            label8.Size = new Size(33, 15);
            label8.TabIndex = 7;
            label8.Text = "Hobi";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(425, 112);
            label9.Name = "label9";
            label9.Size = new Size(85, 15);
            label9.TabIndex = 8;
            label9.Text = "Cari data siswa";
            // 
            // tbcari
            // 
            tbcari.Location = new Point(516, 112);
            tbcari.Name = "tbcari";
            tbcari.Size = new Size(191, 23);
            tbcari.TabIndex = 9;
            tbcari.TextChanged += tbcari_TextChanged;
            // 
            // tbnama
            // 
            tbnama.Location = new Point(129, 175);
            tbnama.Name = "tbnama";
            tbnama.Size = new Size(100, 23);
            tbnama.TabIndex = 10;
            // 
            // tbbalamat
            // 
            tbbalamat.Location = new Point(130, 328);
            tbbalamat.Multiline = true;
            tbbalamat.Name = "tbbalamat";
            tbbalamat.Size = new Size(205, 85);
            tbbalamat.TabIndex = 11;
            // 
            // tbnisn
            // 
            tbnisn.Location = new Point(129, 121);
            tbnisn.Name = "tbnisn";
            tbnisn.Size = new Size(100, 23);
            tbnisn.TabIndex = 12;
            // 
            // jkl
            // 
            jkl.AutoSize = true;
            jkl.Location = new Point(137, 223);
            jkl.Name = "jkl";
            jkl.Size = new Size(67, 19);
            jkl.TabIndex = 13;
            jkl.TabStop = true;
            jkl.Text = "Laki laki";
            jkl.UseVisualStyleBackColor = true;
            // 
            // jkp
            // 
            jkp.AutoSize = true;
            jkp.Location = new Point(249, 223);
            jkp.Name = "jkp";
            jkp.Size = new Size(86, 19);
            jkp.TabIndex = 14;
            jkp.TabStop = true;
            jkp.Text = "Perempuan";
            jkp.UseVisualStyleBackColor = true;
            // 
            // cbhobibaca
            // 
            cbhobibaca.AutoSize = true;
            cbhobibaca.Location = new Point(137, 487);
            cbhobibaca.Name = "cbhobibaca";
            cbhobibaca.Size = new Size(79, 19);
            cbhobibaca.TabIndex = 15;
            cbhobibaca.Text = "Membaca";
            cbhobibaca.UseVisualStyleBackColor = true;
            // 
            // cbhobinulis
            // 
            cbhobinulis.AutoSize = true;
            cbhobinulis.Location = new Point(249, 487);
            cbhobinulis.Name = "cbhobinulis";
            cbhobinulis.Size = new Size(68, 19);
            cbhobinulis.TabIndex = 16;
            cbhobinulis.Text = "Menulis";
            cbhobinulis.UseVisualStyleBackColor = true;
            // 
            // cbjurusan
            // 
            cbjurusan.FormattingEnabled = true;
            cbjurusan.Items.AddRange(new object[] { "DPIB", "TJKT", "RPL", "TKR", "TBSM", "TEKLIN", "SAMSUNG" });
            cbjurusan.Location = new Point(137, 428);
            cbjurusan.Name = "cbjurusan";
            cbjurusan.Size = new Size(121, 23);
            cbjurusan.TabIndex = 17;
            // 
            // datasiswa
            // 
            datasiswa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            datasiswa.Location = new Point(436, 151);
            datasiswa.Name = "datasiswa";
            datasiswa.Size = new Size(352, 150);
            datasiswa.TabIndex = 18;
            datasiswa.CellContentClick += datasiswa_CellContentClick;
            // 
            // dtpttl
            // 
            dtpttl.Location = new Point(139, 278);
            dtpttl.Name = "dtpttl";
            dtpttl.Size = new Size(200, 23);
            dtpttl.TabIndex = 19;
            // 
            // btnbtl
            // 
            btnbtl.Location = new Point(72, 532);
            btnbtl.Name = "btnbtl";
            btnbtl.Size = new Size(75, 23);
            btnbtl.TabIndex = 20;
            btnbtl.Text = "BATAL";
            btnbtl.UseVisualStyleBackColor = true;
            btnbtl.Click += btnbtl_Click;
            // 
            // btnsmpn
            // 
            btnsmpn.Location = new Point(183, 532);
            btnsmpn.Name = "btnsmpn";
            btnsmpn.Size = new Size(75, 23);
            btnsmpn.TabIndex = 21;
            btnsmpn.Text = "SIMPAN";
            btnsmpn.UseVisualStyleBackColor = true;
            btnsmpn.Click += btnsmpn_Click;
            // 
            // btnedit
            // 
            btnedit.Location = new Point(436, 340);
            btnedit.Name = "btnedit";
            btnedit.Size = new Size(75, 23);
            btnedit.TabIndex = 22;
            btnedit.Text = "EDIT";
            btnedit.UseVisualStyleBackColor = true;
            btnedit.Click += btnedit_Click;
            // 
            // btnhps
            // 
            btnhps.Location = new Point(535, 340);
            btnhps.Name = "btnhps";
            btnhps.Size = new Size(75, 23);
            btnhps.TabIndex = 23;
            btnhps.Text = "HAPUS";
            btnhps.UseVisualStyleBackColor = true;
            btnhps.Click += btnhps_Click;
            // 
            // btncari
            // 
            btncari.Location = new Point(713, 109);
            btncari.Name = "btncari";
            btncari.Size = new Size(75, 27);
            btncari.TabIndex = 24;
            btncari.Text = "CARI";
            btncari.UseVisualStyleBackColor = true;
            btncari.Click += btncari_Click;
            // 
            // Formsiswa
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 580);
            Controls.Add(btncari);
            Controls.Add(btnhps);
            Controls.Add(btnedit);
            Controls.Add(btnsmpn);
            Controls.Add(btnbtl);
            Controls.Add(dtpttl);
            Controls.Add(datasiswa);
            Controls.Add(cbjurusan);
            Controls.Add(cbhobinulis);
            Controls.Add(cbhobibaca);
            Controls.Add(jkp);
            Controls.Add(jkl);
            Controls.Add(tbnisn);
            Controls.Add(tbbalamat);
            Controls.Add(tbnama);
            Controls.Add(tbcari);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Formsiswa";
            Text = "Siswa";
            Load += Formsiswa_Load;
            ((System.ComponentModel.ISupportInitialize)datasiswa).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private TextBox tbcari;
        private TextBox tbnama;
        private TextBox tbbalamat;
        private TextBox tbnisn;
        private RadioButton jkl;
        private RadioButton jkp;
        private CheckBox cbhobibaca;
        private CheckBox cbhobinulis;
        private ComboBox cbjurusan;
        private DataGridView datasiswa;
        private DateTimePicker dtpttl;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Button btnbtl;
        private Button btnsmpn;
        private Button btnedit;
        private Button btnhps;
        private Button btncari;
    }
}
