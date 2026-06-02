namespace Gorsel_Programlama_Proje
{
    partial class Form3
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.sanatciTxt = new System.Windows.Forms.TextBox();
            this.plakAdiTxt = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.ekleBtn = new System.Windows.Forms.Button();
            this.silBtn = new System.Windows.Forms.Button();
            this.guncelleBtn = new System.Windows.Forms.Button();
            this.temizleBtn = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.zeroZeroDBDataSet2 = new Gorsel_Programlama_Proje.ZeroZeroDBDataSet2();
            this.zeroZeroDBDataSet2BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.plaklarBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.plaklarTableAdapter = new Gorsel_Programlama_Proje.ZeroZeroDBDataSet2TableAdapters.PlaklarTableAdapter();
            this.plakIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.plakAdiDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sanatciDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.turDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.yilDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fiyatDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.stokDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.turCmb = new System.Windows.Forms.ComboBox();
            this.yilNud = new System.Windows.Forms.NumericUpDown();
            this.fiyatNud = new System.Windows.Forms.NumericUpDown();
            this.stokNud = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.zeroZeroDBDataSet2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.zeroZeroDBDataSet2BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.plaklarBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.yilNud)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fiyatNud)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.stokNud)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(12, 43);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(433, 399);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // sanatciTxt
            // 
            this.sanatciTxt.Location = new System.Drawing.Point(683, 115);
            this.sanatciTxt.Name = "sanatciTxt";
            this.sanatciTxt.Size = new System.Drawing.Size(168, 31);
            this.sanatciTxt.TabIndex = 8;
            this.sanatciTxt.TextChanged += new System.EventHandler(this.sanatciTxt_TextChanged);
            // 
            // plakAdiTxt
            // 
            this.plakAdiTxt.Location = new System.Drawing.Point(683, 43);
            this.plakAdiTxt.Name = "plakAdiTxt";
            this.plakAdiTxt.Size = new System.Drawing.Size(168, 31);
            this.plakAdiTxt.TabIndex = 7;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(492, 109);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(133, 37);
            this.label2.TabIndex = 6;
            this.label2.Text = "Sanatçı:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(481, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(144, 37);
            this.label1.TabIndex = 5;
            this.label1.Text = "Plak Adı:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(563, 253);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 37);
            this.label3.TabIndex = 10;
            this.label3.Text = "Yıl:";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(550, 181);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(75, 37);
            this.label4.TabIndex = 9;
            this.label4.Text = "Tür:";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(530, 325);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(95, 37);
            this.label5.TabIndex = 13;
            this.label5.Text = "Fiyat:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(535, 397);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(90, 37);
            this.label6.TabIndex = 15;
            this.label6.Text = "Stok:";
            // 
            // ekleBtn
            // 
            this.ekleBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.ekleBtn.Location = new System.Drawing.Point(908, 43);
            this.ekleBtn.Name = "ekleBtn";
            this.ekleBtn.Size = new System.Drawing.Size(214, 103);
            this.ekleBtn.TabIndex = 17;
            this.ekleBtn.Text = "EKLE";
            this.ekleBtn.UseVisualStyleBackColor = false;
            this.ekleBtn.Click += new System.EventHandler(this.button1_Click);
            // 
            // silBtn
            // 
            this.silBtn.BackColor = System.Drawing.Color.Tomato;
            this.silBtn.Location = new System.Drawing.Point(1150, 43);
            this.silBtn.Name = "silBtn";
            this.silBtn.Size = new System.Drawing.Size(214, 103);
            this.silBtn.TabIndex = 18;
            this.silBtn.Text = "SİL";
            this.silBtn.UseVisualStyleBackColor = false;
            this.silBtn.Click += new System.EventHandler(this.button2_Click);
            // 
            // guncelleBtn
            // 
            this.guncelleBtn.BackColor = System.Drawing.Color.SteelBlue;
            this.guncelleBtn.Location = new System.Drawing.Point(908, 187);
            this.guncelleBtn.Name = "guncelleBtn";
            this.guncelleBtn.Size = new System.Drawing.Size(214, 103);
            this.guncelleBtn.TabIndex = 19;
            this.guncelleBtn.Text = "GÜNCELLE";
            this.guncelleBtn.UseVisualStyleBackColor = false;
            this.guncelleBtn.Click += new System.EventHandler(this.button3_Click);
            // 
            // temizleBtn
            // 
            this.temizleBtn.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.temizleBtn.Location = new System.Drawing.Point(1150, 187);
            this.temizleBtn.Name = "temizleBtn";
            this.temizleBtn.Size = new System.Drawing.Size(214, 103);
            this.temizleBtn.TabIndex = 20;
            this.temizleBtn.Text = "TEMZİLE";
            this.temizleBtn.UseVisualStyleBackColor = false;
            this.temizleBtn.Click += new System.EventHandler(this.button4_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.plakIDDataGridViewTextBoxColumn,
            this.plakAdiDataGridViewTextBoxColumn,
            this.sanatciDataGridViewTextBoxColumn,
            this.turDataGridViewTextBoxColumn,
            this.yilDataGridViewTextBoxColumn,
            this.fiyatDataGridViewTextBoxColumn,
            this.stokDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.plaklarBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(12, 495);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 82;
            this.dataGridView1.RowTemplate.Height = 33;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1378, 273);
            this.dataGridView1.TabIndex = 21;
            // 
            // zeroZeroDBDataSet2
            // 
            this.zeroZeroDBDataSet2.DataSetName = "ZeroZeroDBDataSet2";
            this.zeroZeroDBDataSet2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // zeroZeroDBDataSet2BindingSource
            // 
            this.zeroZeroDBDataSet2BindingSource.DataSource = this.zeroZeroDBDataSet2;
            this.zeroZeroDBDataSet2BindingSource.Position = 0;
            // 
            // plaklarBindingSource
            // 
            this.plaklarBindingSource.DataMember = "Plaklar";
            this.plaklarBindingSource.DataSource = this.zeroZeroDBDataSet2BindingSource;
            // 
            // plaklarTableAdapter
            // 
            this.plaklarTableAdapter.ClearBeforeFill = true;
            // 
            // plakIDDataGridViewTextBoxColumn
            // 
            this.plakIDDataGridViewTextBoxColumn.DataPropertyName = "PlakID";
            this.plakIDDataGridViewTextBoxColumn.HeaderText = "PlakID";
            this.plakIDDataGridViewTextBoxColumn.MinimumWidth = 10;
            this.plakIDDataGridViewTextBoxColumn.Name = "plakIDDataGridViewTextBoxColumn";
            this.plakIDDataGridViewTextBoxColumn.ReadOnly = true;
            this.plakIDDataGridViewTextBoxColumn.Width = 200;
            // 
            // plakAdiDataGridViewTextBoxColumn
            // 
            this.plakAdiDataGridViewTextBoxColumn.DataPropertyName = "PlakAdi";
            this.plakAdiDataGridViewTextBoxColumn.HeaderText = "PlakAdi";
            this.plakAdiDataGridViewTextBoxColumn.MinimumWidth = 10;
            this.plakAdiDataGridViewTextBoxColumn.Name = "plakAdiDataGridViewTextBoxColumn";
            this.plakAdiDataGridViewTextBoxColumn.Width = 200;
            // 
            // sanatciDataGridViewTextBoxColumn
            // 
            this.sanatciDataGridViewTextBoxColumn.DataPropertyName = "Sanatci";
            this.sanatciDataGridViewTextBoxColumn.HeaderText = "Sanatci";
            this.sanatciDataGridViewTextBoxColumn.MinimumWidth = 10;
            this.sanatciDataGridViewTextBoxColumn.Name = "sanatciDataGridViewTextBoxColumn";
            this.sanatciDataGridViewTextBoxColumn.Width = 200;
            // 
            // turDataGridViewTextBoxColumn
            // 
            this.turDataGridViewTextBoxColumn.DataPropertyName = "Tur";
            this.turDataGridViewTextBoxColumn.HeaderText = "Tur";
            this.turDataGridViewTextBoxColumn.MinimumWidth = 10;
            this.turDataGridViewTextBoxColumn.Name = "turDataGridViewTextBoxColumn";
            this.turDataGridViewTextBoxColumn.Width = 200;
            // 
            // yilDataGridViewTextBoxColumn
            // 
            this.yilDataGridViewTextBoxColumn.DataPropertyName = "Yil";
            this.yilDataGridViewTextBoxColumn.HeaderText = "Yil";
            this.yilDataGridViewTextBoxColumn.MinimumWidth = 10;
            this.yilDataGridViewTextBoxColumn.Name = "yilDataGridViewTextBoxColumn";
            this.yilDataGridViewTextBoxColumn.Width = 200;
            // 
            // fiyatDataGridViewTextBoxColumn
            // 
            this.fiyatDataGridViewTextBoxColumn.DataPropertyName = "Fiyat";
            this.fiyatDataGridViewTextBoxColumn.HeaderText = "Fiyat";
            this.fiyatDataGridViewTextBoxColumn.MinimumWidth = 10;
            this.fiyatDataGridViewTextBoxColumn.Name = "fiyatDataGridViewTextBoxColumn";
            this.fiyatDataGridViewTextBoxColumn.Width = 200;
            // 
            // stokDataGridViewTextBoxColumn
            // 
            this.stokDataGridViewTextBoxColumn.DataPropertyName = "Stok";
            this.stokDataGridViewTextBoxColumn.HeaderText = "Stok";
            this.stokDataGridViewTextBoxColumn.MinimumWidth = 10;
            this.stokDataGridViewTextBoxColumn.Name = "stokDataGridViewTextBoxColumn";
            this.stokDataGridViewTextBoxColumn.Width = 200;
            // 
            // turCmb
            // 
            this.turCmb.FormattingEnabled = true;
            this.turCmb.Location = new System.Drawing.Point(683, 187);
            this.turCmb.Name = "turCmb";
            this.turCmb.Size = new System.Drawing.Size(168, 33);
            this.turCmb.TabIndex = 22;
            // 
            // yilNud
            // 
            this.yilNud.Location = new System.Drawing.Point(683, 260);
            this.yilNud.Maximum = new decimal(new int[] {
            2026,
            0,
            0,
            0});
            this.yilNud.Minimum = new decimal(new int[] {
            1950,
            0,
            0,
            0});
            this.yilNud.Name = "yilNud";
            this.yilNud.Size = new System.Drawing.Size(168, 31);
            this.yilNud.TabIndex = 23;
            this.yilNud.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.yilNud.Value = new decimal(new int[] {
            1950,
            0,
            0,
            0});
            // 
            // fiyatNud
            // 
            this.fiyatNud.DecimalPlaces = 2;
            this.fiyatNud.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.fiyatNud.Location = new System.Drawing.Point(683, 325);
            this.fiyatNud.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.fiyatNud.Name = "fiyatNud";
            this.fiyatNud.Size = new System.Drawing.Size(168, 31);
            this.fiyatNud.TabIndex = 24;
            this.fiyatNud.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // stokNud
            // 
            this.stokNud.BackColor = System.Drawing.Color.White;
            this.stokNud.Location = new System.Drawing.Point(683, 397);
            this.stokNud.Name = "stokNud";
            this.stokNud.Size = new System.Drawing.Size(168, 31);
            this.stokNud.TabIndex = 25;
            this.stokNud.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1402, 780);
            this.Controls.Add(this.stokNud);
            this.Controls.Add(this.fiyatNud);
            this.Controls.Add(this.yilNud);
            this.Controls.Add(this.turCmb);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.temizleBtn);
            this.Controls.Add(this.guncelleBtn);
            this.Controls.Add(this.silBtn);
            this.Controls.Add(this.ekleBtn);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.sanatciTxt);
            this.Controls.Add(this.plakAdiTxt);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Form3";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ana Panel";
            this.Load += new System.EventHandler(this.Form3_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.zeroZeroDBDataSet2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.zeroZeroDBDataSet2BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.plaklarBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.yilNud)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fiyatNud)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.stokNud)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox sanatciTxt;
        private System.Windows.Forms.TextBox plakAdiTxt;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button ekleBtn;
        private System.Windows.Forms.Button silBtn;
        private System.Windows.Forms.Button guncelleBtn;
        private System.Windows.Forms.Button temizleBtn;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.BindingSource zeroZeroDBDataSet2BindingSource;
        private ZeroZeroDBDataSet2 zeroZeroDBDataSet2;
        private System.Windows.Forms.BindingSource plaklarBindingSource;
        private ZeroZeroDBDataSet2TableAdapters.PlaklarTableAdapter plaklarTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn plakIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn plakAdiDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn sanatciDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn turDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn yilDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn fiyatDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn stokDataGridViewTextBoxColumn;
        private System.Windows.Forms.ComboBox turCmb;
        private System.Windows.Forms.NumericUpDown yilNud;
        private System.Windows.Forms.NumericUpDown fiyatNud;
        private System.Windows.Forms.NumericUpDown stokNud;
    }
}