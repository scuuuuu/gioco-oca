namespace gioco_oca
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
            this.dgv_tabellone = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_tiraDa = new System.Windows.Forms.Button();
            this.pct_dado = new System.Windows.Forms.PictureBox();
            this.pct_dado2 = new System.Windows.Forms.PictureBox();
            this.lbl_turno = new System.Windows.Forms.Label();
            this.lbl_giocatore1 = new System.Windows.Forms.Label();
            this.lbl_giocatore2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_tabellone)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pct_dado)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pct_dado2)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv_tabellone
            // 
            this.dgv_tabellone.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_tabellone.Location = new System.Drawing.Point(138, 135);
            this.dgv_tabellone.Name = "dgv_tabellone";
            this.dgv_tabellone.RowHeadersWidth = 51;
            this.dgv_tabellone.RowTemplate.Height = 24;
            this.dgv_tabellone.Size = new System.Drawing.Size(348, 244);
            this.dgv_tabellone.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(318, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(182, 25);
            this.label1.TabIndex = 1;
            this.label1.Text = "GIOCO DELL\'OCA";
            // 
            // btn_tiraDa
            // 
            this.btn_tiraDa.Location = new System.Drawing.Point(949, 317);
            this.btn_tiraDa.Name = "btn_tiraDa";
            this.btn_tiraDa.Size = new System.Drawing.Size(126, 62);
            this.btn_tiraDa.TabIndex = 4;
            this.btn_tiraDa.Text = "LANCIA DADI";
            this.btn_tiraDa.UseVisualStyleBackColor = true;
            this.btn_tiraDa.Click += new System.EventHandler(this.btn_tiraDa_Click);
            // 
            // pct_dado
            // 
            this.pct_dado.BackColor = System.Drawing.Color.White;
            this.pct_dado.BackgroundImage = global::gioco_oca.Properties.Resources.Dado1;
            this.pct_dado.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pct_dado.Location = new System.Drawing.Point(949, 408);
            this.pct_dado.Name = "pct_dado";
            this.pct_dado.Size = new System.Drawing.Size(173, 160);
            this.pct_dado.TabIndex = 2;
            this.pct_dado.TabStop = false;
            // 
            // pct_dado2
            // 
            this.pct_dado2.BackColor = System.Drawing.Color.White;
            this.pct_dado2.BackgroundImage = global::gioco_oca.Properties.Resources.Dado2;
            this.pct_dado2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pct_dado2.Location = new System.Drawing.Point(1140, 408);
            this.pct_dado2.Name = "pct_dado2";
            this.pct_dado2.Size = new System.Drawing.Size(169, 160);
            this.pct_dado2.TabIndex = 3;
            this.pct_dado2.TabStop = false;
            // 
            // lbl_turno
            // 
            this.lbl_turno.AutoSize = true;
            this.lbl_turno.BackColor = System.Drawing.Color.Transparent;
            this.lbl_turno.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_turno.Location = new System.Drawing.Point(703, 77);
            this.lbl_turno.Name = "lbl_turno";
            this.lbl_turno.Size = new System.Drawing.Size(88, 25);
            this.lbl_turno.TabIndex = 5;
            this.lbl_turno.Text = "TURNO:";
            // 
            // lbl_giocatore1
            // 
            this.lbl_giocatore1.AutoSize = true;
            this.lbl_giocatore1.BackColor = System.Drawing.Color.Transparent;
            this.lbl_giocatore1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_giocatore1.Location = new System.Drawing.Point(926, 77);
            this.lbl_giocatore1.Name = "lbl_giocatore1";
            this.lbl_giocatore1.Size = new System.Drawing.Size(64, 25);
            this.lbl_giocatore1.TabIndex = 6;
            this.lbl_giocatore1.Text = "label3";
            // 
            // lbl_giocatore2
            // 
            this.lbl_giocatore2.AutoSize = true;
            this.lbl_giocatore2.BackColor = System.Drawing.Color.Transparent;
            this.lbl_giocatore2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_giocatore2.Location = new System.Drawing.Point(926, 169);
            this.lbl_giocatore2.Name = "lbl_giocatore2";
            this.lbl_giocatore2.Size = new System.Drawing.Size(64, 25);
            this.lbl_giocatore2.TabIndex = 7;
            this.lbl_giocatore2.Text = "label4";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::gioco_oca.Properties.Resources.sfondo__2_;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1383, 566);
            this.Controls.Add(this.lbl_giocatore2);
            this.Controls.Add(this.lbl_giocatore1);
            this.Controls.Add(this.lbl_turno);
            this.Controls.Add(this.btn_tiraDa);
            this.Controls.Add(this.pct_dado2);
            this.Controls.Add(this.pct_dado);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgv_tabellone);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dgv_tabellone)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pct_dado)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pct_dado2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv_tabellone;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_tiraDa;
        private System.Windows.Forms.PictureBox pct_dado;
        private System.Windows.Forms.PictureBox pct_dado2;
        private System.Windows.Forms.Label lbl_turno;
        private System.Windows.Forms.Label lbl_giocatore1;
        private System.Windows.Forms.Label lbl_giocatore2;
    }
}

