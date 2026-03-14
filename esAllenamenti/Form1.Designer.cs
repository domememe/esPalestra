namespace esAllenamenti
{
    partial class Form1
    {
        /// <summary>
        /// Variabile di progettazione necessaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Pulire le risorse in uso.
        /// </summary>
        /// <param name="disposing">ha valore true se le risorse gestite devono essere eliminate, false in caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Codice generato da Progettazione Windows Form

        /// <summary>
        /// Metodo necessario per il supporto della finestra di progettazione. Non modificare
        /// il contenuto del metodo con l'editor di codice.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnl_palestra = new System.Windows.Forms.Panel();
            this.btn_verifica = new System.Windows.Forms.Button();
            this.btn_aggiugi = new System.Windows.Forms.Button();
            this.btn_luoghiall = new System.Windows.Forms.Button();
            this.btn_durataall = new System.Windows.Forms.Button();
            this.btn_numall = new System.Windows.Forms.Button();
            this.cmb_tipo = new System.Windows.Forms.ComboBox();
            this.lbl_tipo = new System.Windows.Forms.Label();
            this.lbl_luogo = new System.Windows.Forms.Label();
            this.txt_luogo = new System.Windows.Forms.TextBox();
            this.lbl_durata = new System.Windows.Forms.Label();
            this.txt_durata = new System.Windows.Forms.TextBox();
            this.lst_allenamenti = new System.Windows.Forms.ListBox();
            this.lbl_allenamenti = new System.Windows.Forms.Label();
            this.pnl_palestra.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_palestra
            // 
            this.pnl_palestra.Controls.Add(this.btn_verifica);
            this.pnl_palestra.Controls.Add(this.btn_aggiugi);
            this.pnl_palestra.Controls.Add(this.btn_luoghiall);
            this.pnl_palestra.Controls.Add(this.btn_durataall);
            this.pnl_palestra.Controls.Add(this.btn_numall);
            this.pnl_palestra.Controls.Add(this.cmb_tipo);
            this.pnl_palestra.Controls.Add(this.lbl_tipo);
            this.pnl_palestra.Controls.Add(this.lbl_luogo);
            this.pnl_palestra.Controls.Add(this.txt_luogo);
            this.pnl_palestra.Controls.Add(this.lbl_durata);
            this.pnl_palestra.Controls.Add(this.txt_durata);
            this.pnl_palestra.Controls.Add(this.lst_allenamenti);
            this.pnl_palestra.Location = new System.Drawing.Point(93, 38);
            this.pnl_palestra.Name = "pnl_palestra";
            this.pnl_palestra.Size = new System.Drawing.Size(668, 369);
            this.pnl_palestra.TabIndex = 0;
            // 
            // btn_verifica
            // 
            this.btn_verifica.Location = new System.Drawing.Point(444, 68);
            this.btn_verifica.Name = "btn_verifica";
            this.btn_verifica.Size = new System.Drawing.Size(147, 78);
            this.btn_verifica.TabIndex = 12;
            this.btn_verifica.Text = "Verifica se ci sono 3 allenamenti dello stesso tipo consecutivi\r\n";
            this.btn_verifica.UseVisualStyleBackColor = true;
            this.btn_verifica.Click += new System.EventHandler(this.btn_verifica_Click);
            // 
            // btn_aggiugi
            // 
            this.btn_aggiugi.Location = new System.Drawing.Point(550, 3);
            this.btn_aggiugi.Name = "btn_aggiugi";
            this.btn_aggiugi.Size = new System.Drawing.Size(110, 59);
            this.btn_aggiugi.TabIndex = 11;
            this.btn_aggiugi.Text = "Aggiungi allenamento";
            this.btn_aggiugi.UseVisualStyleBackColor = true;
            this.btn_aggiugi.Click += new System.EventHandler(this.btn_aggiugi_Click);
            // 
            // btn_luoghiall
            // 
            this.btn_luoghiall.Location = new System.Drawing.Point(296, 67);
            this.btn_luoghiall.Name = "btn_luoghiall";
            this.btn_luoghiall.Size = new System.Drawing.Size(142, 79);
            this.btn_luoghiall.TabIndex = 10;
            this.btn_luoghiall.Text = "Stampa l\'elenco dei luoghi in cui gli allenamenti sono durati almeno 40 min";
            this.btn_luoghiall.UseVisualStyleBackColor = true;
            this.btn_luoghiall.Click += new System.EventHandler(this.btn_luoghiall_Click);
            // 
            // btn_durataall
            // 
            this.btn_durataall.Location = new System.Drawing.Point(153, 68);
            this.btn_durataall.Name = "btn_durataall";
            this.btn_durataall.Size = new System.Drawing.Size(137, 79);
            this.btn_durataall.TabIndex = 9;
            this.btn_durataall.Text = "Stampa la durata max degli allenamenti per ogni attività";
            this.btn_durataall.UseVisualStyleBackColor = true;
            this.btn_durataall.Click += new System.EventHandler(this.btn_durataall_Click);
            // 
            // btn_numall
            // 
            this.btn_numall.Location = new System.Drawing.Point(19, 68);
            this.btn_numall.Name = "btn_numall";
            this.btn_numall.Size = new System.Drawing.Size(127, 79);
            this.btn_numall.TabIndex = 8;
            this.btn_numall.Text = "Stampa il numero di allenamenti per ogni attività";
            this.btn_numall.UseVisualStyleBackColor = true;
            this.btn_numall.Click += new System.EventHandler(this.btn_numall_Click);
            // 
            // cmb_tipo
            // 
            this.cmb_tipo.FormattingEnabled = true;
            this.cmb_tipo.Location = new System.Drawing.Point(57, 25);
            this.cmb_tipo.Name = "cmb_tipo";
            this.cmb_tipo.Size = new System.Drawing.Size(101, 24);
            this.cmb_tipo.TabIndex = 7;
            // 
            // lbl_tipo
            // 
            this.lbl_tipo.AutoSize = true;
            this.lbl_tipo.Location = new System.Drawing.Point(16, 28);
            this.lbl_tipo.Name = "lbl_tipo";
            this.lbl_tipo.Size = new System.Drawing.Size(35, 16);
            this.lbl_tipo.TabIndex = 6;
            this.lbl_tipo.Text = "Tipo";
            // 
            // lbl_luogo
            // 
            this.lbl_luogo.AutoSize = true;
            this.lbl_luogo.Location = new System.Drawing.Point(189, 28);
            this.lbl_luogo.Name = "lbl_luogo";
            this.lbl_luogo.Size = new System.Drawing.Size(45, 16);
            this.lbl_luogo.TabIndex = 4;
            this.lbl_luogo.Text = "Luogo";
            // 
            // txt_luogo
            // 
            this.txt_luogo.Location = new System.Drawing.Point(237, 22);
            this.txt_luogo.Name = "txt_luogo";
            this.txt_luogo.Size = new System.Drawing.Size(100, 22);
            this.txt_luogo.TabIndex = 3;
            this.txt_luogo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_luogo_KeyPress);
            // 
            // lbl_durata
            // 
            this.lbl_durata.AutoSize = true;
            this.lbl_durata.Location = new System.Drawing.Point(352, 31);
            this.lbl_durata.Name = "lbl_durata";
            this.lbl_durata.Size = new System.Drawing.Size(79, 16);
            this.lbl_durata.TabIndex = 2;
            this.lbl_durata.Text = "Durata (min)";
            // 
            // txt_durata
            // 
            this.txt_durata.Location = new System.Drawing.Point(444, 27);
            this.txt_durata.Name = "txt_durata";
            this.txt_durata.Size = new System.Drawing.Size(100, 22);
            this.txt_durata.TabIndex = 1;
            this.txt_durata.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_durata_KeyPress);
            // 
            // lst_allenamenti
            // 
            this.lst_allenamenti.FormattingEnabled = true;
            this.lst_allenamenti.ItemHeight = 16;
            this.lst_allenamenti.Location = new System.Drawing.Point(168, 182);
            this.lst_allenamenti.Name = "lst_allenamenti";
            this.lst_allenamenti.Size = new System.Drawing.Size(318, 164);
            this.lst_allenamenti.TabIndex = 0;
            // 
            // lbl_allenamenti
            // 
            this.lbl_allenamenti.AutoSize = true;
            this.lbl_allenamenti.Location = new System.Drawing.Point(364, 9);
            this.lbl_allenamenti.Name = "lbl_allenamenti";
            this.lbl_allenamenti.Size = new System.Drawing.Size(77, 16);
            this.lbl_allenamenti.TabIndex = 1;
            this.lbl_allenamenti.Text = "Allenamenti";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lbl_allenamenti);
            this.Controls.Add(this.pnl_palestra);
            this.Name = "Form1";
            this.Text = "Form1";
            this.pnl_palestra.ResumeLayout(false);
            this.pnl_palestra.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnl_palestra;
        private System.Windows.Forms.Label lbl_durata;
        private System.Windows.Forms.TextBox txt_durata;
        private System.Windows.Forms.ListBox lst_allenamenti;
        private System.Windows.Forms.Label lbl_luogo;
        private System.Windows.Forms.TextBox txt_luogo;
        private System.Windows.Forms.Label lbl_allenamenti;
        private System.Windows.Forms.Label lbl_tipo;
        private System.Windows.Forms.Button btn_luoghiall;
        private System.Windows.Forms.Button btn_durataall;
        private System.Windows.Forms.Button btn_numall;
        private System.Windows.Forms.ComboBox cmb_tipo;
        private System.Windows.Forms.Button btn_aggiugi;
        private System.Windows.Forms.Button btn_verifica;
    }
}

